# PrivateKey S3 3.3.0 — Secure Wired Management (thử nghiệm)

## Quản trị có dây đầy đủ
- Menu mới **Quản lý USB**: chỉ mở sau xác thực vân tay chính. Dùng UART0/CH343 115200, không bật AP hoặc Wi-Fi STA. Cổng Native USB vẫn dành cho FIDO và AutoType.
- Studio 2.1 kết nối bằng TLS 1.2 trong frame PK33. Bridge chỉ nối đến HTTPS server nội bộ cùng firmware; không có API plaintext UART. SHA-256 chứng chỉ phải lấy từ đúng gói flash mới.
- Kho tài khoản, Master, PIN AutoType, Passkey, vân tay và startup dùng chung handlers đã có; thêm/sửa/xóa có cùng kiểm tra xác thực. Không tạo kho tự động.
- Wi-Fi vẫn hoạt động như 3.2.0 trong chế độ riêng; danh sách thiết bị AP chỉ dùng ở chế độ Wi-Fi.
- Giữ UP đóng chế độ, phiên tối đa 300 giây. Thoát USB management trước khi monitor/nạp firmware.
- Không đổi partition hoặc định dạng lưu. Cần backup trước khi flash. Chưa xác nhận build ESP-IDF 5.5, Windows .NET hay bo thật.


## Tối ưu hiệu năng kế thừa từ 3.2.0
- CPU mặc định 240 MHz (ESP-IDF 5.5, kiểm tra cấu hình build), không thay đổi số vòng PBKDF2: vault 180.000, FIDO 40.000. Cấu hình 240 MHz có thể tăng tiêu thụ điện; chưa đo trên bo.
- USB nhận gói bằng hàng đợi như trước; khi đợi vân tay, timeout chờ hàng đợi giảm từ 10 xuống 2 ms. Khi rảnh vẫn 10 ms. USB được khởi tạo trong lúc splash 5 giây, không bật quyền FIDO/HID trước khi người dùng chọn chế độ chức năng.
- ZW111: đọc tối đa 128 byte/lần, giữ phần ACK chưa xử lý; vẫn kiểm tra địa chỉ/độ dài/checksum/trình tự ACK, flush dữ liệu khi gửi lệnh. Chu kỳ gọi owner tick trong AutoType 20 -> 5 ms (giá trị delay danh nghĩa; hàm delay thêm một tick). Không đổi baud trên cảm biến; giữ 57600 ưu tiên và danh sách dò cũ. Không thay đổi ngưỡng đối chiếu, số lần thất bại, khóa, thời hạn, yêu cầu quét mới.
- TFT: task riêng core 1 trên dual-core, SPI DMA interrupt đồng bộ (UI chờ hoàn tất, CPU có thể xử lý việc khác), CS và giới hạn 3840 byte như cũ. Header chỉ gửi lại khi đổi USB/khung đầu; menu gửi card thay đổi và footer; splash gửi 6 hàng progress. Vẽ lại framebuffer logic như cũ để giữ font/giao diện. Không thêm framebuffer.
- Lượng pixel RGB565 mỗi lần truyền: toàn màn 40960 byte; thanh tiến trình 1536 byte (-96,25%); thay đổi lựa chọn menu 19456 byte (-52,5%); menu không đổi lựa chọn 7680 byte (-81,25%); thân màn khác 33024 byte (-19,375%). Chỉ tính payload, không tính overhead lệnh SPI; không đồng nhất với FPS hoặc thời gian xác thực.
- AutoType: nghỉ bổ sung giữa ký tự 20 -> 5 ms, vẫn đợi endpoint HID sẵn sàng trước press/release. Giữ 3 giây chọn đúng trường, 2,5 giây đợi trang sau Enter, 1 giây để hủy Enter cuối; không giảm các khoảng chờ an toàn/ tương thích website. Hai lần quét chủ trong AutoType, PIN và phím xác nhận không đổi.
- Đo thời gian qua UART MONITOR.bat: log `Owner verified; scan elapsed=... ms` (gồm thời gian chờ đặt ngón từ lệnh scan), `PIN unlock completed in ... ms` (gồm KDF, NVS và giải mã), `FIDO post-touch processing=... ms` (gồm xử lý và gửi phản hồi). Không ghi PIN, username, password, mẫu vân tay. Không chia sẻ log/backup có dữ liệu riêng.
- Kiểm thử trên máy tính: UART ACK nhiều gói/khối, phân mảnh, checksum sai, giới hạn, flush; SPI full/partial, mô phỏng pixel chính xác, HID pacing và chặn thao tác, bộ hồi quy native. Không có ESP-IDF/bo vật lý trong phiên phát triển; Colab build thật và kết quả trên bo cần xác minh. Không cam kết mức tăng tốc tổng.
- Kiểm thử trên bo: 1) nạp giữ NVS; 2) reset, log App version 3.3.0 và CPU 240 MHz; 3) kiểm tra TFT màu, logo, nút, menu; 4) kiểm tra FIDO tài khoản thử trên WebAuthn.io, thử ngón sai, hủy/rút cáp; 5) kiểm tra AutoType bằng Notepad/tài khoản thử với cả Caps Lock bật/tắt, kiểm tra website 2 bước, hủy trước Enter cuối; 6) thực hiện 10 lượt mỗi bản cùng máy/ngón, so sánh trung vị thời gian từng công đoạn. Nếu có lỗi, nạp lại 3.1.2 bằng chế độ giữ dữ liệu; đừng erase_flash.

## Giữ nguyên tính năng 3.1.2

