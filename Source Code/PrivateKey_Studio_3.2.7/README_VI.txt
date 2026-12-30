PRIVATEKEY STUDIO 3.2.7 PORTABLE — TÙY CHỈNH KHỞI ĐỘNG · © 2026 Nguyễn Duy Khánh
Vân tay & PIN → Đèn ZW111 → Đọc cấu hình. Xem HUONG_DAN_368.md.
Đóng Studio cũ, giải nén thư mục MỚI, chạy BUILD_AND_OPEN.bat.
Chạy PrivateKeyStudio_3.2.7.exe hoặc OPEN_STUDIO.bat lần sau.
Nhìn thanh tiêu đề 3.2.7 và FW: 3.6.9 sau kết nối, không phải nhãn giả định.
Chọn dashboard_fingerprint.txt đúng gói flash mới, quét vân tay, kết nối COM/Wi-Fi, mở kho.
Truy cập nhanh → tải 13 phím tắt → gán → lưu → thoát quản trị.
Đổi màu chỉ lưu cấu hình đèn. Chứng chỉ không khớp hoặc hết hạn vẫn bị từ chối.
Chưa build Windows/bo thật.

--- Hướng dẫn tính năng kế thừa ---
PRIVATEKEY STUDIO 3.2.7 PORTABLE — FLUENT
======================================
Windows 11 x64 • ESP32-S3 firmware 3.6.9 Secure Wired

1. Bắt đầu nhanh
- Giải nén toàn bộ vào một thư mục MỚI trên ổ cứng di động.
- Bấm OPEN_STUDIO.bat lần đầu. File này gọi BUILD_AND_OPEN.bat nếu EXE chưa có.
  Trình biên dịch .NET Framework csc.exe có sẵn trên máy Windows của bạn
  (đã xác nhận trong lần kiểm tra Studio trước). Không cần ESP-IDF, Python,
  PowerShell hay internet để dựng ứng dụng.
- Sau khi xuất PrivateKeyStudio_3.2.7.exe, dùng trực tiếp EXE mỗi lần sau;
  có thể chép riêng EXE đó sang máy Windows có .NET Framework 4.5+.
- Không cần chạy administrator, không tắt bảo mật Windows.
- XEM_TRUOC_GIAO_DIEN.html là mô phỏng cục bộ để xem bố cục: không gửi
  bất cứ yêu cầu nào tới ESP32. Không nhập thông tin thật vào mô phỏng.
- Chưa có EXE dựng sẵn do môi trường hiện tại không có compiler Windows.
  Chưa kiểm tra thực tế giao diện WinForms, DPI hoặc kết nối phần cứng.
  Nếu biên dịch báo lỗi, gửi toàn bộ dòng lỗi csc.exe.

2. Giao diện mới
- Mặc định sáng, nút Sáng / Tối đổi toàn bộ màu của ứng dụng trong phiên.
- Thanh điều hướng 8 trang, icon vẽ theo kích thước, nút và card bo góc.
- Segoe UI; system DPI aware. Ở màn có DPI khác màn hình chính, Windows
  vẫn có thể scale bitmap; chưa triển khai per-monitor DPI V2.
- Tổng quan: trạng thái xác minh gần nhất, kho, số tài khoản đã tải,
  số vân tay sau khi đọc danh sách, lối tắt đến chức năng.
- Kết nối: chứng chỉ, USB/COM và Wi-Fi tách rõ. Màn hẹp tự xếp dọc.
- Tài khoản: tìm kiếm cục bộ theo tên, website và username.
- TFT: xem trước màu/tiêu đề/logo (mô phỏng, khác font pixel firmware).
- Studio tự dò danh sách COM khi vào ứng dụng và ưu tiên tên thiết bị CH343
  hoặc CH910 nếu WMI nhận diện được; vẫn cần xác nhận đúng cổng và bấm kết nối.
- Không giữ cổng hoặc bí mật trên ổ cứng. Không tự kết nối, tự nhập PIN,
  tự tạo kho, hoặc tự nạp lại firmware.

