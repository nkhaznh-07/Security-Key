# PrivateKey Studio Desktop 4.1.0 · PHANTOM ORIGIN

Ứng dụng WinForms x64 nhúng WebView2. Giao diện nằm trong EXE. Mã C# trao đổi trực tiếp với cửa sổ qua WebMessage, không mở cổng localhost. Chỉ liên kết kiểm thử WebAuthn.io mở trình duyệt ngoài. Phiên bản dành cho PrivateKey S3 3.7.0 LAB. Tùy biến © 2026 Nguyễn Duy Khánh. Giữ các giấy phép đi kèm khi sao chép.

## Tạo bản chạy trên Windows 11 x64

1. Giải nén toàn bộ ZIP vào thư mục có quyền ghi. Đóng Studio cũ. Kết nối Internet bình thường trước khi chuyển sang Wi-Fi của thiết bị.
2. Chạy BUILD_AND_OPEN.bat bằng tài khoản thông thường. Tệp này dùng curl và tar của Windows để tải và giải nén Microsoft.Web.WebView2 1.0.2903.40 từ NuGet. Trình biên dịch csc.exe của .NET Framework 4.8 tạo Desktop\PrivateKeyStudio.exe và mở ứng dụng. Không dùng PowerShell. Nếu không tải được, tải thủ công gói từ https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.2903.40 và đặt đúng tên Microsoft.Web.WebView2.1.0.2903.40.nupkg cạnh BAT. Chỉ dùng gói chính thức.
3. Nếu thiếu Microsoft Edge WebView2 Evergreen Runtime, tải bản x64 từ https://developer.microsoft.com/microsoft-edge/webview2/ rồi chạy lại EXE. SDK dùng để biên dịch và Runtime dùng để chạy là hai thành phần riêng.
4. Lần sau chạy Desktop\PrivateKeyStudio.exe. Có thể sao chép nguyên thư mục Desktop sang ổ di động. Giữ cả WebView2Loader.dll, Microsoft.Web.WebView2.Core.dll và Microsoft.Web.WebView2.WinForms.dll bên cạnh EXE. Máy đích cần có Runtime và .NET Framework. WebView2 có thể lưu dữ liệu cục bộ trong %LOCALAPPDATA%\PrivateKeyStudio\WebView41. Ứng dụng tắt tự lưu mật khẩu và tự điền của WebView2.
5. Đây là gói mã nguồn, chưa có EXE biên dịch sẵn hoặc chữ ký số. Khi bị chính sách hệ thống chặn, không tắt bảo vệ. Nếu biên dịch lỗi, giữ lại thông báo đầu tiên kèm mã CS để chẩn đoán.

## Kết nối và bảo vệ dữ liệu

- USB/COM — chọn Quản lý USB trên TFT, xác thực vân tay chính, kết nối cổng CH343 bằng cáp dữ liệu. Chọn đúng COM trong Studio. Cổng USB HID dùng cho Security Key và bàn phím là chức năng riêng.
- Wi-Fi — mở quản lý Wi-Fi trên TFT, xác thực, nối PC vào mạng thiết bị và chọn Wi-Fi trong Studio. Địa chỉ thiết bị là https://192.168.4.1.
- Cả hai cách đều cần dashboard_fingerprint.txt của đúng bản đã nạp. Kiểm tra dấu SHA-256 từ nguồn tin cậy rồi bấm Xác minh và kết nối. Nếu không khớp, kiểm tra gói và ngày giờ máy. Không nhập Master khi chưa xác minh.
- Mở kho bằng Master đang dùng. PIN AutoType 6 số và PIN FIDO là hai mã riêng. Nếu đáng lẽ đã có dữ liệu mà ứng dụng yêu cầu tạo kho trống, dừng lại và kiểm tra thiết bị.
- Khóa kho và ngắt kết nối trước khi rút cáp. Khi đóng cửa sổ, ứng dụng cố kết thúc phiên. Sau khoảng 5 phút không có thao tác API, ứng dụng kiểm tra khi nhận thông điệp tiếp theo và cố đóng phiên. Nếu mất kết nối, thoát quản trị trên TFT. Xuất mẫu đang chỉnh trước khi đóng.

## Kiểm tra lần đầu

1. Đọc đúng phiên bản ở Kết nối. Mở Kho tài khoản, Vân tay & PIN và Bluetooth để kiểm tra thông tin. Với Security Key, chỉ nhập PIN FIDO khi hiểu thao tác. Không thử đoán PIN.
2. Vào Giao diện TFT → Đọc TFT → Xuất .pktheme để lưu mẫu gốc. Khi chưa đọc, hình ban đầu là mẫu 09 của Studio. Tệp PK1 chỉ lưu bố cục, thanh trạng thái, biểu tượng, kiểu vạch, thứ tự menu, nền, chữ và màu mục chọn. Các thuộc tính có dấu * chỉ mô phỏng. Xuất tệp không ghi lên S3.
3. Chọn một trong 24 mẫu. Nếu chênh lệch độ sáng chữ và nền dưới 115, bấm Tự chọn màu chữ. Bấm Thử 15s, sau đó Hủy thử. Chỉ bấm Áp dụng và lưu nếu muốn thay đổi cấu hình thật. Đọc lại sau khi lưu để đối chiếu.
4. Màn hình khởi động quản lý tên, logo, thời gian, màu và thử RGB theo giới hạn firmware. Hiệu ứng ZW111 dùng cấu hình từng trạng thái. Làm theo yêu cầu xác thực trên TFT. Phím tắt cho phép gán thao tác và chọn tài khoản yêu thích. AutoType thực hiện từ thiết bị.
5. Chỉ thử thay đổi trên tài khoản thử nghiệm. Xóa tài khoản hay passkey có thể làm mất quyền đăng nhập. Chuẩn bị phương thức đăng nhập dự phòng trước khi quản lý khóa.

## Phạm vi

Giao diện có Sáng, Tối và Theo hệ thống. Ctrl+K tìm nhanh, Ctrl+S xuất mẫu khi ở trình chỉnh TFT. Nếu trình duyệt giữ phím tắt, dùng nút trong cửa sổ. Chẩn đoán hỗ trợ quét COM và gọi trạng thái. Kiểm tra firmware chỉ tính và so SHA-256. Dùng bộ nạp riêng để nạp hoặc sao lưu flash. Quản lý máy khách AP trên TFT. Ứng dụng không tự nạp firmware, xóa flash hay đặt lại PIN. Không có chức năng khôi phục Master đã mất.

Đã kiểm tra JavaScript và điều hướng trên Chromium với phản hồi mô phỏng. Chưa biên dịch, chạy thử trên Windows hoặc kiểm tra với ESP32-S3 thật. Nếu gặp lỗi, ghi lại thông báo và thao tác, che tên tài khoản, PIN, Master và mã phiên trước khi chia sẻ.
