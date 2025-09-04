#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Script khởi động cả 2 server để nghiên cứu bảo mật
"""

import subprocess
import sys
import time
import threading
import os

def start_c2_server():
    """Khởi động C2 Server"""
    print("🚀 Starting C2 Server...")
    try:
        subprocess.run([sys.executable, "c2_server.py"], check=True)
    except KeyboardInterrupt:
        print("🛑 C2 Server stopped")
    except Exception as e:
        print(f"❌ C2 Server error: {e}")

def start_upload_server():
    """Khởi động Upload Server"""
    print("🚀 Starting Upload Server...")
    try:
        subprocess.run([sys.executable, "upload_server.py"], check=True)
    except KeyboardInterrupt:
        print("🛑 Upload Server stopped")
    except Exception as e:
        print(f"❌ Upload Server error: {e}")

def main():
    print("=" * 60)
    print("🔬 MALWARE RESEARCH SERVERS")
    print("=" * 60)
    print("⚠️  CHỈ ĐỂ NGHIÊN CỨU BẢO MẬT - KHÔNG SỬ DỤNG ĐỂ TẤN CÔNG")
    print("=" * 60)
    print()
    
    # Kiểm tra Python version
    if sys.version_info < (3, 6):
        print("❌ Python 3.6+ required")
        sys.exit(1)
    
    # Kiểm tra dependencies
    try:
        import flask
        import sqlite3
    except ImportError as e:
        print(f"❌ Missing dependency: {e}")
        print("📦 Install with: pip install flask")
        sys.exit(1)
    
    print("✅ Dependencies OK")
    print()
    
    # Tạo thư mục uploads
    os.makedirs("uploads", exist_ok=True)
    
    print("🌐 Server URLs:")
    print("   C2 Server:     http://localhost:8080")
    print("   Upload Server: http://localhost:8081")
    print()
    print("🔧 Admin Panels:")
    print("   C2 Admin:      http://localhost:8080/admin")
    print("   Upload Admin:  http://localhost:8081/admin")
    print()
    print("📊 APIs:")
    print("   C2 API:        http://localhost:8080/api/bots")
    print("   Upload API:    http://localhost:8081/api/uploads")
    print()
    print("🛑 Press Ctrl+C to stop all servers")
    print("=" * 60)
    
    # Khởi động servers trong threads riêng biệt
    c2_thread = threading.Thread(target=start_c2_server, daemon=True)
    upload_thread = threading.Thread(target=start_upload_server, daemon=True)
    
    try:
        c2_thread.start()
        time.sleep(1)  # Đợi C2 server khởi động
        upload_thread.start()
        
        # Chờ cả 2 thread
        c2_thread.join()
        upload_thread.join()
        
    except KeyboardInterrupt:
        print("\n🛑 Shutting down servers...")
        print("✅ Servers stopped")

if __name__ == "__main__":
    main()