- TFT ST7735 128×160: font Noto Sans Regular, 4-bit (16 mức phủ), hòa màu trên RGB565, Unicode UTF-8 có dấu tiếng Việt; 10/11/15 px và số PIN 22 px. Tự thu nhỏ theo chiều rộng, giữ dấu và hỗ trợ dạng tổ hợp dấu trong phần hiển thị. Menu, trạng thái và hướng dẫn chính được Việt hóa; tên tài khoản hiển thị nguyên dấu, phân biệt hoa/thường. Dữ liệu username/password dùng HID US ASCII như cũ, không tự chuyển tiếng Việt.
- Mục Wi-Fi → mở kho bằng Master → **Màn hình khởi động**: đổi tiêu đề, dòng phụ (18/20 ký tự Unicode), 12 phối màu có sẵn, hoặc tự chọn màu nhấn và nền (RGB565). Logo có 6 biểu tượng hoặc ảnh PNG/JPG/WebP chuyển ở trình duyệt thành 24×24 RGB565; hiển thị 48×48 pixel, giữ ảnh theo tỉ lệ, alpha 1-bit. Xem trước chỉ mô phỏng; font/biểu tượng trên TFT có thể khác ít pixel. Ảnh gốc không gửi lên mạng.
- Bấm Lưu khởi động, tắt Wi-Fi và khởi động lại. Cấu hình ghi riêng namespace pkstartup, key splash2; đọc cấu hình 3.1.0 cũ nếu chưa có bản mới. Không xóa key splash cũ. Nếu NVS lỗi/hết chỗ, Dashboard báo lỗi, không reset hoặc xóa dữ liệu.
- Giữ GPIO, UART ZW111, FIDO PIN, PIN AutoType, kho tài khoản và phân vùng. Giữ màn 5 giây, mục tiêu 30 FPS và RGB test 250 ms/màu. Không bảo đảm FPS thực tế khi chưa đo trên bo. Chữ Unicode không hỗ trợ ngoài bảng Latin/Vietnamese; ký tự không hỗ trợ dùng dấu hỏi hoặc từ chối trong cấu hình khởi động.
- Cài: mở notebook 3.3.0 trên Colab CPU, chạy ô đầu và tải ZIP Flash Windows. Chọn nâng cấp giữ dữ liệu (chế độ nhanh khi phân vùng khớp). Nên lưu riêng backup full 16 MB trước. Bộ nạp không thực hiện erase flash. Không cần ESP-IDF trên máy Windows; chương trình Studio 1.0.1 vẫn đo log, nhưng chức năng repair của nó chỉ nhận nguồn 3.1.0, dùng bộ nạp Windows 3.3.0 thay cho repair Studio.
- Kiểm thử host: native tests (ASan/UBSan, tắt LeakSanitizer do môi trường), TFT tất cả UI state và guard buffer, DMA, PIN/biometric, startup UTF-8/di trú NVS mock/logo/màu, syntax JS. Chưa build ESP-IDF thực tế hoặc thử trên thiết bị. Notebook kiểm tra nguồn, phiên bản app, phân vùng, SHA-256 trước tạo bộ nạp. 
- Font bitmap tạo từ Noto Sans Regular, giấy phép SIL OFL: firmware_source/FONT_LICENSE.txt, công cụ gen_font.py. Không cần cài font hoặc Pillow trên ESP32/Windows.


## Nâng cấp
- Giữ nguyên PIN AutoType 6 số đã có, PIN FIDO, Master Password, dữ liệu vault/resident và GPIO. Không reset / erase flash. Windows flasher chọn 1 nếu kiểm tra layout và version thành công; backup full 16 MB riêng tư trước nếu chưa có.
- Wi-Fi SSID PrivateKey-S3, mật khẩu 8 chữ số ngẫu nhiên mỗi lần mở AP (không phải PIN, không cố định), WPA2, 3 thiết bị, 5 phút. Mật khẩu ngắn hơn nên yếu hơn trước; chỉ bật AP lúc dùng. HTTPS tự ký: xác minh chứng chỉ theo hướng dẫn hiện có; không nhập bí mật nếu không xác minh được.
- Dashboard https://192.168.4.1 > mở kho bằng Master hiện tại > Vân tay ZW111. Danh sách tự đọc owner ID cũ, tên ban đầu "Van tay ban dau". Không bắt buộc đăng ký lại. Chỉ quản lý tối đa 10 ID, không vượt dung lượng cảm biến.
- Thêm vân tay: đặt tên, nhập PIN AutoType 6 số hiện tại, giữ OK khi TFT yêu cầu, quét vân tay chính CŨ. Sau đó nhấc tay, làm theo TFT đặt/nhấc NGÓN MỚI nhiều lần; quét lại đúng ngón mới để lưu. Nếu đang gần hết phiên, mở lại Wi-Fi. Một thao tác quét tại một thời điểm, các truy vấn khác có thể chờ.
- Quét kiểm tra: PIN cũ, giữ OK, quét chính cũ, sau đó quét ngón cần nhận diện. Chỉ ID có tên trong danh sách được công nhận; không xuất ảnh hoặc mẫu vân tay.
- Đổi tên: chọn mục, tên mới, PIN cũ, giữ OK và quét chính cũ.
- Đặt làm chính: chọn vân tay phụ, PIN cũ, giữ OK, quét chính cũ rồi nhấc tay và quét ngón mới chọn. Chỉ sau khi xác minh ngón đó mới cập nhật pkbio/owner. Chính cũ chuyển thành phụ. Các chức năng vốn yêu cầu owner (FIDO, AutoType, mở AP) chỉ chấp nhận chính mới; không bỏ PIN/FIDO PIN. Không hỗ trợ xóa mẫu trong bản này.
- Khi quét UP để hủy; nếu đã lưu template trong sensor nhưng chưa lưu danh sách thành công, template đó không được tin cậy hoặc ghi đè. Khi cancel lỗi, reboot; nếu chính bị thiếu, không tự chọn ngón khác. Không thay module hoặc xóa NVS để thử.
- Kiểm thử: giữ nguyên PIN với tài khoản giả; thêm ngón khác, quét kiểm tra đúng tên, quét ngón lạ bị từ chối, đổi chính, đóng Wi-Fi và kiểm tra FIDO/AutoType (ngón chính cũ phải bị từ chối), khởi động lại và xác minh tên/chính vẫn còn. Chỉ đổi chính khi cả 2 ngón hoạt động tốt. Không phản hồi FIDO khi đang ở mode Wi-Fi. Không đảm bảo dữ liệu trên bo lỗi.
- Chưa build ESP-IDF hay kiểm tra sensor/TLS/USB thực tế. Host tests chỉ kiểm tra logic. ZW111 UART chưa có bảo mật chống giả mạo; chưa Secure Boot / Flash Encryption; không dùng làm khóa duy nhất cho tài khoản quan trọng. Chỉ dùng dữ liệu thử khi đang kiểm tra.
- Thiết bị giữ 1 vân tay chính để xác thực; vân tay phụ không tự động mở khóa. Không có xóa/thay PIN ngầm. PIN management/Passkey management hiện có giữ nguyên.

