# 🔬 Malware Research Servers

**⚠️ CHỈ ĐỂ NGHIÊN CỨU BẢO MẬT - KHÔNG SỬ DỤNG ĐỂ TẤN CÔNG**

## 📖 Câu chuyện

Tôi vô tình bị dính phải con virus này và đã cố gắng nghiên cứu, phân tích nó để hiểu rõ cách hoạt động. Sau khi phân tích kỹ lưỡng, tôi quyết định chia sẻ kiến thức này với cộng đồng để mọi người có thể:

- **Hiểu rõ** cách malware hoạt động
- **Phòng chống** các cuộc tấn công tương tự
- **Nâng cao** nhận thức về bảo mật
- **Học hỏi** các kỹ thuật phòng thủ

**Mục đích duy nhất là nghiên cứu bảo mật hợp pháp và giúp đỡ cộng đồng!**

## 🔍 Quá trình nghiên cứu

Sau khi phát hiện bị nhiễm malware, tôi đã:

1. **Phân tích static** - Decompile và đọc source code
2. **Phân tích dynamic** - Chạy trong sandbox để quan sát behavior
3. **Network analysis** - Theo dõi traffic và giao tiếp với C2 server
4. **Reverse engineering** - Hiểu rõ cách malware hoạt động
5. **Tạo mô phỏng** - Xây dựng server để nghiên cứu sâu hơn

Kết quả là 2 server mô phỏng hoàn chỉnh giúp mọi người hiểu rõ cách malware hoạt động.

## 📋 Mô tả

Đây là 2 server mô phỏng malware C2 để nghiên cứu bảo mật:

1. **C2 Server** (Port 8080) - Mô phỏng vopropset.com
2. **Upload Server** (Port 8081) - Mô phỏng xerpvers.com

## 🚀 Cài đặt

### 1. Cài đặt Python dependencies:
```bash
pip install -r requirements.txt
```

### 2. Khởi động cả 2 server:
```bash
python start_servers.py
```

### 3. Hoặc khởi động riêng lẻ:
```bash
# Terminal 1 - C2 Server
python c2_server.py

# Terminal 2 - Upload Server  
python upload_server.py
```

## 🌐 Truy cập

### C2 Server (Port 8080):
- **Main Endpoint**: `http://localhost:8080/`
- **Admin Panel**: `http://localhost:8080/admin`
- **API**: `http://localhost:8080/api/bots`

### Upload Server (Port 8081):
- **Main Endpoint**: `http://localhost:8081/upl.php`
- **Admin Panel**: `http://localhost:8081/admin`
- **API**: `http://localhost:8081/api/uploads`

## 🔧 Cách hoạt động

### C2 Server:
- Nhận kết nối từ malware với headers: `ai=nfsnlksmfsTIT`, `bl=Titan`
- Trả về HTTP 418 để xác nhận kết nối thành công
- Lưu thông tin bot vào database SQLite
- Cung cấp admin panel để theo dõi bot

### Upload Server:
- Nhận dữ liệu từ malware qua POST request
- Hỗ trợ nhiều loại dữ liệu: JSON, ZIP, Form data, Raw data
- Lưu file vào thư mục `uploads/`
- Cung cấp admin panel để xem dữ liệu đã upload

## 📊 Monitoring

### Admin Panels:
- **C2 Admin**: Theo dõi bot connections, IP addresses, timestamps
- **Upload Admin**: Xem dữ liệu đã upload, file sizes, content types

### APIs:
- RESTful APIs để lấy dữ liệu JSON
- Có thể tích hợp với monitoring tools khác

## 🛡️ Bảo mật

### Chỉ sử dụng trong môi trường:
- ✅ Lab nghiên cứu bảo mật
- ✅ Sandbox environment
- ✅ Network isolated
- ❌ Production environment
- ❌ Public internet
- ❌ Mục đích tấn công

## 📁 Cấu trúc thư mục

```
.
├── c2_server.py          # C2 Server
├── upload_server.py      # Upload Server
├── start_servers.py      # Script khởi động
├── requirements.txt      # Dependencies
├── README.md            # Hướng dẫn
├── c2_bots.db           # Database C2 (tự tạo)
├── upload_data.db       # Database Upload (tự tạo)
└── uploads/             # Thư mục lưu file upload
    └── {bot_id}/
        ├── data_*.json
        ├── file_*.zip
        └── upload_*.bin
```

## 🔍 Nghiên cứu

### Có thể nghiên cứu:
- Malware communication patterns
- Data exfiltration methods
- C2 server behavior
- Network traffic analysis
- Incident response procedures

### Tools khuyến nghị:
- Wireshark (network analysis)
- Burp Suite (HTTP interception)
- Postman (API testing)
- SQLite Browser (database analysis)

## ⚠️ Cảnh báo pháp lý

**VIỆC SỬ DỤNG ĐỂ TẤN CÔNG LÀ BẤT HỢP PHÁP**

- Chỉ sử dụng để nghiên cứu bảo mật hợp pháp
- Không sử dụng để tấn công hệ thống khác
- Tuân thủ pháp luật địa phương về an ninh mạng
- Có thể bị truy cứu trách nhiệm hình sự nếu sử dụng sai mục đích

## 📞 Hỗ trợ

Nếu có vấn đề kỹ thuật, hãy kiểm tra:
1. Python version >= 3.6
2. Dependencies đã cài đặt
3. Ports 8080, 8081 không bị chiếm dụng
4. Firewall không block localhost

## 🙏 Lời cảm ơn

Cảm ơn cộng đồng bảo mật đã hỗ trợ và chia sẻ kiến thức. Hy vọng dự án này sẽ giúp:

- **Các nhà nghiên cứu bảo mật** hiểu rõ hơn về malware
- **Các chuyên gia incident response** có thêm công cụ phân tích
- **Các sinh viên** học hỏi về reverse engineering
- **Mọi người** nâng cao nhận thức bảo mật

## 🤝 Đóng góp

Nếu bạn có ý tưởng cải thiện hoặc phát hiện lỗi, hãy tạo issue hoặc pull request. Cùng nhau xây dựng cộng đồng bảo mật mạnh mẽ!

---
**Chỉ sử dụng cho mục đích nghiên cứu bảo mật hợp pháp!**

**💡 Nhớ rằng: Kiến thức bảo mật nên được chia sẻ để bảo vệ cộng đồng, không phải để gây hại!**
