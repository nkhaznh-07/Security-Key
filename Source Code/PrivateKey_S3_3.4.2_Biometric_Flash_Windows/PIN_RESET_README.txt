LƯU Ý 3.4.2: CHỈ dùng reset PIN khi thật sự cần. Với lỗi This security key doesn't look familiar, hãy thử nâng cấp giữ NVS và xem FIDO LOG trước.

PrivateKey S3 v3.4.2 – PIN Recovery (thử nghiệm)
ESP32-S3 N16R8, 16MB DIO 40MHz; giữ dây TFT, ZW111 và 3 phím v2.3.0.
Cổng vật lý dùng dây COM hiện đã hoạt động (VID 303A:1001 trong bootloader).
Không yêu cầu sửa cổng USB còn lại.

1. Build bằng notebook Colab 3.4.2; tải ZIP Windows; giải nén thư mục mới.
2. Đóng Windows Hello và mọi serial monitor. Cắm cổng đang hoạt động. Giữ BOOT,
   nhấn nhả RESET, thả BOOT. Chạy FLASH_WINDOWS.bat, nhập đúng số COM.
3. Chọn 1 nếu muốn sao lưu flash cục bộ trước khi nạp, hoặc 2 để nạp không sao lưu.
   Cả hai chế độ không erase_flash. Nhập NAP theo công cụ. Không chia sẻ backup.
4. Kiểm tra TFT hiện 3.4.2. Nếu muốn thử PIN cũ trước, có thể mở Manage và thử
   chính xác một lần (không thử nhiều PIN). Không bắt buộc.
5. XÓA PIN CŨ: thao tác này cũng vô hiệu hóa tất cả khóa FIDO cũ, vì PIN bảo vệ
   khóa gốc mã hóa. Không thể giữ các đăng ký FIDO cũ khi bỏ PIN cũ.
   Kiểm tra phương thức đăng nhập dự phòng trước khi thực hiện.
   Giữ UP + OK (GPIO4+6), KHÔNG nhấn DOWN, nhấn nhả RESET.
   Giữ đến khi PIN RESET / RELEASE ALL KEYS (khoảng 5 giây), thả tất cả.
   Khi HOLD OK 5 SEC, chỉ giữ OK đến RELEASE OK. Thả OK.
   RESET COMPLETE: nhấn OK để tự khởi động lại về MAIN MENU. Nếu FAILED hoặc
   CANCELLED, dữ liệu chưa được xác nhận xóa; không tiếp tục tạo PIN.
   Firmware xóa riêng NVS namespace fido_lab, không xóa flash toàn bộ,
   không gửi lệnh xóa ZW111 và không sửa pkbio/biokey. Đây không phải secure wipe.
6. Trong MAIN MENU chọn SECURITY KEY. Khi TFT READY / WAIT FOR REQUEST, mở Windows Settings > Accounts >
   Sign-in options > Security key > Manage. Nếu hiển thị Set up PIN / Add,
   nhập PIN mới ít nhất 12 ký tự Unicode, tối đa 63 byte UTF-8.
   Khuyến nghị 14–20 ký tự ASCII ngẫu nhiên hoặc cụm từ khó đoán; không dùng lại.
7. Đóng Manage rồi mở lại: dự kiến hiển thị Change. Có thể thử đổi PIN bằng
   đúng PIN mới một lần. Thử WebAuthn.io với tài khoản thử nghiệm, external key,
   resident key discouraged, UV required. Cần đúng PIN và vân tay.
8. Nếu Windows vẫn báo lỗi, ghi lại thông báo, thời điểm, trạng thái TFT.
   ClientPIN subcommand và byte kết quả ghi log UART0, không log PIN/secret;
   nếu không có cổng UART độc lập thì log UART0 không đọc được qua Native HID.
   Không reset liên tục, không thử PIN sai nhiều lần.

Phạm vi: CTAP2.0 protocol 1; thêm minPINLength metadata (host có thể bỏ qua),
giữ key agreement trong phiên trừ khi bị thu hồi/sai PIN; PROCESSING keepalive
trong ClientPIN. Không thêm authenticatorReset (nút reset Windows) và không
thêm passwordless resident key. Chưa build ESP-IDF tại máy này, chưa kiểm thử
Windows/thiết bị thật. Bộ test Linux mock không chứng minh tương thích thực tế.

3.4.2: Reset PIN/FIDO xoa ca kho Resident Key pkresident. Kho mat khau pkvault va mau ZW111 khong bi xoa.