## Lịch sử các bản trước
# PrivateKey S3 3.0.6 — Caps Lock Guard
- Trước mọi chế độ AUTO TYPE, sau xác thực/chọn tài khoản/xác nhận vật lý, đọc HID keyboard LED bit Caps Lock. Nếu OFF, không gửi phím Caps Lock. Nếu ON, gửi phím 0x39 đúng một lần rồi chờ host xác nhận OFF (tối đa 2 giây). Giữ Caps Lock tắt sau khi xong, không khôi phục ON.
- Host không phải lúc nào cũng gửi LED report lúc kết nối. TFT CHECK HOST LED / PRESS PC CAPS LOCK: nhấn Caps Lock trên bàn phím máy tính một lần để host gửi trạng thái. Chờ tối đa 12 giây; nếu chưa xác nhận OFF thì hủy, không gõ thông tin. Không tự đoán trạng thái. Nhấn nút vật lý trên ESP hoặc rút USB để hủy.
- Trong khi gõ, mỗi ký tự và Enter đều yêu cầu host báo OFF, USB còn kết nối, không có nút hủy. Nếu trạng thái đổi trong lúc nhập, dừng; có thể còn dữ liệu đã nhập một phần trong ô, hãy xóa thủ công trước khi thử lại. Không thể đọc tiêu điểm/IME/bố cục bàn phím hay kiểm tra đăng nhập thành công; dùng US layout, thử tài khoản giả trước.
- HID LED output trên interface 1, FIDO interface 0 không thay đổi. Reset trạng thái LED qua event callback TinyUSB; không đổi descriptor USB, phân vùng hay sơ đồ chân. Nâng cấp nhanh từ 3.0.5, không erase flash.
- Test mô phỏng trạng thái OFF/ON/UNKNOWN, timeout, lỗi gửi, rút USB, hủy. Chưa build ESP-IDF thực tế hoặc kiểm thử LED report trên Windows/bo thật.

# PrivateKey S3 3.0.6 — Auto Login
- AUTO TYPE > chọn tài khoản > từ USER ENTER PASS nhấn DOWN một lần tới AUTO LOGIN. Chọn OK, giữ OK để xác nhận, quét vân tay như cũ. Gõ username, ENTER, đợi 2,5 giây, gõ password, đợi 1 giây rồi ENTER cuối. TFT hiển thị SUBMIT / ANY KEY CANCEL. Bấm bất kỳ nút hoặc rút USB trong thời gian chờ để hủy. Chỉ gửi Enter khi password đã gõ thành công, phiên còn hạn và USB còn kết nối.
- Giữ các chế độ cũ USER ENTER PASS, USERNAME ONLY, PASSWORD ONLY, ENTER + OK PASS; không gửi Enter cuối cho các chế độ này. AUTO LOGIN không tự chạy khi cắm USB; cần PIN6, vân tay, chọn tài khoản và xác nhận như trước. Thiết bị không đọc được URL hay tiêu điểm và không xác nhận đăng nhập thành công. Thử trên tài khoản giả trước; chỉ sử dụng khi form đang được chọn đúng.
- Giữ Night UI, GPIO, DMA, các phân vùng và dữ liệu; nâng cấp nhanh từ 3.0.4. Chưa kiểm thử board hoặc build ESP-IDF thực tế.

# PrivateKey S3 3.0.6 — Night UI
- Thiết kế giao diện TFT 128×160 RGB565 mới: menu thẻ, icon pixel riêng, thanh USB, thông báo trạng thái theo màu; nhập PIN với 6 ô, ký tự đang chọn lớn, chỉ hiển thị dấu chấm cho số đã nhập. Hướng dẫn phím chính xác theo luồng hiện tại.
- Màn khởi động 5 giây, giữ tùy chỉnh tên/dòng phụ/màu. Wi-Fi AP hiện URL HTTPS, mật khẩu AP, thao tác khách. Không hiển thị mật khẩu tài khoản hay PIN đã nhập.
- Giữ nguyên GPIO, phân vùng, luồng bảo mật, thuật toán nút và driver SPI DMA theo 3.0.3. Không thêm thư viện, framebuffer vẫn 40960 byte. 30 FPS là mục tiêu, không phải số đo.
- Test host: toàn bộ event UI, bảo vệ biên framebuffer, mock SPI 11 khối; ảnh preview render từ code C với dữ liệu giả. Chưa biên dịch ESP-IDF thực tế/chưa test phần cứng.
- Nâng cấp nhanh từ 3.0.3 bằng Colab và FLASH_WINDOWS.bat (chọn 1 sau kiểm tra layout). Không erase_flash. Giữ backup riêng tư.

# Kế thừa sửa TFT DMA của 3.0.3 (lỗi được xác nhận qua log COM4 bản 3.0.2)
- 3.0.2 đang chạy đúng nhưng khung SPI 40960 byte vượt giới hạn phần cứng, gây ESP_ERR_INVALID_ARG; driver khóa cập nhật màn. Nút OK và ZW111 vẫn hoạt động (log người dùng).
- 3.0.6 gửi 11 giao dịch dữ liệu: 10 x 3840 byte + 2560 byte, giữ CS thấp và DC cao xuyên suốt RAMWR, không gửi lại lệnh giữa các khối. SPI 16 MHz, mục tiêu 30 FPS, không đổi dây hay logic bảo mật.
- UART 115200: phải có RGB test 1/3, 2/3, 3/3; Splash số frame >0; không còn lỗi SPI. Kiểm tra MAIN MENU 3.0.6, cả 3 nút và FIDO/AutoType/Dashboard bằng tài khoản thử. Nếu còn lỗi gửi log SPI, không xóa NVS/flash.
- Chưa biên dịch bằng ESP-IDF trong môi trường tạo nguồn và chưa thử bo thật. Test native truyền SPI là mô phỏng; FPS chưa đo. Chọn chế độ nâng cấp nhanh 1 từ 3.0.2 (giữ dữ liệu; phải có backup riêng tư).

# PrivateKey S3 3.0.6 — Enter AutoType + Fast Flash
- USER ENTER PASS: sau xác thực PIN + ZW111 và xác nhận vật lý, gõ username, Enter (HID 0x28), đợi 2,5 giây, gõ password; không Enter cuối. Nhấn bất kỳ nút hoặc rút USB để hủy giữa chừng. USB HID không đọc được URL, tiêu điểm hay biết trang đã chuyển thành công; nếu trang chậm, chọn ENTER + OK PASS để kiểm tra ô mật khẩu rồi nhấn OK ngắn. Không dùng chế độ tự động nếu không chắc đúng tiêu điểm. Chỉ thử trên tài khoản giả trước.
- USERNAME ONLY/PASSWORD ONLY vẫn gõ riêng, không Enter; BACK quay về danh sách.
- FLASH_WINDOWS.bat: mặc định 921600 baud cho đọc và ghi, nén khi ghi, tự thử lại đọc ở 460800 khi lỗi. Nếu ghi lỗi, chỉ thử lại cùng firmware khi người dùng xác nhận THULAI. Chọn 115200 nếu đường truyền không ổn định.
- Chế độ 1 nhanh: xác minh app descriptor PrivateKey từ 2.9.0, 3.0.0/3.0.1/3.0.2/3.0.3/3.0.4/3.0.5/3.0.6 và bảng phân vùng đang chạy trùng byte với bảng mới. Sao lưu partition-table 4 KiB + NVS/PHY 28 KiB + vault/resident 384 KiB = 416 KiB (đọc thêm 4 KiB header app để kiểm tra). Sau kiểm tra SHA-256 và xác nhận NAP, chỉ ghi app 0x10000. Không ghi bootloader hay bảng phân vùng, không erase flash. Từ firmware khác, mã hóa flash hoặc layout không khớp: dừng, sao lưu FULL trước khi quyết định nâng cấp.
- Chế độ 2 full backup 16 MB rồi ghi 3 file, chế độ 3 chỉ backup full, 4 chỉ backup dữ liệu nhanh. Backup nhanh KHÔNG thay thế ảnh full và không thể khởi động độc lập. Giữ ít nhất một bản full riêng tư trước khi thử nâng cấp; không chia sẻ backup, có thể chứa khóa. Manifest ghi offset, size và SHA-256 từng tệp; không tự khôi phục.
- Dùng chung Python venv trong %LOCALAPPDATA%\PrivateKeyS3\esptool4 cho các bản mới, không tải lại pip mỗi lần giải nén. Thời gian thực tế phụ thuộc cáp, chip UART và USB. Chưa thử bo thật.

