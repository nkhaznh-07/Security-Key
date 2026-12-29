# PrivateKey S3 3.6.7 LAB • Studio 3.2.4
Chạy tất cả ô notebook trên Google Colab. Notebook nhúng mã nguồn và tạo gói ZIP riêng gồm BIN, dấu chứng chỉ và bộ nạp Windows. Đọc windows/HUONG_DAN.txt. Mã nguồn chưa có BIN. Bản LAB không bật Secure Boot hay Flash Encryption, chưa kiểm thử phần cứng, không dùng cho tài khoản quan trọng.

## Đèn ZW111
1. Dùng firmware 3.6.7. Trên máy tính chạy Studio/BUILD_AND_OPEN.bat, kết nối COM hoặc Wi-Fi, chọn dashboard_fingerprint.txt mới và mở kho. Chọn Vân tay & PIN → Đèn ZW111 → Đọc cấu hình. Trên điện thoại mở dashboard Wi-Fi của thiết bị, mở kho và tìm Đèn ZW111 trong phần Vân tay.
2. Chọn màu rồi chọn Sáng liên tục, Thở, Nhấp nháy, Sáng dần hoặc Tắt dần. Tự động trả quyền điều khiển cho cảm biến. Tắt dùng để tắt đèn. Màu cuối chỉ áp dụng khi thở.
3. Chu kỳ 0 dùng lệnh cơ bản. 1–100 tương ứng 0,1–10 giây, cần hỗ trợ lệnh mở rộng. Số lần 0 lặp liên tục, 1–255 lặp hữu hạn. Thiết bị gửi lại hiệu ứng khi khởi tạo cảm biến sau cấp nguồn. Hiệu ứng kết quả có thể bị cắt ngắn khi trở về bình thường hoặc bắt đầu quét tiếp.
4. Gợi ý thử Xanh dương → Thở → Tím, chu kỳ 20, lặp 0. Lưu đèn ZW111, nhập PIN AutoType đang dùng, giữ OK trên TFT rồi quét vân tay chính.
5. Khi chuyển giữa tự động và thủ công, ngắt hẳn nguồn cảm biến (kể cả pin nếu có), cấp lại rồi mở một chức năng dùng vân tay. Lần đầu có thể lưu chờ cấp lại nguồn. Đọc cấu hình chỉ phản ánh dữ liệu lưu. Nếu không thấy hiệu ứng thử chu kỳ 0, cùng màu. Nếu vẫn lỗi chọn Tự động và cấp lại nguồn. Phần cứng khác phiên bản có thể không hỗ trợ. Không cần xóa mẫu.
6. Lưu từng trạng thái trước khi chuyển. Nếu đang tự động, lưu Bình thường → Tắt hoặc chọn một màu trước, cấp lại nguồn cảm biến rồi cấu hình các trạng thái khác. Tự động ở Bình thường tạm ngưng các hiệu ứng riêng và giữ lại lựa chọn đã lưu. Theo bình thường ở ba mục khác dùng cấu hình nền.
7. Gợi ý kiểm thử sau khi đã lưu
   - Bình thường → Tắt. Mở một chức năng dùng cảm biến để khởi tạo ZW111.
   - Chờ quét → Xanh dương, Thở, chu kỳ 20, lặp 0. Nhấc tay rồi chờ TFT yêu cầu đặt tay.
   - Quét thành công → Xanh lá, Sáng liên tục. Đặt đúng ngón chính.
   - Quét thất bại → Đỏ, Nhấp nháy, chu kỳ 4, lặp 2. Dùng Quét kiểm tra và thử một ngón chưa đăng ký sau bước xác nhận chủ sở hữu. Tránh thử sai liên tục.
8. Dùng cho xác thực chủ sở hữu và bước đối chiếu vân tay trong quản trị. Không áp dụng cho từng ảnh khi đăng ký mẫu hoặc lần thiết lập chủ đầu tiên. Kết quả đèn chỉ phản ánh đối chiếu vân tay, không xác nhận PIN hay đăng nhập website. Khi cảm biến hoạt động bình thường, firmware yêu cầu trở về nền sau khoảng 1 giây hoặc thay hiệu ứng khi quét tiếp. Hủy thao tác không tính là sai ngón. Nếu module không nhận lệnh, xem TFT và log LED scene. Mỗi lệnh hiệu ứng lúc quét có thể chờ phản hồi khoảng 100 ms. Không có thời gian chờ 1 giây chặn xác thực.
9. Dữ liệu cũ led366/led363 làm nền. Lần đầu ba trạng thái còn lại theo nền. Thay đổi được lưu riêng, không ghi mẫu vân tay. Đọc lại từng trạng thái sau khi khởi động. Nếu đèn không đúng màu hoặc nhịp hãy thử chu kỳ 0 trước.

