# PrivateKey S3 3.4.2 — 13 Gesture Shortcuts

Ảnh Studio 3.1 hiển thị 5 phím là bản cũ. Cần flash 3.4.2 và chạy Studio 3.1.2.
Menu chính giống v3.3: UP/DOWN nhấn một lần di chuyển, OK nhấn một lần mở.
Phím tắt chỉ tại menu chính:

| Thao tác | Mặc định |
|---|---|
| UP × 2 | Security Key |
| DOWN × 2 | AutoType |
| OK × 2 | Tài khoản yêu thích |
| UP × 3 | Không dùng |
| DOWN × 3 | Không dùng |
| OK × 3 | Không dùng |
| Giữ UP | Quản lý Wi-Fi |
| Giữ DOWN | Quản lý USB/COM |
| Giữ OK | Không dùng |
| UP + DOWN | Không dùng |
| UP + OK | Không dùng |
| DOWN + OK | Không dùng |
| UP + DOWN + OK | Không dùng |

Gán cả 13 trong Wi-Fi Dashboard / Studio 3.1.2 → Truy cập nhanh → Tải và Lưu.
Nhấn 2 hoặc 3 lần cùng một nút, mỗi khoảng giữa hai lần tối đa 280 ms.
Nếu có gán nhấn ba lần, nhấn đúp chờ thêm tối đa 280 ms để phân biệt.
Nhấn đơn chờ tối đa 280 ms nếu có gán nhấn đúp/ba lần; nếu không gán, xử lý khi nhả ổn định.
Nếu chỉ gán nhấn ba lần, nhấn đúp vẫn nhận diện nhưng không có hành động nếu phím đúp tắt.
Giữ 1,5 giây rồi nhả. Tổ hợp 2–3 nút phải có thời gian cùng giữ ổn định 20 ms và nhả hết.
Ba nút không kích hoạt nếu chưa gán; không ghép các cặp tuần tự thành tổ hợp ba nút.
Không tự gõ mật khẩu. PIN, quét vân tay, xác nhận vật lý và HID guard vẫn bắt buộc.
Trong chức năng con, FIDO, PIN, xác nhận chủ, phím tắt không hoạt động.

## Nâng cấp
Backup full flash; dùng notebook Colab 3.4.2, tải gói Windows, chọn nâng cấp giữ dữ liệu.
Không erase flash/reset PIN. GPIO, partition, vault/resident, Master và ZW111 giữ nguyên.
Di trú config1/2 sang config3 khi lưu, giữ 5/9 gán cũ và favorite/mode; 4 gán mới mặc định tắt.
Không hạ phiên bản rồi chỉnh tài khoản mà không kiểm tra lại shortcut khi nâng lên.
Studio 3.1.2: giải nén thư mục mới, BUILD_AND_OPEN.bat lần đầu.
EXE tên PrivateKeyStudio_3.1.2.exe để tránh chạy EXE cũ. Firmware thực đọc qua /api/status;
bản cũ không gửi version. API 13 thao tác từ chối cấu hình 5/9 thao tác.
SHA-256 từ đúng gói flash mới. Không tắt TLS, PIN hoặc kiểm tra thời hạn chứng chỉ.
Chưa build ESP-IDF thực tế, Studio Windows hoặc thử phần cứng. Xem KIEM_THU_342.txt.