# Bản sửa nút 3.0.6
- Nâng cấp giữ nguyên dữ liệu, không erase flash. GPIO4=UP, GPIO5=DOWN, GPIO6=OK; chân còn lại từng nút GND. Idle HIGH; nhấn LOW.
- MAIN MENU có chỉ báo trực tiếp U/D/O: 0=thả, 1=nhấn. UART 115200 ghi mức GPIO chỉ trong main menu, không ghi PIN hoặc thao tác nhập PIN. Giữ 100-200 ms và nhả để thử. Nếu chỉ báo không đổi, đo dây/GND hoặc công tắc; nếu báo 1 mãi, kiểm tra chập GND, tháo nút và thử lại. Nếu chỉ báo đổi nhưng mục không đổi, gửi log pk_keys (không gửi PIN/backup).
- Quét 5ms, lọc dội 20ms, chỉ xử lý khi nhả, không chọn khi giữ sẵn, không nhận tổ hợp. Dashboard không còn ngủ 50-100ms lúc đợi phím. Giữ ngưỡng FIDO/OWNER 1,5 s, Dashboard 0,8 s.
- Chế độ test TFT chủ động: giữ UP+DOWN hoặc cả 3 nút trong 1,5 giây từ lúc cấp nguồn rồi thả trong 2,5 giây; UP+DOWN SPI chậm, cả 3 GPIO SPI. Một nút bị giữ không tự vào test. Nếu cần profile offset, giữ OK 1,5 giây rồi thả. Khôi phục PIN UP+OK giữ nguyên, không dùng để test.
- Chưa nạp thử bo thật. Chỉ báo menu và log giúp xác định nguyên nhân thực tế. TFT DMA 16 MHz giữ nguyên, nếu log thay đổi nhưng màn không đổi kiểm tra SPI.

# PrivateKey S3 3.0.6 — điều hướng và khởi động tùy chỉnh (experimental)
Nâng cấp từ 2.9.0; cấu trúc phân vùng và kho không đổi. Giữ dây và cấu hình phần cứng, PIN/vân tay, thông tin đăng nhập FIDO cũ và kho AutoType theo thiết kế. Không xóa flash. Chưa biên dịch ESP-IDF hoặc kiểm thử trên bo thật. Native tests chỉ kiểm tra logic, không kiểm tra USB/AP thật.

## Thay đổi 3.0.6
- MAIN MENU nhớ mục cuối trong RAM, không tự reset khi Back. Chỉ cứu hộ/diagnostic và lỗi nghiêm trọng khi dừng Wi-Fi/TLS có thể reboot.
- 3 màn đỏ/lục/lam toàn màn hình ~250 ms/màu (ngoài thời gian truyền SPI). Khởi động 5 giây riêng biệt, tiến trình 30 FPS mục tiêu; màn đứng yên chỉ redraw khi thay đổi, không làm nhấp nháy.
- Dashboard > Màn hình khởi động: sửa tên (18), dòng phụ (20), 12 phối màu và tự chọn màu; có bản xem trước, logo, lưu NVS pkstartup, áp dụng lần cấp nguồn sau. Hỗ trợ tiếng Việt có dấu. Không đưa PIN, mật khẩu lên splash.
- TFT DMA SPI 16 MHz (40.960 byte/frame, lý thuyết ~20,5 ms truyền pixel, chưa tính overhead). Tick 1ms, hạn chế redraw 33,334ms. FPS thực tế cần đo trên phần cứng từ log UART dòng Splash frames; dây dài có thể lỗi. UP+DOWN giữ và thả lúc khởi động là diagnostic SPI 2 MHz, cả 3 giữ và thả là GPIO chậm. Nếu màn lỗi ở 16 MHz, giảm TFT_SPI_HZ trong pk_ui.c xuống 10 MHz và build lại; không đổi chân dây.
- Kiểm thử 3 lần liên tục FIDO → menu → AutoType → menu → Dashboard → menu, dashboard AP mở lại với mật khẩu mới; không thấy lại splash, không phát sinh HID khi chưa xác thực. Xác nhận hủy chọn chế độ, quay lại account, account về PIN, PIN thoát; phiên 180 s hết hạn dừng gõ.
- Hạn chế: composite USB mới chưa kiểm tra Windows, SPI/DMA chưa đo bo thật. Dashboard giữ Wi-Fi driver khởi tạo nhưng dừng RF và TLS khi thoát; monitor RAM nếu chạy nhiều vòng.
## Tính năng kế thừa 2.9.0
- AUTO TYPE nhập PIN 6 chữ số trên TFT + xác thực vân tay ZW111, sau đó mới giải mã kho và hiện danh sách tài khoản. Giữ OK và quét vân tay mới lần nữa trước khi gửi HID.
- PIN AutoType khác PIN Security Key/FIDO và mật khẩu AP. Không có PIN mặc định; phải cài qua Dashboard sau khi xác thực vân tay và nhập Master Password. Dashboard yêu cầu nhập lại Master và xác nhận PIN mới 2 lần. Đặt lại/tắt PIN không xóa dữ liệu. Nếu không thiết lập PIN, AutoType không mở được; FIDO vẫn dùng như cũ.
- Lưu riêng bản ghi local_pin trong NVS pkvault: AES-256-GCM bọc khóa kho, PBKDF2-HMAC-SHA256 180.000 vòng, salt & nonce ngẫu nhiên, liên kết salt của kho cũ. Không đổi schema record hoặc phân vùng. Không lưu PIN/master plaintext. Giới hạn 5 lần sai, ghi giảm lượt trước khi thử; đúng PIN đặt lại 5 lượt; hết lượt phải vào Dashboard với Master để đặt PIN mới. Không tự xóa dữ liệu khi khóa.
- **Rủi ro quan trọng:** PIN 6 số chỉ có 1.000.000 giá trị. Bản ghi bọc khóa PIN làm kho yếu hơn so với chỉ dùng Master mạnh nếu kẻ khác lấy bản sao flash. Firmware không có Secure Boot/Flash Encryption hoặc eFuse-backed PIN, không chống đọc flash, rollback, dò PIN offline, firmware bị thay. Vân tay là kiểm tra phần mềm cục bộ; không tham gia dẫn xuất khóa. Bật PIN là chọn chấp nhận đánh đổi; chỉ thử dữ liệu giả, không dùng làm kho duy nhất. Tắt/đổi PIN không bảo đảm xóa các bản ghi PIN cũ đã tồn tại trong sector NVS hoặc backup. Không tự ghi eFuse khi nâng cấp.

