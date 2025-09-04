#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Upload Server - CHỈ ĐỂ NGHIÊN CỨU BẢO MẬT
Mô phỏng server xerpvers.com để nghiên cứu malware behavior
"""

from flask import Flask, request, jsonify, render_template_string
import os
import json
from datetime import datetime
import hashlib
import sqlite3
import base64
import zipfile
import io

app = Flask(__name__)

# Database để lưu thông tin upload
def init_db():
    conn = sqlite3.connect('upload_data.db')
    cursor = conn.cursor()
    cursor.execute('''
        CREATE TABLE IF NOT EXISTS uploads (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            bot_id TEXT,
            session_id TEXT,
            upload_type TEXT,
            filename TEXT,
            file_size INTEGER,
            content_type TEXT,
            ip_address TEXT,
            user_agent TEXT,
            upload_time TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
            file_path TEXT,
            checksum TEXT
        )
    ''')
    
    cursor.execute('''
        CREATE TABLE IF NOT EXISTS upload_stats (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            bot_id TEXT,
            total_uploads INTEGER DEFAULT 0,
            total_size INTEGER DEFAULT 0,
            last_upload TIMESTAMP,
            first_upload TIMESTAMP DEFAULT CURRENT_TIMESTAMP
        )
    ''')
    
    conn.commit()
    conn.close()

def calculate_checksum(data):
    """Tính checksum của dữ liệu"""
    return hashlib.md5(data).hexdigest()

def save_upload_data(bot_id, session_id, data, content_type, filename):
    """Lưu dữ liệu upload"""
    # Tạo thư mục cho bot
    bot_dir = f'uploads/{bot_id or "unknown"}'
    os.makedirs(bot_dir, exist_ok=True)
    
    # Tạo timestamp
    timestamp = datetime.now().strftime("%Y%m%d_%H%M%S")
    
    # Tạo filename nếu chưa có
    if not filename:
        if content_type == 'application/json':
            filename = f'data_{timestamp}.json'
        elif content_type == 'application/zip':
            filename = f'file_{timestamp}.zip'
        else:
            filename = f'upload_{timestamp}.bin'
    
    # Đường dẫn file
    file_path = os.path.join(bot_dir, filename)
    
    # Lưu file
    if isinstance(data, str):
        with open(file_path, 'w', encoding='utf-8') as f:
            f.write(data)
    else:
        with open(file_path, 'wb') as f:
            f.write(data)
    
    return file_path, calculate_checksum(data)

@app.route('/upl.php', methods=['POST'])
def upload_data():
    """Endpoint chính để nhận dữ liệu từ malware"""
    try:
        # Lấy headers
        ai = request.headers.get('ai')
        bl = request.headers.get('bl')
        fm = request.headers.get('fm')
        
        # Lấy thông tin client
        ip_address = request.remote_addr
        user_agent = request.headers.get('User-Agent', '')
        content_type = request.content_type or 'application/octet-stream'
        
        print(f"[{datetime.now()}] Upload attempt from {ip_address}")
        print(f"  Bot ID: {bl}, Session: {fm}")
        print(f"  Content-Type: {content_type}")
        print(f"  Content-Length: {len(request.data)}")
        
        # Kiểm tra xác thực (chỉ kiểm tra nếu có)
        if ai and ai != 'nfsnlksmfsTIT':
            print(f"  ❌ Unauthorized upload attempt - Invalid AI: {ai}")
            return jsonify({'error': 'Unauthorized'}), 401
        
        # Xử lý dữ liệu theo content type
        upload_type = "unknown"
        filename = None
        
        if content_type == 'application/json':
            # JSON data
            try:
                data = request.get_json()
                if data:
                    json_str = json.dumps(data, indent=2, ensure_ascii=False)
                    file_path, checksum = save_upload_data(bl, fm, json_str, content_type, filename)
                    upload_type = "json"
                    print(f"  ✅ JSON data saved: {file_path}")
                else:
                    print(f"  ⚠️ Empty JSON data")
                    return jsonify({'error': 'Empty JSON data'}), 400
            except Exception as e:
                print(f"  ❌ JSON parsing error: {e}")
                return jsonify({'error': 'Invalid JSON'}), 400
                
        elif content_type == 'application/zip':
            # ZIP file
            if request.data:
                file_path, checksum = save_upload_data(bl, fm, request.data, content_type, filename)
                upload_type = "zip"
                print(f"  ✅ ZIP file saved: {file_path}")
                
                # Thử extract ZIP để xem nội dung
                try:
                    with zipfile.ZipFile(io.BytesIO(request.data), 'r') as zip_file:
                        file_list = zip_file.namelist()
                        print(f"  📁 ZIP contains {len(file_list)} files: {file_list[:5]}...")
                except Exception as e:
                    print(f"  ⚠️ ZIP extraction error: {e}")
            else:
                print(f"  ❌ Empty ZIP data")
                return jsonify({'error': 'Empty ZIP data'}), 400
                
        elif 'multipart/form-data' in content_type:
            # Form data (cookies, etc.)
            upload_type = "form"
            saved_files = []
            for key, file in request.files.items():
                if file.filename:
                    filename = f'{key}_{datetime.now().strftime("%Y%m%d_%H%M%S")}.txt'
                    file_path = os.path.join(f'uploads/{bl or "unknown"}', filename)
                    os.makedirs(os.path.dirname(file_path), exist_ok=True)
                    file.save(file_path)
                    saved_files.append(file_path)
                    print(f"  ✅ Form data saved: {file_path}")
            
            if not saved_files:
                print(f"  ❌ No files in form data")
                return jsonify({'error': 'No files in form data'}), 400
                
        else:
            # Raw data
            if request.data:
                file_path, checksum = save_upload_data(bl, fm, request.data, content_type, filename)
                upload_type = "raw"
                print(f"  ✅ Raw data saved: {file_path}")
            else:
                print(f"  ❌ Empty raw data")
                return jsonify({'error': 'Empty raw data'}), 400
        
        # Lưu thông tin vào database
        conn = sqlite3.connect('upload_data.db')
        cursor = conn.cursor()
        
        # Lưu upload record
        cursor.execute('''
            INSERT INTO uploads (bot_id, session_id, upload_type, filename, file_size, 
                               content_type, ip_address, user_agent, file_path, checksum)
            VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
        ''', (bl, fm, upload_type, filename, len(request.data), content_type, 
              ip_address, user_agent, file_path, checksum))
        
        # Cập nhật stats
        cursor.execute('''
            INSERT OR REPLACE INTO upload_stats (bot_id, total_uploads, total_size, last_upload)
            VALUES (?, COALESCE((SELECT total_uploads FROM upload_stats WHERE bot_id = ?), 0) + 1,
                    COALESCE((SELECT total_size FROM upload_stats WHERE bot_id = ?), 0) + ?,
                    ?)
        ''', (bl, bl, bl, len(request.data), datetime.now()))
        
        conn.commit()
        conn.close()
        
        print(f"  ✅ Upload completed successfully")
        return jsonify({
            'status': 'success', 
            'message': 'Data uploaded successfully',
            'upload_id': cursor.lastrowid,
            'file_path': file_path
        })
        
    except Exception as e:
        print(f"  ❌ Error in upload_data: {e}")
        return jsonify({'error': 'Internal Server Error'}), 500

@app.route('/admin')
def admin_panel():
    """Admin panel để xem dữ liệu đã upload"""
    conn = sqlite3.connect('upload_data.db')
    cursor = conn.cursor()
    
    # Lấy danh sách uploads
    cursor.execute('''
        SELECT * FROM uploads ORDER BY upload_time DESC LIMIT 100
    ''')
    uploads = cursor.fetchall()
    
    # Lấy thống kê
    cursor.execute('SELECT COUNT(*) FROM uploads')
    total_uploads = cursor.fetchone()[0]
    
    cursor.execute('SELECT SUM(file_size) FROM uploads')
    total_size = cursor.fetchone()[0] or 0
    
    cursor.execute('SELECT COUNT(DISTINCT bot_id) FROM uploads')
    unique_bots = cursor.fetchone()[0]
    
    conn.close()
    
    html = f"""
    <!DOCTYPE html>
    <html>
    <head>
        <title>Upload Server Admin Panel</title>
        <meta charset="utf-8">
        <style>
            body {{ font-family: Arial, sans-serif; margin: 20px; }}
            table {{ border-collapse: collapse; width: 100%; }}
            th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
            th {{ background-color: #f2f2f2; }}
            .stats {{ background-color: #f0f0f0; padding: 10px; margin-bottom: 20px; }}
            .file-link {{ color: #0066cc; text-decoration: none; }}
            .file-link:hover {{ text-decoration: underline; }}
        </style>
    </head>
    <body>
        <h1>📤 Upload Server Admin Panel</h1>
        
        <div class="stats">
            <h3>📊 Thống kê</h3>
            <p><strong>Total Uploads:</strong> {total_uploads}</p>
            <p><strong>Total Size:</strong> {total_size:,} bytes ({total_size/1024/1024:.2f} MB)</p>
            <p><strong>Unique Bots:</strong> {unique_bots}</p>
            <p><strong>Last Update:</strong> {datetime.now().strftime('%Y-%m-%d %H:%M:%S')}</p>
        </div>
        
        <h3>📁 Recent Uploads</h3>
        <table>
            <tr>
                <th>ID</th>
                <th>Bot ID</th>
                <th>Type</th>
                <th>Filename</th>
                <th>Size</th>
                <th>Upload Time</th>
                <th>IP Address</th>
                <th>Action</th>
            </tr>
    """
    
    for upload in uploads:
        file_size = f"{upload[5]:,} bytes" if upload[5] else "0 bytes"
        file_link = f'<a href="/file/{upload[0]}" class="file-link">View</a>' if upload[10] else "N/A"
        
        html += f"""
            <tr>
                <td>{upload[0]}</td>
                <td>{upload[1]}</td>
                <td>{upload[3]}</td>
                <td>{upload[4]}</td>
                <td>{file_size}</td>
                <td>{upload[9]}</td>
                <td>{upload[7]}</td>
                <td>{file_link}</td>
            </tr>
        """
    
    html += """
        </table>
        
        <h3>🤖 Bot Statistics</h3>
        <p>Xem thống kê chi tiết theo bot</p>
        
        <script>
            // Auto refresh mỗi 10 giây
            setTimeout(function() { location.reload(); }, 10000);
        </script>
    </body>
    </html>
    """
    
    return html

@app.route('/file/<int:upload_id>')
def view_file(upload_id):
    """Xem nội dung file đã upload"""
    conn = sqlite3.connect('upload_data.db')
    cursor = conn.cursor()
    cursor.execute('SELECT * FROM uploads WHERE id = ?', (upload_id,))
    upload = cursor.fetchone()
    conn.close()
    
    if not upload:
        return "File not found", 404
    
    file_path = upload[10]
    if not os.path.exists(file_path):
        return "File not found on disk", 404
    
    try:
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        return f"""
        <html>
        <head><title>File Content - {upload[4]}</title></head>
        <body>
            <h2>File: {upload[4]}</h2>
            <p><strong>Bot ID:</strong> {upload[1]}</p>
            <p><strong>Upload Time:</strong> {upload[9]}</p>
            <p><strong>Size:</strong> {upload[5]} bytes</p>
            <hr>
            <pre>{content}</pre>
        </body>
        </html>
        """
    except:
        return f"""
        <html>
        <head><title>File Content - {upload[4]}</title></head>
        <body>
            <h2>File: {upload[4]}</h2>
            <p><strong>Bot ID:</strong> {upload[1]}</p>
            <p><strong>Upload Time:</strong> {upload[9]}</p>
            <p><strong>Size:</strong> {upload[5]} bytes</p>
            <hr>
            <p>Binary file - cannot display as text</p>
            <a href="/download/{upload_id}">Download File</a>
        </body>
        </html>
        """

@app.route('/download/<int:upload_id>')
def download_file(upload_id):
    """Download file đã upload"""
    conn = sqlite3.connect('upload_data.db')
    cursor = conn.cursor()
    cursor.execute('SELECT file_path, filename FROM uploads WHERE id = ?', (upload_id,))
    result = cursor.fetchone()
    conn.close()
    
    if not result:
        return "File not found", 404
    
    file_path, filename = result
    if not os.path.exists(file_path):
        return "File not found on disk", 404
    
    from flask import send_file
    return send_file(file_path, as_attachment=True, download_name=filename)

@app.route('/api/uploads')
def api_uploads():
    """API để lấy danh sách uploads"""
    conn = sqlite3.connect('upload_data.db')
    cursor = conn.cursor()
    cursor.execute('SELECT * FROM uploads ORDER BY upload_time DESC LIMIT 50')
    uploads = cursor.fetchall()
    conn.close()
    
    result = []
    for upload in uploads:
        result.append({
            'id': upload[0],
            'bot_id': upload[1],
            'session_id': upload[2],
            'upload_type': upload[3],
            'filename': upload[4],
            'file_size': upload[5],
            'content_type': upload[6],
            'ip_address': upload[7],
            'user_agent': upload[8],
            'upload_time': upload[9],
            'file_path': upload[10],
            'checksum': upload[11]
        })
    
    return jsonify(result)

if __name__ == '__main__':
    print("🚀 Starting Upload Server...")
    print("📍 Server will run on http://0.0.0.0:8081")
    print("🔧 Admin panel: http://localhost:8081/admin")
    print("📊 API: http://localhost:8081/api/uploads")
    print("=" * 50)
    
    init_db()
    app.run(host='0.0.0.0', port=8081, debug=True)