3. Kết nối USB / COM (không cần Wi-Fi)
a. Cắm cổng COM (UART CH343), không phải cổng Native USB HID.
b. Trên TFT: Quản lý USB -> quét vân tay chính -> trạng thái Quản lý USB.
c. Studio -> Kết nối -> Chọn tệp dashboard_fingerprint.txt đúng firmware
   đã nạp -> chọn đúng COM (ví dụ COM4) -> Kết nối USB.
d. Nhập Master hiện tại (khác PIN 6 số và PIN FIDO) -> Mở kho.
e. Quản lý tài khoản, vân tay/PIN, Passkey, TFT với các API hiện có.
   Không dùng nút Kết nối Wi-Fi khi chỉ cắm COM.
f. Khi xong, Khóa kho -> Ngắt USB -> giữ UP trên TFT để thoát.
   Nếu mất cáp, giữ UP trên TFT để khóa. Phiên thiết bị tự hết hạn
   theo quy định của firmware.
g. USB/COM Monitor là chế độ CHỈ ĐỌC log, không mở đồng thời với
   USB quản trị. AutoType và Security Key cần cổng Native USB HID.

4. Wi-Fi
TFT -> Quản lý Wi-Fi -> vân tay chính -> kết nối AP theo TFT.
Studio -> chứng chỉ -> Kết nối Wi-Fi -> Master -> Mở kho.
Quản lý danh sách client AP thực hiện trên TFT khi bật AP, không phải USB.

5. An toàn và dữ liệu
- Không sửa firmware. Api TLS, xác thực dấu SHA-256 và Wired.cs giữ nguyên.
- PIN, Master, kho dữ liệu, passkey và vân tay không bị thay đổi chỉ vì
  nâng cấp ứng dụng. Khi dùng các chức năng ghi/xóa, vẫn cần xác nhận.
- Không lưu Master, PIN, mật khẩu account hay mã phiên xuống ổ đĩa.
  Không đọc trả về mật khẩu account. Không bỏ qua kiểm tra chứng chỉ TLS.
- Không dùng KHỞI TẠO KHO TRỐNG nếu cần khôi phục dữ liệu cũ.
  Nút chỉ bật sau khi thiết bị báo chưa có kho, và hỏi xác nhận.
- Không có khôi phục Master đã quên hoặc bypass FIDO. Hãy dùng phương thức
  đăng nhập dự phòng và backup đã tạo trước.
- Trước khi nạp FW/khôi phục, ưu tiên backup. Không erase_flash tùy tiện.
- Gói firmware và backup có thể chứa khóa bí mật, cần giữ riêng tư.

6. Kiểm thử nhanh trên Windows
- Mở EXE, kiểm tra 8 trang, đổi sáng/tối, resize ở tỷ lệ 100%/125%/150%.
- Kiểm tra kết nối đúng USB trước, Wi-Fi riêng sau; dùng tệp SHA-256 sai
  phải bị từ chối; không thử PIN thật nhiều lần để tránh khóa.
- Chỉ đọc danh sách tài khoản và vân tay trước; kiểm tra tìm kiếm.
- Vào TFT, tải cấu hình và xem trước, không cần bấm Lưu.
- Khóa kho, kiểm tra dữ liệu danh sách không còn hiển thị.
- Thao tác ghi/xóa chỉ thử bằng dữ liệu thử nghiệm có bản sao lưu.

3.2.7 Universal preview: Trong Truy cập nhanh → Bluetooth AutoType, Tải Bluetooth,
chọn địa chỉ và Quên thiết bị. Yêu cầu firmware 3.6.0 và kho đã mở qua Wi-Fi hoặc COM.
TFT giữ OK + vân tay để xóa. Không có chức năng AutoType từ xa.
Bản này chỉ có nguồn C# và BUILD_AND_OPEN.bat; chưa chạy compiler Windows tại đây.


3.2.7: Theme Gallery 33 phối màu, xem trước 6 màn hình mẫu. Các màn hình ngoài khởi động là mô phỏng cục bộ; firmware 3.6.9 chỉ lưu cấu hình giao diện/theme đã hỗ trợ qua API startup.