## Menu chính 3.0.6
Khi bật nguồn mà không giữ nút, TFT hiển thị MAIN MENU. Cắm USB Native để dùng Security Key và AutoType. Không cần bấm BOOT/RESET hoặc giữ tổ hợp nút để đổi chức năng thông thường.
- UP/DOWN nhấn ngắn đổi mục; OK nhấn ngắn và thả để mở.
- SECURITY KEY: dùng PIN + ZW111 như cũ. Chủ động giữ OK 1,5 giây rồi thả khi không có yêu cầu FIDO đang xử lý để trở về menu. UP/DOWN vẫn xem các trang thông tin/log khi READY. Nếu đang xác thực, chờ yêu cầu kết thúc rồi nhấn lại OK.
- AUTO TYPE: nhập PIN 6 số trên TFT, quét vân tay, chọn tài khoản, giữ OK xác nhận và quét lại vân tay trước khi gõ. Sau TYPE DONE nhấn OK về ACCOUNT; hủy/lỗi gõ nhấn OK về TYPE MODE. Giữ OK ở TYPE MODE về ACCOUNT, ở ACCOUNT khóa kho và về PIN 6, giữ DOWN ở PIN để thoát, sau đó OK về MAIN MENU.
- WIFI DASHBOARD: quét vân tay, kết nối AP tối đa 3 thiết bị. OK ngắn mở CLIENTS, giữ OK tại CLIENTS về màn AP, giữ UP ở WIFI AP để đóng; khi WIFI OFF nhấn OK về menu.
- OWNER SETUP: chỉ khi cần đăng ký vân tay lần đầu, chọn mục bằng OK, giữ riêng OK 1,5 giây rồi thả để xác nhận. Không xóa/thay chủ đã lưu, không tự chọn mẫu bất kỳ. UP/DOWN hủy xác nhận. Kết quả xong nhấn OK về menu.
- Khi về menu, thiết bị khóa bí mật nhưng không reboot. USB composite FIDO HID + keyboard HID tồn tại cùng lúc, chỉ chế độ đã chọn được xử lý. Windows có thể cần nhận diện lại USB lần đầu sau nâng cấp. Các chế độ không xử lý song song. Không có nút BOOT trong quy trình sử dụng bình thường; cứu hộ PIN khẩn cấp và test TFT legacy vẫn dùng thao tác riêng.
- Menu không phải xác thực; PIN, vân tay và xác nhận vật lý vẫn bắt buộc; Master dùng riêng cho Dashboard. Phiên AutoType giữ kho trong RAM tối đa 180 giây từ khi mở; vẫn cần xác thực vân tay mới và xác nhận vật lý trước mỗi lần gõ, thoát về PIN hoặc hết hạn khóa kho. Không giảm độ dài master hoặc lưu master ở dạng rõ.

## Điểm mới
- Discoverable Credentials (Resident Key): 128 vị trí NVS riêng, AES-256-GCM với khóa dẫn xuất từ root FIDO, nonce ngẫu nhiên và AAD theo slot. Cùng RP + user handle thay thế mục cũ. Các credential cũ v1/v2 không thay đổi; resident dùng ID v3. Xóa resident làm ID v3 không còn được chọn kể cả khi website gửi allowList.
- GetAssertion không có allowList, trả user entity; nhiều tài khoản cùng RP trả count và GetNextAssertion trong cùng CID, 30 giây, không cần quét lại cho từng assertion của cùng giao dịch. Giao dịch đăng ký/xác thực mới vẫn bắt buộc PIN hợp lệ và vân tay mới; silent preflight không trả danh sách resident.
- ClientPIN Protocol 2 (HKDF/HMAC-SHA256, AES-CBC IV ngẫu nhiên), Protocol 1 vẫn có. Subcommand 9 thử nghiệm nhận quyền MC/GA và ràng buộc RP. Chưa kiểm thử ClientPIN 2 trên bo/host thật.
- Payload CTAP HID tối đa 4096 byte, xử lý extension tùy chọn chưa biết bằng cách bỏ qua (không báo đã hỗ trợ).
- Dashboard có mục Passkey FIDO. Sau vân tay và mật khẩu chính, xác minh HTTPS, nhập PIN FIDO riêng mới xem tối đa 8 vị trí/trang hoặc xóa (hỏi lại). Không trả private key hoặc user handle. Chỉ thấy resident tạo từ v2.6.0; đăng ký non-resident đời trước không có danh mục. Xóa ở website trước/sau khi xóa tại khóa; giữ đường đăng nhập dự phòng.
- PIN Dashboard trừ retry bền vững trước khi thử, sai tối đa 3 lần/phiên và 8 lần tổng theo trạng thái hiện tại; PIN bị block phải phục hồi vật lý (mất FIDO). Không nhập PIN nếu không xác minh được chứng chỉ.

## Giới hạn quan trọng
Chỉ khai báo FIDO_2_0, không quảng cáo FIDO_2_1 đầy đủ. Bổ sung một phần CTAP2.1; chưa có credential management qua CTAP, authenticatorConfig, largeBlob, bio enrollment CTAP, hoặc chứng nhận. Không hỗ trợ U2F/CTAP1: giao thức này không có clientPIN và sẽ xung đột yêu cầu bắt buộc PIN + vân tay. Không bổ sung AAGUID khóa thương mại. Không bảo đảm website nhận được. Kiểm thử native mock chỉ xác nhận logic & AES-GCM trên OpenSSL, chưa xác nhận ClientPIN 2 end-to-end/hardware. Không dùng làm khóa duy nhất của tài khoản quan trọng. NVS không có bảo vệ chống rollback; cả kho và root vẫn có thể bị dò offline nếu PIN yếu. Không Secure Boot / Flash Encryption.