## Kết nối BLE 3.6.7
- Sau Ghép nối mới, nhấn OK để xác nhận máy nhận trong 45 giây. Nhấn OK lần nữa hoặc chờ 10 giây để trở về mục Thử bàn phím. Không giữ OK ở menu Bluetooth nếu muốn giữ kết nối.
- Trong menu Bluetooth, kết nối tin cậy đã xác thực được giữ tối đa 5 phút không thao tác, nếu máy nhận vẫn duy trì liên kết. Không cho phép gửi phím khi chờ. Nhập BLE và Thử bàn phím yêu cầu xác thực lại và dùng lại liên kết. Chế độ khách không giữ kết nối sau phiên.
- Thoát menu Bluetooth, chuyển sang khách, ghép mới hoặc quản lý danh sách sẽ đóng liên kết. Thời gian chọn tài khoản vẫn giới hạn 180 giây tính cả lúc tìm máy. Nếu mất liên kết trong lúc gửi, dừng, kiểm tra ô nhập, không gửi lại tự động. Khi thiết lập bàn phím tin cậy, có thể thử lại một lần với lỗi liên kết tạm thời trước khi gửi. Kiểm tra đúng máy đích mỗi lần.
- Chẩn đoán qua MONITOR.bat, COM CH343 115200. Local BLE stop requested là lệnh dừng từ firmware. Host disconnected ... local=0 là mất liên kết trước khi chạy lệnh dừng, chưa đủ để kết luận nguyên nhân. Nếu thấy lại ESP-ROM, kiểm tra dòng rst và log khởi động. Chỉ chia sẻ các dòng pk_ble và rst đã che định danh. Không chia sẻ BIN, file sao lưu hay mã bí mật.

## Kiểm tra trước khi dùng tài khoản
1. Đặt con trỏ vào Notepad trống và chọn bàn phím US. Trên TFT mở Bluetooth → Thử bàn phím. Nhập PIN AutoType và quét vân tay chính. Kho sẽ khóa lại trước khi phát Bluetooth.
2. Tìm PrivateKey-S trên máy nhận. Đối chiếu mã ghép nếu được hỏi. Xác nhận đúng địa chỉ bằng OK. Giữ OK một giây rồi nhả, quét vân tay theo màn hình. Nếu chờ Caps Lock, bấm Caps trên PC và đợi xác nhận tắt. Không bấm thêm nút trong lúc gõ.
3. Kết quả cần thấy là demo123, không có Enter. TFT chỉ báo việc gửi phím, không kiểm tra được nội dung nhận trên máy. Phép thử này không cần tạo tài khoản. Nếu lỗi hãy xem MONITOR.bat, không reset dữ liệu.
4. Studio nằm trong thư mục Studio của gói Colab. Chạy BUILD_AND_OPEN.bat trên Windows lần đầu, sau đó OPEN_STUDIO.bat.

## TFT
- Nhập USB và phím tắt AutoType/yêu thích đi thẳng USB, cần cổng USB native. COM dùng để nạp, xem log và quản trị.
- Bluetooth → Nhập BLE dùng bàn phím không dây. Có thể ghép ngay lúc nhập. Chọn Nhập khách chỉ khi máy hỗ trợ kết nối xác thực không lưu ghép nối. Ghép nối mới giữ liên kết khi quay về menu Bluetooth. Thiết bị đã lưu quản lý các máy đã ghép.
- Tạo tài khoản giả trong Studio, tên đăng nhập demo123, đặt cách nhập là Hỏi mỗi lần hoặc Chỉ tên đăng nhập. Tạm tắt Bluetooth trên các máy khác. Trên TFT chọn Nhập BLE, PIN AutoType → vân tay chính → tìm PrivateKey-S trong Add device → Bluetooth nếu máy chưa ghép. Chỉ chấp nhận nếu mã hai bên giống nhau. UP hủy. Khi kết nối xong, chọn tài khoản → Chỉ tên đăng nhập. Máy cần hỗ trợ so khớp mã và bật thông báo HID.
- Xác nhận đúng máy nhận bằng OK. Mở Notepad trống, chọn bàn phím US, tắt bộ gõ tiếng Việt. Giữ OK 1 giây, nhả, quét lại vân tay. Khi chờ Caps hãy nhấn Caps Lock trên bàn phím PC. Máy phải báo Caps OFF. Chờ 3 giây, không bấm nút khi đang nhập. Kiểm tra chữ demo123. Kết quả gửi thành công chỉ xác nhận phía thiết bị gửi. Không thử mật khẩu thật trong Notepad.
- Tự đăng nhập gửi tên, Enter, chờ 2,5 giây, mật khẩu và Enter cuối. Nên dùng Enter + OK nhập pass khi trang tải chậm. Không kiểm tra được cửa sổ đích. Chọn đúng ô trước khi gõ. OK về tài khoản, giữ OK để quay lại. Kết nối có thể dùng lại trong phiên 180 giây nếu máy vẫn kết nối. Khi đóng phiên, kho khóa lại và kết nối tin cậy có thể được giữ ở menu Bluetooth. Không chuyển sang USB khi BLE lỗi.
- Nếu Chờ máy bật HID kéo dài, máy chưa đăng ký nhận phím. Nếu lỗi Caps, máy chưa báo trạng thái cần thiết. Kiểm tra MONITOR, tìm Host connected, Auth, Input subscription=1, disconnect. Không gửi mã PIN, mật khẩu hay file BIN. Một số máy không hỗ trợ đủ các yêu cầu trên.
