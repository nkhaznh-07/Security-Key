# PrivateKey Studio 4.0.0 Portable · PHANTOM ORIGIN

Bản tích hợp thử nghiệm cho PrivateKey S3 3.7.0 LAB. Tùy biến © 2026 Nguyễn Duy Khánh. Giữ giấy phép Inter và Lucide trong Web. Giao diện dựa trên mẫu 4.0, giao tiếp dựa trên Studio 3.3.1 và các biểu mẫu của firmware 3.7.0.

## Mở lần đầu trên Windows 11

1. Giải nén cả thư mục vào nơi có quyền ghi. Đóng bản Studio và monitor cũ. Chạy BUILD_AND_OPEN.bat bằng tài khoản thường. Cần .NET Framework 4.8 có csc.exe và Edge hoặc trình duyệt Chromium hiện đại. Không cần PowerShell, Node hay tải thư viện. Nếu máy chặn chạy ứng dụng, kiểm tra chính sách với quản trị viên, không tắt bảo vệ.
2. Nếu biên dịch thành công, cửa sổ Studio mở ra. Lần sau chạy PrivateKeyStudio_4.0.0.exe. Các tài nguyên Web được nhúng vào EXE. Giữ cả thư mục để có thể biên dịch lại. Bản này chưa ký số. Tính portable không ngăn trình duyệt lưu lịch sử, tải xuống hoặc đề nghị lưu mật khẩu.
3. Trang mặc định là Giao diện TFT. Mở Kết nối thiết bị để thao tác với S3. Nếu chỉ mở Web/index.html thì chỉ dùng được phần ngoại tuyến. Không tải lại cửa sổ ứng dụng bằng F5 vì mã phiên chỉ được cung cấp khi mở. Nếu cần, đóng cửa sổ, chờ phiên cũ giải phóng COM rồi chạy lại EXE.

## Kết nối và bảo vệ dữ liệu

- USB/COM — chọn Quản lý USB trên TFT, xác thực vân tay chính, kết nối cổng CH343 bằng cáp dữ liệu. Chọn đúng COM trong Studio. Cổng USB HID dùng cho Security Key và bàn phím là chức năng riêng.
- Wi-Fi — mở quản lý Wi-Fi trên TFT, xác thực, nối PC vào mạng thiết bị và chọn Wi-Fi trong Studio. Địa chỉ thiết bị là https://192.168.4.1.
- Cả hai cách đều cần dashboard_fingerprint.txt của đúng bản đã nạp. Kiểm tra dấu SHA-256 từ nguồn tin cậy rồi bấm Xác minh và kết nối. Nếu không khớp, kiểm tra gói và ngày giờ máy. Không nhập Master khi chưa xác minh.
- Mở kho bằng Master đang dùng. PIN AutoType 6 số và PIN FIDO là hai mã riêng. Nếu đáng lẽ đã có dữ liệu mà ứng dụng yêu cầu tạo kho trống, dừng lại và kiểm tra thiết bị.
- Cầu nối chỉ lắng nghe tại 127.0.0.1 trên cổng ngẫu nhiên. Không chia sẻ địa chỉ phiên. Dùng trên máy tin cậy, từ chối lưu thông tin đăng nhập trong trình duyệt. Sau khoảng 5 phút không gọi API thiết bị, Studio cố đóng phiên. Hãy bấm Khóa kho, ngắt kết nối và thoát quản trị trên TFT trước khi rút cáp. Nếu mất kết nối, xác nhận trên TFT. Tiến trình tự thoát sau khoảng 95 giây không nhận tín hiệu từ cửa sổ.

## Kiểm tra lần đầu

1. Đọc đúng phiên bản ở Kết nối. Mở Kho tài khoản, Vân tay & PIN và Bluetooth để kiểm tra thông tin. Với Security Key, chỉ nhập PIN FIDO khi hiểu thao tác. Không thử đoán PIN.
2. Vào Giao diện TFT → Đọc TFT → Xuất .pktheme để lưu mẫu gốc. Khi chưa đọc, hình ban đầu là mẫu 09 của Studio. Tệp PK1 chỉ lưu bố cục, thanh trạng thái, biểu tượng, kiểu vạch, thứ tự menu, nền, chữ và màu mục chọn. Các thuộc tính có dấu * chỉ mô phỏng. Xuất tệp không ghi lên S3.
3. Chọn một trong 24 mẫu. Nếu chênh lệch độ sáng chữ và nền dưới 115, bấm Tự chọn màu chữ. Bấm Thử 15s, sau đó Hủy thử. Chỉ bấm Áp dụng và lưu nếu muốn thay đổi cấu hình thật. Đọc lại sau khi lưu để đối chiếu.
4. Màn hình khởi động quản lý tên, logo, thời gian, màu và thử RGB theo giới hạn firmware. Hiệu ứng ZW111 dùng cấu hình từng trạng thái. Làm theo yêu cầu xác thực trên TFT. Phím tắt cho phép gán thao tác và chọn tài khoản yêu thích. AutoType thực hiện từ thiết bị.
5. Chỉ thử thay đổi trên tài khoản thử nghiệm. Xóa tài khoản hay passkey có thể làm mất quyền đăng nhập. Chuẩn bị phương thức đăng nhập dự phòng trước khi quản lý khóa.

## Phạm vi

Giao diện có Sáng, Tối và Theo hệ thống. Ctrl+K tìm nhanh, Ctrl+S xuất mẫu khi ở trình chỉnh TFT. Nếu trình duyệt giữ phím tắt, dùng nút trong cửa sổ. Chẩn đoán hỗ trợ quét COM và gọi trạng thái. Kiểm tra firmware chỉ tính và so SHA-256. Dùng bộ nạp riêng để nạp hoặc sao lưu flash. Quản lý máy khách AP trên TFT. Ứng dụng không tự nạp firmware, xóa flash hay đặt lại PIN. Không có chức năng khôi phục Master đã mất.

Đã kiểm tra JavaScript và điều hướng trên Chromium với phản hồi mô phỏng. Chưa biên dịch, chạy thử trên Windows hoặc kiểm tra với ESP32-S3 thật. Nếu gặp lỗi, ghi lại thông báo và thao tác, che tên tài khoản, PIN, Master và mã phiên trước khi chia sẻ.