## Thử tương thích
1. Sao lưu đủ 16 MB rồi nạp, chọn SECURITY KEY trong MAIN MENU. Kiểm tra trước Google/WebAuthn.io đã dùng được. Không xóa PIN hoặc đăng ký cũ.
2. Trên WebAuthn.io tạo tên thử mới, User Verification Required, Attachment Cross-Platform, Discoverable Credential **Required**, Attestation None, ES256. Chọn USB Security Key, nhập PIN và quét vân tay. Authentication Required; thử cả username có sẵn và luồng discoverable nếu trang hỗ trợ.
3. Tạo hai tài khoản giả khác nhau trên cùng RP, kiểm tra danh sách chọn tài khoản; thử sai PIN/vân tay. RESET rồi kiểm tra lại.
4. Thử Microsoft/GitHub/ChatGPT bằng tài khoản phụ; chưa xóa các phương thức khôi phục cũ. Nếu lỗi, khi READY nhấn UP để xem FIDO LOG (PIN, REG, PROBE, AUTH) hoặc MONITOR.bat UART 115200. Gửi ảnh lỗi, không gửi PIN/backup.
5. Mở Dashboard theo hướng dẫn bên dưới; kiểm tra Passkey mới hiện đúng RP, xóa chỉ tài khoản thử, kiểm tra đăng nhập lại thất bại với khóa đã xóa. PIN FIDO khác master password.
6. Quay lại MAIN MENU, chọn SECURITY KEY, thử AutoType bằng dữ liệu giả riêng.

## Cài đặt nhẹ trên Windows
Mở notebook Colab 3.0.6, chạy ô đầu trên CPU (ESP-IDF 5.5 tự cài trên Colab). Tải ZIP về máy, mở FLASH_WINDOWS.bat, chọn COM được nhận, chọn 1 backup nhanh + ghi app nếu đúng bố cục, hoặc 2 backup full rồi NAP. Không erase_flash. Bảng phân vùng mới giữ nguyên vị trí NVS cũ 0x9000 24KB, app 0x10000 mở rộng 3MiB, pkvault 0x310000 128KiB (giữ nguyên v2.5.0), pkresident 0x330000 256KiB. Chỉ hỗ trợ flash 16MiB. Không bảo đảm nâng cấp giữ được dữ liệu trên mọi cấu hình; giữ bản sao lưu riêng.

## Mở Dashboard trên điện thoại
1. Cắm nguồn USB (cổng hoạt động). Trong MAIN MENU chọn WIFI DASHBOARD bằng UP/DOWN và OK.
2. Khi TFT báo LIFT/SCAN, nhấc tay, quét đúng vân tay đã đăng ký. Nếu chưa có chủ sở hữu, thiết lập ở chế độ FIDO như bản cũ trước.
3. TFT WIFI AP hiện mật khẩu Wi-Fi ngẫu nhiên 12 ký tự; điện thoại chọn PrivateKey-S3, nhập mật khẩu trên TFT. Chọn giữ kết nối dù không có Internet.
4. Truy cập https://192.168.4.1 bằng trình duyệt. Chứng chỉ tự ký riêng cho bản build; so sánh SHA-256 với dashboard_fingerprint.txt trong ZIP, hoặc xác minh qua dashboard_cert.pem. Không bỏ qua cảnh báo nếu không xác minh được chứng chỉ. Nếu điện thoại không hỗ trợ xác minh chứng chỉ này, chưa dùng dữ liệu thật.
5. Lần đầu tạo master password độc lập với PIN FIDO (14–96 byte). Dùng Master mạnh và giữ bí mật. Không cần nhập Master trên TFT. Không có chức năng khôi phục master.
6. Thêm/sửa/xóa/tìm tối đa 16 tài khoản; tên 32 byte, website, username, password 96 byte mỗi trường. Mật khẩu không trả về trình duyệt. Để trống khi sửa sẽ giữ mật khẩu cũ. Có nút Làm mới và Đăng xuất. Không còn API tự nhập từ xa.
7. AP tối đa 3 thiết bị; mỗi trình duyệt cần master để mở phiên riêng (tối đa 3 phiên). Hết hạn 5 phút tính từ lúc AP khởi động. Thao tác thay đổi dùng revision để tránh ghi đè danh sách cũ. Nếu bị báo list changed, làm mới danh sách, đóng rồi mở lại hộp sửa.
8. TFT WIFI AP: bấm OK ngắn để xem CLIENTS, UP/DOWN đổi thiết bị. Địa chỉ hiển thị là MAC của thiết bị đang kết nối, so sánh với MAC riêng tư của Wi-Fi trên điện thoại. Bấm OK ngắn để mở REMOVE, giữ OK khoảng 1 giây rồi thả để ngắt và chặn MAC trong phiên AP hiện tại (tối đa 12 MAC). UP ngắn trên REMOVE để hủy. Giữ OK ở CLIENTS để quay về WIFI AP; giữ UP tại WIFI AP để tắt Wi-Fi.
9. Khi xóa client, TLS server khởi động lại và khóa tất cả phiên Dashboard. Thiết bị còn lại cần tải lại trang và nhập master. MAC bị chặn trong RAM, RESET xóa danh sách. Đây không phải xác thực danh tính: đổi MAC có thể kết nối lại nếu biết mật khẩu AP. Chặn bằng sự kiện Wi-Fi và quét danh sách; không bảo đảm chống giả mạo MAC. Nếu cần loại hẳn thiết bị không tin cậy, tắt AP rồi mở phiên mới với mật khẩu ngẫu nhiên khác.
10. Khi WIFI OFF, nhấn OK về MAIN MENU rồi chọn SECURITY KEY. Dashboard không bật USB keyboard.

## Cài PIN lần đầu / đặt lại PIN bị khóa
1. Chọn WIFI DASHBOARD trên TFT, quét vân tay, dùng HTTPS đã xác minh chứng chỉ.
2. Mở kho bằng Master Password đang có. Nếu chưa có kho, tạo Master mới tối thiểu 14 ký tự như trước.
3. Mục PIN AutoType 6 số: nhập lại Master, PIN mới và xác nhận, chọn ô chấp nhận rủi ro và bấm Đặt / đổi PIN. Chọn 6 số ngẫu nhiên, không dùng lại PIN FIDO.
4. Xem trạng thái PIN đã thiết lập, 5 lượt thử. Để tắt PIN, nhập lại Master và dùng Tắt PIN. Không xóa tài khoản. Không dùng PIN Reset trong firmware FIDO để đặt lại PIN AutoType.
5. Đăng xuất và giữ UP trên màn WIFI AP; khi WIFI OFF nhấn OK để về MAIN MENU.

## AutoType độc lập, điều khiển bằng phím
1. Cắm cổng USB Native (không phải UART). MAIN MENU chọn AUTO TYPE. Wi-Fi không bật.
2. TFT PIN 6: hiện DIGIT 1 / 6 và SELECT 0. UP ngắn tăng số, DOWN ngắn giảm số (vòng 0–9). OK ngắn thêm số hiện tại, số chọn trở lại 0. Giữ UP 1 giây xóa số cuối; giữ DOWN 1 giây hủy. Các số đã chọn không hiện lại. PIN có thể bắt đầu bằng 0.
3. Khi hiện 6 OF 6 - HOLD OK, giữ OK khoảng 1 giây rồi thả. Nhấc tay rồi quét đúng vân tay chủ. PIN chỉ được kiểm tra sau vân tay đúng. Nếu sai PIN, thấy WRONG PIN và số lượt còn lại; nhấn OK về menu. Sau 5 lần sai phải dùng Master trong Wi-Fi Dashboard để đặt PIN mới. Nếu chưa đặt PIN, TFT SET PIN IN WIFI. Không dùng BOOT.
4. Chỉ sau PIN + vân tay đúng, TFT ACCOUNT mới hiện. UP/DOWN chọn tài khoản; OK chọn. TYPE MODE: USER ENTER PASS (username, Enter, 2,5s, password), USERNAME ONLY, PASSWORD ONLY, ENTER + OK PASS, BACK. Hủy bằng giữ OK ở ACCOUNT, giữ OK ở TYPE MODE để quay về ACCOUNT.
5. Khi TYPE READY, USB chuyển thành USB HID keyboard. Xác minh URL đúng, chọn ô nhập, bố cục English US, Caps Lock tắt. Giữ OK 1 giây rồi thả và quét lại vân tay. Chờ 3 giây; bất kỳ nút khi đang đếm hoặc nhập giúp hủy. Phần đã nhập không thu hồi được. Không tự Enter sau password.
6. TYPE DONE: nhấn OK về MAIN MENU. Kho khóa sau một lượt nhập. Không hỗ trợ Unicode trong username/password khi gõ. Thử bằng Notepad và dữ liệu giả trước. 

## Bảo mật và giới hạn
Kho mã hóa AES-256-GCM, PBKDF2-HMAC-SHA256 180.000 vòng, salt 16 byte và nonce 12 byte ngẫu nhiên. Không bật Secure Boot/Flash Encryption, không chống được firmware bị thay thế, tấn công vật lý hoặc dò mật khẩu offline. Dùng mật khẩu chính dài ngẫu nhiên; không dùng lại PIN. Wi-Fi WPA2, PMF, tối đa 3 client, HTTPS, không Internet, không cloud. Mỗi lần build mới có thể sinh chứng chỉ riêng; gói firmware mang private key TLS, chỉ giữ cá nhân. Không có đồng bộ Studio, xuất/import kho qua điện thoại hay chức năng phục hồi mật khẩu. Không có chức năng xem mật khẩu đã lưu. Chưa kiểm tra hardware, browser mobile hoặc build ESP-IDF tại thời điểm giao source. Kiểm thử native chỉ kiểm tra logic.

## Checklist thử sau nạp
- MAIN MENU chọn SECURITY KEY: READY, đăng nhập WebAuthn thử nghiệm với PIN + vân tay đúng, thử vân tay sai.
- MAIN MENU chọn WIFI DASHBOARD: đúng/sai vân tay, AP chỉ có sau xác thực; thử hết hạn 5 phút và giữ UP.
- Tạo kho bằng mật khẩu thử, thêm/sửa/xóa, RESET và mở lại; thử mật khẩu sai.
- Kết nối AP bằng 3 thiết bị, thử thiết bị thứ tư, đăng nhập độc lập, quản lý trên TFT, ngắt một MAC, kiểm tra đăng nhập lại phiên còn lại.
- Cài PIN thử 6 số (có số 0 đầu), thử 4 lần sai rồi đúng, sai đủ 5 lần qua các lần khởi động, đúng vẫn bị khóa; dùng Master đặt lại và kiểm tra tài khoản không mất.
- MAIN MENU chọn AUTO TYPE với username/pass giả: khi chưa OK/quét vân tay không được nhập; đúng mới nhập. Thử UP hủy, rút USB, RESET sau đó thử FIDO lại.

# PIN Recovery 2.9.0
Đọc PIN_RESET_README.txt trước khi sử dụng. Giữ nguyên vân tay và chân kết nối. Reset vật lý xóa trạng thái FIDO và kho pkresident, làm mất đăng ký FIDO cũ, không xóa kho pkvault.

# PrivateKey S3 2.9.0 • TFT và Colab
ESP32-S3 16 MB DIO 40 MHz. Giữ dây BioKey Mini 1.2.0. Bản thử nghiệm chưa kiểm tra trên thiết bị.

## Trình tự kiểm tra
1. Colab chạy ô đầu. Ô thứ hai tải lại gói nếu trình duyệt chặn. Tải ZIP về máy trước khi đóng phiên. Giải nén, cắm cổng UART, chạy FLASH_WINDOWS.bat, chọn COM (ví dụ COM6), chọn 1 để sao lưu và nhập NAP khi chắc chắn. Không chia sẻ tệp backup vì có thể chứa khóa.
2. Để trống các nút rồi RESET. Kiểm tra ba màn toàn đỏ, xanh lá, xanh dương trước màn hình trạng thái. Khi chỉ cắm UART, USB WAITING là bình thường.
3. Nếu còn nhiễu, giữ UP+DOWN, nhấn nhả RESET, giữ thêm 1,5 giây rồi thả. Quan sát dải màu và ô caro luân phiên. Lặp lại với cả ba nút. Chỉ hai chế độ này tạm dừng FIDO và ZW111, không ghi mẫu. Nhấn OK để về menu.
4. UP+DOWN không cần dùng để chọn AutoType nữa; không có fallback GPIO SPI cùng FIDO. Cả ba nút giữ và thả lúc cấp nguồn chạy GPIO SPI. Nếu màu đảo hoặc hình lệch, thử giữ riêng OK khi RESET để chọn BGR và dịch cửa sổ 2/1 pixel. Các lựa chọn không lưu sau reset.
5. Nếu cả hai chế độ test đều nhiễu, ngắt nguồn, kiểm tra dây, mối hàn, chân CS/DC/RST, SCK/MOSI và GND. Chụp rõ hai đầu dây. Chạy MONITOR.bat sau khi nạp, chọn cổng UART, bấm RESET, gửi dòng pk_tft và lỗi nếu có. Log chỉ xác nhận lệnh đã gửi vì TFT không có đường dữ liệu trở về.
6. Thử FIDO qua USB Native với tài khoản thử nghiệm. Dùng đúng PIN và vân tay. Khóa chưa được chứng nhận. Không dùng làm phương thức đăng nhập duy nhất.

## Kiểm thử trên máy Linux
Trong firmware_source chạy bash tests/run_private_native.sh. Từ tests/mock chạy cc -std=c11 -Wall -Wextra -Werror -I. test.c -o /tmp/pk_tft_test && /tmp/pk_tft_test. Mô phỏng không thay cho thử phần cứng.

## Kết nối
ZW111 pin 1 V_SENSOR → 3V3; 2 TOUCH_OUT → GPIO40 (không dùng để quyết định xác thực); 3 VCC → 3V3; 4 TX → GPIO42; 5 RX → GPIO41; 6 GND → GND. UP/DOWN/OK → GPIO4/5/6, chân còn lại GND. TFT ST7735 128x160 INITR_BLACKTAB: SCK GPIO12, MOSI GPIO11, CS GPIO10, DC GPIO9, RST GPIO8, VCC 3V3, GND GND, BL 3V3 nếu module hỗ trợ. Giữ nguyên dây 1.2.0. USB Native GPIO19/20; UART dùng nạp/log. Không dùng BOOT để xác thực. Giữ PIN CTAP2 để mở khóa mật mã, vân tay là điều kiện vật lý bổ sung bắt buộc.

## Build/nạp
1. Khuyến nghị dùng notebook Colab Lite 2.9.0: Run all, tải ZIP rồi chạy FLASH_WINDOWS.bat trên Windows. Không cần ESP-IDF trên Windows. Nếu có ESP-IDF 5.5 cục bộ, có thể chạy BUILD_AND_FLASH.bat. Cấu hình mặc định 16 MB DIO 40 MHz; sửa sdkconfig.defaults nếu bo khác. Cần mạng để tải esp_tinyusb lần đầu. Không có toolchain ESP-IDF trong môi trường tạo gói, chưa build thử.
2. Sao lưu toàn bộ flash qua UART trước khi nạp (ví dụ với esptool 4.x: `python -m esptool --chip esp32s3 --port COM5 read_flash 0 0x1000000 backup.bin` cho bo 16 MB). Bảo vệ file sao lưu vì có thể chứa bí mật. Kiểm tra phân vùng trước khi chuyển từ Arduino sang ESP-IDF. Không dùng erase_flash; flash vẫn có thể thay đổi bảng phân vùng, không đảm bảo giữ NVS cũ. Không xóa mẫu trong ZW111.
3. Nạp qua UART; mở monitor 115200. Nếu muốn xem log và thử FIDO đồng thời, có thể dùng hai cổng theo hướng dẫn của bo; khi dùng thường ngày chỉ cần Native USB.

## Màn hình và phím
- Màn hình khởi động, dò ZW111, yêu cầu thiết lập, hướng dẫn lấy mẫu/nhấc tay, READY, yêu cầu quét, MATCH, DENIED, LOCKED đếm ngược, OFFLINE và BLOCKED.
- MATCH chỉ xác nhận cảm biến khớp chủ sở hữu; chờ kết quả FIDO từ trình duyệt. USB CONNECTED nghĩa là native USB đã được host mount, không phải đăng nhập thành công.
- Khi READY, UP/DOWN đổi giữa trạng thái chính, trạng thái thiết bị, sơ đồ chân và FIDO LOG; OK về màn hình chính. Các phím chỉ điều khiển thông tin; không cấp quyền, không thay thế vân tay. Không có menu xóa/thêm chủ sở hữu tùy ý.
- Hiển thị tiếng Việt bằng font tích hợp, không cần thư viện Arduino. SPI 16 MHz DMA mặc định; task riêng, cập nhật theo trạng thái.
- Nếu TFT vẫn trắng, xem UART log 115200 (pk_tft) và kiểm tra đúng ST7735 Black Tab. Nếu bị lệch/màu sai cần xác nhận biến thể panel. Không tự thay dây.
- Khóa 60 giây giữ nguyên giới hạn RAM của 2.1.0; khởi động lại xóa bộ đếm. 
- Nút BOOT chỉ phục vụ vào chế độ nạp nếu cần.

## Thiết lập chủ sở hữu
- Nếu NVS `pkbio/owner` đã tồn tại, chỉ ID đó được dùng. Nếu có `biokey/admin` từ BioKey Mini, bản mới yêu cầu quét đúng ID cũ trước khi lưu liên kết. Không tự chọn mẫu khác.
- Nếu không có bản ghi chủ sở hữu, chọn OWNER SETUP trong MAIN MENU rồi giữ OK 1,5 giây để xác nhận. Nếu bộ nhớ ZW111 trống, đăng ký ID0 bằng lệnh AutoEnroll; đặt/nhấc ngón tay theo log (step 1 lấy ảnh, 2 tạo đặc trưng, 3 nhấc tay). Sau đó nhấc tay và quét lại để xác nhận. Nếu chỉ có một mẫu ID0, có thể xác minh mẫu đó để nhận làm chủ. Nếu có nhiều mẫu mà mất bản ghi admin, firmware từ chối tự gán; khôi phục bản ghi từ sao lưu hoặc dùng BioKey quản lý mẫu trước. Không tự xóa mẫu.
- Thiết lập lần đầu là quy trình tin cậy tại chỗ: thực hiện khi chỉ bạn kiểm soát thiết bị. Không có chức năng thêm/xóa mẫu từ USB host.

## Xác thực
Dùng trình duyệt hỗ trợ FIDO2, thử trên webauthn.io với credential không discoverable và PIN. Firmware giữ chính sách PIN hợp lệ theo từng yêu cầu và yêu cầu vân tay đúng ID cho MakeCredential/GetAssertion UP=1. Khi log báo Lift finger, then place owner finger, nhấc rồi đặt ngón tay. Không xác thực trước yêu cầu. Gói tin phải đúng địa chỉ, độ dài, checksum, mã thành công và ID; các bước 0,1,5 phải theo thứ tự. CTAPHID tiếp tục keepalive; hủy/timeout/disconnect không cấp quyền. 5 lỗi liên tiếp khóa 60 giây (RAM, reset mất bộ đếm). Nếu cảm biến mất phản hồi hoặc hủy lỗi, khởi động lại để thử kết nối. Không có fallback BOOT.

## Giới hạn
- Chưa kiểm thử UART thật, build ESP-IDF, USB/browser hoặc TFT. Không có BIN mới. Chưa triển khai UV sinh trắc độc lập theo CTAP; UV hiện do PIN, vân tay thay UP. Resident passkey và vault được triển khai từ các bản trước; chưa có BLE, U2F, tích hợp Studio mới hay chứng nhận FIDO. Studio 2.0.0 cũ chỉ dùng kho PC độc lập, không dùng trình nạp cũ cho bản này.
- UART ZW111 không xác thực mật mã; người có quyền tiếp cận dây có thể giả mạo ACK. Chưa bật Secure Boot/Flash Encryption, chưa chống trích xuất khóa, không dùng cho tài khoản quan trọng. Không tuyên bố chỉ chủ sở hữu có thể dùng trong mọi mô hình tấn công.
- Native tests kiểm tra logic CTAP/PIN, token, kênh USB giả lập, định dạng packet ZW111; không mô phỏng toàn bộ driver UART hoặc phần cứng.
