# PrivateKey S3 · Hướng dẫn sử dụng

**Firmware 3.7.0 LAB · Studio Desktop 4.1.0 · Windows 11 x64**  
PHANTOM ORIGIN · Phần tích hợp và tùy biến © 2026 Nguyễn Duy Khánh

PrivateKey S3 có hai cách đăng nhập. Với **Khóa bảo mật**, website gửi yêu cầu WebAuthn và bạn xác nhận trên thiết bị. Với **Nhập USB** hoặc **Nhập BLE**, thiết bị gõ thông tin vào cửa sổ đang có con trỏ. Studio dùng để quản lý thiết bị. Bạn có thể đóng Studio khi đăng nhập.

## Bắt đầu trong vài phút

| Bạn đang có gì? | Làm gì tiếp theo? |
|---|---|
| Bo đang chạy 3.7.0 và muốn đổi ứng dụng | Bỏ qua bước nạp. Mở [hướng dẫn Studio Desktop](#quantri) và dùng lại tệp chứng chỉ của lần nạp hiện tại. |
| Bo tương thích đang chạy phiên bản cũ | [Sao lưu và nâng cấp](#nap), rồi kiểm tra phiên bản trên UART. |
| Bo trắng hoặc không rõ bảng phân vùng | Dừng trước bước ghi. Bộ nạp nâng cấp chỉ ghi ứng dụng, cần bootloader và bảng phân vùng tương thích có sẵn. |
| Muốn thử ngay khóa bảo mật | Cắm USB native, chọn **Khóa bảo mật** rồi [đăng ký và xác thực](#fido). |
| Muốn tự gõ qua Bluetooth | Thử chuỗi giả [demo123](#ble) trước khi dùng tài khoản thật. |

> **Chọn đúng bộ cài.** Notebook `PrivateKey_S3_3.7.0_Colab.ipynb` xuất bộ nạp kèm **Studio 3.3.0**. Để dùng giao diện mới, chạy `BUILD_AND_OPEN.bat` trong thư mục giải nén từ **PrivateKey_Studio_4.1.0_Desktop_Windows_x64(1).zip**. Hậu tố (1) chỉ là tên bản tải xuống. Giữ hai thư mục riêng.

> **Phạm vi bản LAB**  
> Dùng trên bo thử có sơ đồ phân vùng tương thích. Bản này chưa được chứng nhận FIDO, chưa qua kiểm toán bảo mật độc lập và không bật Secure Boot hay Flash Encryption. Hãy giữ phương thức đăng nhập dự phòng. Không dùng làm khóa duy nhất cho tài khoản quan trọng.

## Bắt đầu từ việc bạn muốn làm

| Mục tiêu | Thao tác đầu tiên |
|---|---|
| Nâng cấp bo đang dùng | [Biên dịch, sao lưu và nạp](#nap) |
| Kiểm tra chân nối hoặc cổng USB | [Phần cứng](#mach) |
| Cài vân tay chủ, mở kho, đặt PIN | [Thiết lập ban đầu](#setup) |
| Chỉnh thiết bị bằng máy tính hoặc điện thoại | [Studio và Dashboard](#quantri) |
| Đăng nhập bằng passkey | [Khóa bảo mật USB](#fido) |
| Gõ tên và mật khẩu | [Nhập USB](#go) hoặc [Bluetooth](#ble) |
| Đổi màu khi quét đúng hoặc sai | [Đèn ZW111](#den) |
| Đặt tài khoản yêu thích, phím tắt, logo | [Cá nhân hóa](#custom) |
| Kiểm tra sau nâng cấp hoặc khắc phục lỗi | [Kiểm thử](#test) và [Xử lý sự cố](#loi) |

<a id="mach"></a>

## 1. Phần cứng và hai cổng USB-C

| Thành phần | Kết nối theo mã nguồn 3.7.0 |
|---|---|
| Vi điều khiển | ESP32-S3, flash 16 MB, bo có USB native và cầu USB–UART CH343 |
| TFT ST7735 | 1,8 inch, 128 × 160, chiều dọc, RGB565 |
| TFT SCL / SCK | GPIO12 |
| TFT SDA / MOSI | GPIO11 |
| TFT CS, DC, RST | GPIO10, GPIO9, GPIO8 theo thứ tự |
| ZW111 TX → ESP32-S3 RX | GPIO42 |
| ZW111 RX ← ESP32-S3 TX | GPIO41 |
| UP, DOWN, OK | GPIO4, GPIO5, GPIO6 theo thứ tự. Mỗi nút nối chân tín hiệu xuống GND khi nhấn |
| GND | Nối chung mass giữa bo, TFT và cảm biến |

Ngắt nguồn trước khi đấu nối. Kiểm tra điện áp cấp nguồn, mức logic và thứ tự chân theo đúng phiên bản module. Không xác định chân ZW111 chỉ bằng màu dây. Driver TFT của bản này không khai báo GPIO điều khiển đèn nền BL. Kiểm tra mạch đèn nền của màn trước khi đấu.

### Chọn cổng theo chức năng

| Đường kết nối | Dùng để làm gì | Cách nhận biết |
|---|---|---|
| COM / UART | Nạp firmware, xem log, quản lý bằng Studio | Windows hiện CH343, ví dụ COM4. Số cổng có thể thay đổi |
| USB native | Khóa bảo mật WebAuthn và bàn phím Nhập USB | Dùng cáp dữ liệu. Khi chạy HID, cổng có thể không hiện trong danh sách COM |
| Bluetooth LE | Bàn phím không dây | Vào **Bluetooth** trên TFT, tìm tên BLE đã đặt (mặc định `PrivateKey-S`) trên máy nhận |
| Wi-Fi | Mở Dashboard hoặc kết nối Studio qua mạng riêng | Vào **Quản lý Wi-Fi**, tìm `PrivateKey-S3` |

Nếu chỉ cần nạp hoặc quản trị qua CH343, dùng một cáp COM. Nếu cần đăng nhập WebAuthn, chuyển sang USB native. BLE và Wi-Fi cần thiết bị được cấp nguồn. Không mặc định hai cổng có thể cấp nguồn đồng thời trên mọi bo.

<a id="nap"></a>

## 2. Biên dịch, sao lưu và nâng cấp

### Hai tệp đầu vào

| Tệp | Công dụng |
|---|---|
| `PrivateKey_S3_3.7.0_Colab.ipynb` | Nhúng mã nguồn ESP-IDF v5.5, tạo BIN, bộ nạp Windows, công cụ xem log và dấu chứng chỉ. |
| `PrivateKey_Studio_4.1.0_Desktop_Windows_x64(1).zip` | Mã nguồn ứng dụng WinForms và giao diện WebView2. Cần tạo EXE lần đầu trên Windows. |

### Bước 1 — Tạo gói nạp bằng Colab

1. Mở Google Colab, tải notebook lên rồi chọn **Runtime → Run all**. Không cần tải thêm ZIP nguồn.
2. Chờ cài ESP-IDF, biên dịch cấu hình `legacy-lab` và kiểm tra tệp đầu ra. Chỉ coi là hoàn tất khi Colab xuất `PrivateKey_S3_3.7.0_LAB_BIN_PRIVATE.zip`.
3. Giải nén toàn bộ ZIP vào một thư mục mới trên Windows. Giữ nguyên thư mục `Studio` và các tệp đi kèm.
4. Giữ kín ZIP, BIN và bản sao lưu. Firmware có chứa khóa riêng TLS. Tệp `dashboard_fingerprint.txt` chứa dấu SHA-256 của chứng chỉ để Studio kiểm tra thiết bị.

### Bước 2 — Sao lưu trước khi ghi

> **Dừng nếu dùng bo mới, bo đã bật bảo mật phần cứng hoặc bảng phân vùng khác.** Bộ nạp này dành cho nâng cấp ứng dụng trên bo legacy tương thích. Không dùng nó để cài lần đầu lên flash trống. Không bỏ qua lỗi kiểm tra để ép nạp.

1. Đóng Studio, Serial Monitor và mọi ứng dụng đang giữ COM. Cắm cổng CH343. Windows cần Python 3.9 trở lên và kết nối Internet trong lần cài công cụ đầu tiên.
2. Chạy `FLASH_WINDOWS.bat`. Chọn số thứ tự hoặc nhập đúng tên cổng, ví dụ `COM4`.
3. Chọn phương án phù hợp.

| Lựa chọn | Sao lưu | Ghi ứng dụng |
|---|---|---|
| 1 | Nhanh, 416 KiB | Có, sau khi xác nhận |
| 2 | Toàn bộ flash, 16 MB | Có, sau khi xác nhận |
| 3 | Toàn bộ flash | Không |
| 4 | Nhanh | Không |

Lần nâng cấp đầu tiên nên chọn **2**. Bản sao nhanh không chứa ứng dụng cũ. Cả hai dạng sao lưu flash đều không chứa mẫu vân tay nằm trong ZW111. Lưu bản sao ở nơi riêng và giữ lại bộ nạp của phiên bản trước.

### Bước 3 — Nạp và xác minh

1. Kiểm tra tên bo, dung lượng, phiên bản và kết quả sao lưu. Khi mọi kiểm tra đạt, nhập `NAP`.
2. Bộ nạp chỉ ghi ứng dụng tại `0x10000`. Chờ xác minh hoàn tất rồi mới rút cáp. Nếu đường truyền kém, thử 460800 hoặc 115200 baud.
3. Chạy `MONITOR.bat`, chọn CH343, nhấn RESET một lần. Tìm hai dòng sau trong log 115200 baud.

```text
Project name:     privatekey_s3
App version:      3.7.0
```

4. Nhấn `Ctrl+]` để thoát monitor. Mở Studio và chọn lại `dashboard_fingerprint.txt` từ chính gói vừa nạp.
5. Mở kho bằng Master cũ. Kiểm tra danh sách tài khoản, vân tay và một lần đăng nhập thử trước khi thay đổi cấu hình.

**Nếu đã có dữ liệu**, không chọn **Khởi tạo kho**, không chạy `erase_flash` và không reset Security Key để xử lý lỗi kết nối. Ghi riêng ứng dụng giúp giữ các phân vùng dữ liệu, nhưng vẫn cần bản sao lưu.

<a id="setup"></a>

## 3. Menu TFT và thiết lập ban đầu

Sau màn hình khởi động (mặc định 5 giây), dùng **UP/DOWN** để di chuyển và **OK** để chọn. Nhả nút sau mỗi thao tác. Không cần bấm BOOT để mở menu. Khi ứng dụng yêu cầu xác nhận, làm theo dòng hướng dẫn ở cuối TFT.

| Mục trên TFT | Chức năng |
|---|---|
| Khóa bảo mật | Chờ yêu cầu đăng ký hoặc xác thực WebAuthn qua USB |
| Nhập USB | Chọn tài khoản để gõ qua bàn phím USB |
| Quản lý Wi-Fi | Mở mạng riêng và trang quản trị |
| Quản lý USB | Mở phiên quản trị Studio qua COM |
| Chủ sở hữu | Thiết lập chủ lần đầu hoặc kiểm tra trạng thái chủ đã có |
| Bluetooth | Ghép nối, thử bàn phím, nhập BLE và quản lý máy đã lưu |

### Ba thông tin xác thực cần phân biệt

| Thông tin | Dùng ở đâu | Quy tắc của bản này |
|---|---|---|
| Master | Mở kho trên Studio hoặc Dashboard, quản lý PIN AutoType | 14–96 byte UTF-8. Chữ có dấu có thể chiếm nhiều byte |
| PIN AutoType | Nhập trên TFT, xác nhận quản lý vân tay và đèn | Đúng 6 chữ số. Có giới hạn 5 lượt thử |
| PIN FIDO | Hộp thoại Security Key của máy nhận và quản lý Passkey | Khi đặt mới cần ít nhất 12 ký tự Unicode, tối đa 63 byte UTF-8 |

PIN FIDO khác PIN đăng nhập Windows Hello. Mật khẩu Wi-Fi 8 chữ số hiện trên TFT chỉ dùng để kết nối mạng quản trị trong phiên đó.

### Khi thiết bị chưa có chủ

1. Chọn **Chủ sở hữu**, giữ OK khoảng 1,5 giây rồi nhả. UP hoặc DOWN hủy xác nhận.
2. Nếu cảm biến trống, đặt và nhấc cùng một ngón theo TFT. Quét lại để xác minh. Nếu đã có nhiều mẫu nhưng firmware không xác định được chủ, dừng và kiểm tra lịch sử thiết bị trước khi thao tác tiếp.
3. Vào **Quản lý USB** hoặc **Quản lý Wi-Fi** và quét ngón chính. Kết nối theo mục 4.
4. Chỉ khi đã xác nhận thiết bị chưa có kho, chọn **Khởi tạo kho** và đặt Master. Cất Master ở nơi an toàn.
5. Trong **Vân tay & PIN → Đặt PIN mới**, nhập Master và nhập lại PIN AutoType 6 số. Nếu đã có PIN dùng được, giữ nguyên.
6. Tạo tài khoản thử với tên đăng nhập `demo123` và mật khẩu giả. Chọn **Chỉ username** để thử lần đầu.

### Nhập PIN trên TFT

UP tăng số, DOWN giảm số, OK ghi nhận một chữ số. Giữ UP để xóa chữ số vừa nhập. Khi đủ 6 số, giữ OK rồi nhả để gửi. Giữ DOWN để hủy. Mỗi chữ số mới bắt đầu từ 0.

<a id="quantri"></a>

## 4. Studio Desktop 4.1.0 và Dashboard Wi-Fi

### Tạo ứng dụng trên Windows 11 x64

1. Giải nén ZIP Studio Desktop 4.1.0 vào thư mục có quyền ghi. Đóng Studio cũ. Kết nối Internet bình thường trước khi chuyển sang Wi-Fi của thiết bị.
2. Chạy BUILD_AND_OPEN.bat bằng tài khoản thông thường. Tệp này dùng curl và tar của Windows để tải và giải nén Microsoft.Web.WebView2 1.0.2903.40 từ NuGet. Trình biên dịch csc.exe của .NET Framework 4.8 tạo Desktop\PrivateKeyStudio.exe và mở ứng dụng. Không dùng PowerShell. Nếu không tải được, tải thủ công gói từ https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.2903.40 và đặt đúng tên Microsoft.Web.WebView2.1.0.2903.40.nupkg cạnh BAT. Chỉ dùng gói chính thức.
3. Nếu thiếu Microsoft Edge WebView2 Evergreen Runtime, tải bản x64 từ https://developer.microsoft.com/microsoft-edge/webview2/ rồi chạy lại EXE. SDK dùng để biên dịch và Runtime dùng để chạy là hai thành phần riêng.
4. Lần sau chạy Desktop\PrivateKeyStudio.exe. Có thể sao chép nguyên thư mục Desktop sang ổ di động. Giữ cả WebView2Loader.dll, Microsoft.Web.WebView2.Core.dll và Microsoft.Web.WebView2.WinForms.dll bên cạnh EXE. Máy đích cần có Runtime và .NET Framework. WebView2 có thể lưu dữ liệu cục bộ trong %LOCALAPPDATA%\PrivateKeyStudio\WebView41. Ứng dụng tắt tự lưu mật khẩu và tự điền của WebView2.
5. Đây là gói mã nguồn, chưa có EXE biên dịch sẵn hoặc chữ ký số. Khi bị chính sách hệ thống chặn, không tắt bảo vệ. Nếu biên dịch lỗi, giữ lại thông báo đầu tiên kèm mã CS để chẩn đoán.

### Kết nối qua COM

1. Đóng monitor và ứng dụng khác đang dùng COM. Cắm cáp dữ liệu vào CH343. Trên TFT chọn **Quản lý USB**, quét ngón chính.
2. Mở Studio, vào **Kết nối thiết bị → USB / COM**. Quét lại danh sách và chọn đúng cổng. COM4 là ví dụ.
3. Chọn `dashboard_fingerprint.txt` từ đúng gói BIN đã nạp, bấm **Xác minh và kết nối**. Kiểm tra phiên bản hiển thị. Tệp này chứa dấu chứng chỉ TLS, hoàn toàn khác mẫu vân tay ZW111.
4. Nhập Master hiện tại, bấm **Mở kho**. Nếu thiết bị đã có dữ liệu nhưng Studio yêu cầu tạo kho, dừng lại để kiểm tra bo và phiên bản.
5. Khi xong, **Khóa kho → Ngắt kết nối**, rồi thoát quản trị trên TFT. Studio cố đóng phiên khi thoát và kiểm tra thời gian không hoạt động khi nhận thông điệp. Nếu kết nối bị ngắt, kiểm tra trực tiếp trên TFT.

### Điện thoại hoặc máy tính qua Wi-Fi

1. Chọn **Quản lý Wi-Fi** trên TFT và quét ngón chính.
2. Kết nối mạng hiển thị trên TFT (mặc định `PrivateKey-S3`) bằng mật khẩu 8 số trên TFT. Giữ kết nối với mạng này nếu điện thoại báo không có Internet.
3. Mở **https://192.168.4.1** hoặc chọn kết nối Wi-Fi trong Studio. Nếu trình duyệt cảnh báo chứng chỉ, chỉ nhập Master sau khi xác minh được dấu chứng chỉ của thiết bị. Nếu không đối chiếu được, dùng Studio với tệp dấu SHA-256.
4. Mạng nhận tối đa 3 máy. Phiên quản trị kéo dài 5 phút. Bấm OK trên màn quản lý Wi-Fi để xem máy đang kết nối. Chọn địa chỉ, bấm OK rồi giữ OK theo yêu cầu để ngắt và chặn máy trong phiên.
5. Khóa kho khi xong. Giữ UP hoặc giữ OK ở màn quản trị để kết thúc phiên. Nếu sắp hết giờ, mở phiên mới trước khi thêm vân tay.

### Quản lý tài khoản và vân tay

- **Kho tài khoản** lưu tối đa 16 mục. Dùng tên dễ nhận ra trên TFT. Kiểm tra kỹ trường tên đăng nhập và mật khẩu trước khi lưu. Trường website giúp bạn nhận diện tài khoản, thiết bị không kiểm tra tên miền của cửa sổ đang nhận phím.
- **Vân tay & PIN** quản lý tối đa 10 mẫu trong danh sách ứng dụng. Đặt tên, đổi tên, quét kiểm tra hoặc chọn mẫu làm chính. Chỉ ngón chính xác thực các chức năng quan trọng.
- Khi thêm mẫu, nhập PIN AutoType, giữ OK và quét ngón chính hiện tại. Sau đó nhấc tay, dùng ngón mới theo TFT và quét lại để xác nhận. Khi đổi ngón chính, giữ cả hai ngón sẵn sàng.
- **Security Key** quản lý thông tin đăng nhập lưu trên thiết bị. Mở kho trước, sau đó dùng PIN FIDO. Giới hạn trong mã nguồn là 128 vị trí. Trước khi xóa một mục, hãy xác minh cách đăng nhập khác vào dịch vụ đó.

### Tìm chức năng trong Studio

| Trang | Công việc |
|---|---|
| Trang chủ, Kết nối thiết bị | Xem trạng thái, chọn COM hoặc Wi-Fi, mở và khóa kho. Dấu — có thể do chưa đọc danh sách. |
| Kho tài khoản | Tìm kiếm, thêm, sửa và xóa tài khoản. Dùng dữ liệu giả khi kiểm thử. |
| Vân tay & PIN, Hiệu ứng ZW111 | Quản lý chủ sở hữu, PIN AutoType và bốn trạng thái đèn. |
| Security Key | Mở danh sách passkey bằng PIN FIDO, chuyển trang hoặc xóa mục đã chọn. |
| Bluetooth, Wi-Fi | Quản lý máy BLE đã ghép và xem hướng dẫn AP. Ngắt máy khách Wi-Fi trên TFT. |
| Giao diện TFT, Màn hình khởi động, Phím tắt | Chỉnh bố cục, logo, màu, thời gian, thao tác nút và tài khoản yêu thích. |
| Chẩn đoán, Firmware | Quét COM, đọc trạng thái, tính SHA-256 của BIN để so với giá trị tham chiếu. Phải nạp bằng bộ nạp riêng. |
| Sao lưu & khôi phục | Nhập hoặc xuất mẫu TFT. Bản sao flash cần bộ nạp. Tệp mẫu không khôi phục được kho. |
| Cài đặt | Chọn sáng, tối hoặc theo hệ thống. Ctrl+K tìm chức năng, Ctrl+S xuất mẫu khi đang chỉnh TFT. |

<a id="fido"></a>

## 5. Khóa bảo mật USB và WebAuthn

Firmware công bố `FIDO_2_0`, thuật toán ES256 và giao tiếp USB. Có hỗ trợ một số thao tác từ CTAP 2.1. Không coi đây là triển khai CTAP 2.1 đầy đủ. Bluetooth trong bản này dùng cho bàn phím.

### Thử đăng ký và đăng nhập

1. Cắm USB native bằng cáp dữ liệu. Chọn **Khóa bảo mật**. Dòng **Sẵn sàng / Chờ yêu cầu** cho biết thiết bị đang đợi ứng dụng gửi yêu cầu.
2. Mở [WebAuthn.io](https://webauthn.io/) trên máy thử. Nhập một tên mới, ví dụ `PrivateKey_Test_370`. Nếu trang có tùy chọn nâng cao, chọn **Cross-Platform**, **Security Key** và **ES256**. Có thể chọn **Discoverable Credential → Discouraged** cho lượt kiểm tra cơ bản.
3. Chọn **Register** rồi chọn khóa bảo mật ngoài trong hộp thoại hệ điều hành. Đặt hoặc nhập PIN FIDO khi được yêu cầu. Nhấc ngón tay nếu màn hình yêu cầu, sau đó quét ngón chính.
4. Khi trang báo đăng ký thành công, giữ nguyên tên và chọn **Authenticate**. Chọn đúng khóa vừa đăng ký. Hoàn tất xác thực cho đến khi trang báo đăng nhập thành công.
5. Muốn thử passkey lưu trên thiết bị, đăng ký với tên khác và chọn **Discoverable Credential → Required** nếu trang hỗ trợ. Đối chiếu danh sách trong mục Security Key.
6. Khi không có yêu cầu đang xử lý, giữ OK khoảng 1,5 giây để về menu. UP/DOWN ở màn Sẵn sàng chuyển trang trạng thái.

Nếu trang báo *This security key doesn’t look familiar*, kiểm tra đúng website, tài khoản và khóa đã dùng khi đăng ký. Việc đổi tên thử nghiệm chỉ có tác dụng sau khi đăng ký thành công với tên mới. Không reset khóa vì một lần đăng nhập lỗi.

<a id="go"></a>

## 6. Nhập USB và cách chọn chế độ gõ

**Thử bằng dữ liệu giả trước.** Bàn phím sẽ gõ vào ô đang có con trỏ. Chọn bố cục US, tắt bộ gõ tiếng Việt và chỉ dùng ký tự ASCII được hỗ trợ trong dữ liệu cần gõ.

1. Cắm USB native, vào **Nhập USB**. Nhập PIN AutoType và quét vân tay chính.
2. Chọn tài khoản. Nếu tài khoản đặt **Chọn trên TFT**, chọn cách nhập theo bảng dưới.
3. Đặt con trỏ đúng ô. Kiểm tra lại tài khoản trên TFT, giữ OK khoảng một giây rồi nhả và quét ngón chính lần nữa.
4. Thiết bị kiểm tra Caps Lock và cố đưa về OFF nếu đang bật. Nếu chưa nhận được trạng thái, bấm Caps Lock trên bàn phím máy nhận theo TFT và chờ xác nhận OFF.
5. Trong khoảng chờ 3 giây, không đổi cửa sổ. Bấm nút để dừng nếu phát hiện sai đích. Ký tự đã gửi không thể tự thu hồi.

| Chế độ | Chuỗi thao tác | Khi nên dùng |
|---|---|---|
| Chỉ tên đăng nhập | Gõ username | Thử với Notepad hoặc trang chỉ hỏi username |
| Chỉ mật khẩu | Gõ password | Đã đặt con trỏ vào ô mật khẩu |
| User → Enter → Pass | Username → Enter → chờ khoảng 2,5 giây → password | Muốn tự kiểm tra trước khi gửi |
| Enter + OK nhập pass | Username → Enter → chờ bạn bấm OK → password | Trang tải chậm hoặc cần kiểm tra ô tiếp theo |
| Tự đăng nhập | Username → Enter → chờ → password → Enter cuối | Chỉ dùng sau khi đã kiểm tra đúng luồng trang |

Nếu trang yêu cầu Tab giữa hai ô, dùng hai lượt nhập riêng. Với trang có tốc độ tải thất thường, ưu tiên **Enter + OK nhập pass**. Báo gửi xong trên TFT chỉ xác nhận thiết bị đã gửi phím.

<a id="ble"></a>

## 7. Bàn phím Bluetooth LE

### Thử trước khi nhập tài khoản

1. Tạm tắt Bluetooth trên máy khác từng ghép với thiết bị. Mở trình soạn thảo trống trên máy cần thử.
2. Trên TFT chọn **Bluetooth → Thử bàn phím**. Nhập PIN AutoType và quét ngón chính.
3. Mở màn thêm thiết bị Bluetooth trên Windows hoặc iPhone, tìm tên BLE đã đặt (mặc định `PrivateKey-S`). Chỉ xác nhận nếu mã ghép trên hai bên trùng nhau. Bấm UP để hủy nếu không đúng.
4. Xác nhận máy nhận trên TFT bằng OK. Đặt con trỏ vào vùng thử, giữ OK khoảng một giây, nhả và quét lại. Chờ Caps Lock ở trạng thái OFF.
5. Kết quả mong đợi là `demo123` và không có Enter cuối. Nếu chưa nhận đúng chuỗi này, chưa dùng tài khoản thật.

### Tự nhập bằng BLE sau khi thử thành công

1. Trong Studio hoặc Dashboard, lưu tài khoản ở **Kho tài khoản**. Vào **Phím tắt**, tải cấu hình và chọn **Auto Login (Enter cuối)** cho tài khoản cần tự gửi. Lưu rồi thoát quản trị. Nếu muốn chọn mỗi lượt, đặt **Chọn trên TFT**.
2. Trên TFT chọn **Bluetooth → Nhập BLE**. Nhập PIN AutoType 6 số, giữ OK để gửi và quét ngón chính. Đợi máy nhận kết nối. Nếu vừa ghép, ở lại trong menu Bluetooth.
3. Dùng UP/DOWN chọn tài khoản rồi bấm OK. Nếu menu cách nhập hiện ra, chọn **Tự đăng nhập**. Nếu đã lưu cách nhập, bước này được bỏ qua.
4. Kiểm tra đúng máy nhận trên TFT rồi bấm OK. Mở trang đăng nhập và đặt con trỏ vào ô tên đăng nhập. Giữ OK khoảng một giây, nhả rồi quét lại ngón chính.
5. Chờ Caps OFF và đếm ngược 3 giây. Thiết bị gõ tên, nhấn Enter, đợi khoảng 2,5 giây, gõ mật khẩu rồi nhấn Enter cuối. Nếu trang tải chậm, chọn **Enter + OK nhập pass** và chỉ bấm OK sau khi đã nhìn thấy con trỏ ở ô mật khẩu.

### Các mục trong menu Bluetooth

| Mục | Cách dùng |
|---|---|
| Nhập BLE | Chọn tài khoản và chế độ gõ như Nhập USB. Xác nhận đúng máy nhận trước khi gửi |
| Thử bàn phím | Gửi chuỗi thử cố định |
| Ghép nối mới | Ghép máy tin cậy, xác nhận máy trong 45 giây. Bấm OK hoặc chờ 10 giây để trở về mục thử |
| Nhập khách | Dùng với máy hỗ trợ phiên xác thực không lưu ghép nối |
| Thiết bị đã lưu | Xem và quên máy ghép trước đó. Studio cũng có **Bluetooth** |
| Quay lại | Rời menu và đóng liên kết đang giữ |

Sau khi ghép, ở lại menu Bluetooth để thử. Liên kết tin cậy có thể được giữ đến 5 phút không thao tác nếu máy nhận vẫn kết nối. Phiên chọn và nhập tài khoản có thời hạn 180 giây, tính cả thời gian tìm máy. Ra khỏi menu, chuyển sang khách, ghép máy mới hoặc quản lý danh sách có thể đóng liên kết.

Nếu mất kết nối giữa lúc gõ, kiểm tra và xóa phần đã nhập trước khi thử lại. Thiết bị không tự gửi lại cả chuỗi hoặc chuyển sang USB.

<a id="den"></a>

## 8. Đèn ZW111 theo bốn trạng thái

Từ 3.6.7, mỗi trạng thái có thể dùng một cấu hình riêng. Khi nâng cấp, cấu hình đèn trước đây làm nền. Các trạng thái chưa đặt riêng sẽ theo nền.

| Trạng thái | Màu gợi ý | Hiệu ứng | Chu kỳ | Lặp |
|---|---|---|---:|---:|
| Bình thường | Tắt | — | — | — |
| Chờ quét | Xanh dương | Thở | 20 | 0 |
| Quét thành công | Xanh lá | Sáng liên tục | — | — |
| Quét thất bại | Đỏ | Nhấp nháy | 4 | 2 |

1. Mở kho. Trong Studio chọn **Hiệu ứng ZW111**. Trên Dashboard Wi-Fi mở phần vân tay và chọn **Làm mới**.
2. Chọn **Bình thường** trước. Chọn **Tắt** nếu muốn đèn nghỉ khi không quét hoặc chọn một màu. **Tự động theo cảm biến** giao quyền điều khiển cho ZW111 và tạm ngừng hiệu ứng riêng.
3. Bấm **Lưu đèn ZW111**. Nhập PIN AutoType, giữ OK trên TFT và quét ngón chính. **Lưu từng trạng thái trước khi chuyển mục** để tránh mất phần vừa chỉnh.
4. Khi chuyển giữa tự động và thủ công, ngắt hẳn nguồn cảm biến rồi cấp lại. Nếu có pin, rút USB có thể chưa đủ. Mở lại một chức năng vân tay để khởi tạo cảm biến.
5. Đặt ba trạng thái còn lại theo bảng hoặc chọn **Theo bình thường**. Thử một lần đúng và một lần với ngón chưa đăng ký trong **Quét kiểm tra**.

Có 7 màu và 5 hiệu ứng gồm sáng liên tục, thở, nhấp nháy, sáng dần và tắt dần. Màu cuối chỉ áp dụng khi thở. Chu kỳ 0 dùng tốc độ mặc định, 1–100 tương ứng 0,1–10 giây. Số lần lặp 0 nghĩa là lặp liên tục trong thời gian trạng thái còn hiệu lực.

Đèn kết quả trở về nền sau khoảng 1 giây hoặc đổi sớm hơn khi có lượt quét mới. Hiệu ứng dài có thể bị cắt ngắn. Đèn xanh chỉ báo vân tay khớp, chưa xác nhận PIN đúng hoặc website đã đăng nhập. Hiệu ứng không áp dụng cho từng ảnh trong quá trình đăng ký mẫu hay thiết lập chủ lần đầu. Khả năng hiển thị phụ thuộc phiên bản ZW111.

<a id="custom"></a>

## 9. Phím tắt, tài khoản yêu thích và logo

### Điều hướng và 13 phím tắt

Nhấn đơn giữ nguyên chức năng lên, xuống và chọn. Phím tắt chỉ hoạt động ở menu chính. Khoảng cách giữa các lần nhấn liên tiếp tối đa 280 ms. Nhấn giữ khoảng 1,5 giây rồi nhả.

| Thao tác | Mặc định nếu chưa lưu cấu hình riêng |
|---|---|
| UP × 2 | Khóa bảo mật |
| DOWN × 2 | Nhập USB |
| OK × 2 | Tài khoản yêu thích. Nếu chưa đặt, mở Nhập USB |
| Giữ UP | Quản lý Wi-Fi |
| Giữ DOWN | Quản lý USB |
| Giữ OK, UP × 3, DOWN × 3, OK × 3 | Chưa gán |
| UP + DOWN, UP + OK, DOWN + OK, UP + DOWN + OK | Chưa gán |

Trong **Phím tắt**, tải cấu hình hiện tại, chọn hành động rồi lưu. Các phím tắt không bỏ qua yêu cầu PIN và vân tay. Vào **Bluetooth → Nhập BLE** nếu muốn gõ không dây.

### Đặt tài khoản yêu thích

1. Tạo tài khoản trong kho, sau đó tải lại danh sách.
2. Vào **Phím tắt**, chọn tài khoản yêu thích và cách nhập cho tài khoản đó. Lần đầu nên dùng **Chỉ username**.
3. Kiểm tra **OK × 2** đang gán **Tài khoản yêu thích**, lưu rồi thoát quản trị.
4. Cắm USB native và nhấn OK hai lần tại menu chính.

> Riêng đường tắt yêu thích sẽ dùng **User → Enter → Pass** nếu tài khoản đang đặt **Chọn trên TFT**. Hãy chọn rõ chế độ trước khi thử để tránh gõ cả mật khẩu.

### Chọn một trong 24 giao diện TFT

1. Trong **Giao diện TFT**, bấm **Đọc TFT** rồi **Xuất .pktheme** để giữ mẫu gốc. Mẫu 09 Dòng thời gian khi mới mở ứng dụng là mẫu cục bộ.
2. Chọn bố cục, bật hoặc tắt thanh trạng thái và biểu tượng, chỉnh kiểu vạch, sắp xếp menu. Màn xem trước trên máy tính thay đổi ngay. Các tùy chọn có dấu sao chỉ dùng để mô phỏng.
3. Nếu thấy `Invalid theme or contrast`, kiểm tra chỉ số **Firmware**. Chữ và nền phải chênh lệch độ sáng ít nhất 115 theo cách tính của thiết bị. Ví dụ với nền `#080A10`, đổi chữ đỏ sẫm `#800000` thành `#F5F7FF` hoặc bấm **Tự chọn màu chữ**. Có thể giữ đỏ rượu ở mục chọn.
4. Bấm **Thử 15s** để xem trên màn thật. Bấm **Hủy thử** hoặc đợi hết giờ. Để ghi lâu dài, bấm **Áp dụng và lưu**, chờ xác nhận và đọc lại. Thoát quản trị để kiểm tra menu.
5. Muốn quay về mẫu đã sao lưu, chọn **Nhập**, mở tệp `.pktheme`, thử trước rồi lưu. Tệp PK1 chỉ chứa bố cục, các cờ hiển thị, kiểu vạch, thứ tự menu và ba màu nền, chữ, mục chọn.

### Tên thiết bị, logo và khởi động

1. Mở kho và chọn **Màn hình khởi động**. Trên Dashboard Wi-Fi, mở **Khởi động và tên thiết bị**.
2. Tên thiết bị có tối đa 15 ký tự A–Z, a–z, 0–9, dấu cách bên trong, gạch ngang hoặc gạch dưới. Ví dụ `DK-Key`. Tên này công khai trên BLE và Wi-Fi. Sau khi khởi động lại, tên cũng xuất hiện trên đầu menu TFT và chuỗi tên sản phẩm USB native. Cổng COM CH343, định danh FIDO và tên tệp chương trình vẫn giữ nguyên. Máy nhận có thể lưu tên USB/BLE cũ. Muốn khôi phục các tên mặc định trong phần hướng dẫn bên dưới, để trống tên và lưu.
3. Tiêu đề và dòng phụ trên màn khởi động chỉnh riêng, hỗ trợ tiếng Việt. Bật hoặc tắt kiểm tra RGB, mỗi màu khoảng 250 ms cộng thời gian truyền ảnh. Thời lượng logo từ 0 đến 15 giây nguyên, không bao gồm kiểm tra RGB hoặc thời gian khởi tạo. Đặt 0 để bỏ qua logo. Tắt thêm RGB để vào menu sớm nhất.
4. Chọn màu phần **Đã chạy**. Tự phối màu đối lập đảo các bit RGB565 rồi chọn trắng hoặc đen nếu độ sáng quá gần nhau. Muốn tự chọn màu **Còn lại**, tắt tự phối. Chênh lệch độ sáng quy đổi cần đạt ít nhất 80 trên thang 255. Thử vàng và xanh dương. Màu thanh độc lập với màu nhấn của logo.
5. Bấm **Lưu cấu hình** hoặc **Lưu khởi động**, chờ xác nhận, kết thúc quản trị rồi nhấn RESET một lần. Đọc lại cấu hình và kiểm tra tên mới, thứ tự RGB nếu bật, thời lượng logo, màu đầu và cuối thanh. Đổi tên không tự xóa thiết bị ghép. Khi kiểm tra Wi-Fi, tìm tên mới thay cho PrivateKey-S3.

Mở **Màn hình khởi động**, tải cấu hình hiện tại, sửa tiêu đề, phụ đề, màu nền và màu nhấn. Chọn logo tùy chỉnh rồi mở ảnh PNG/JPG/WebP tối đa 5 MB trong Studio. Ảnh được thu về 24 × 24 pixel nên dùng hình vuông, ít chi tiết, tương phản rõ. Xem trước, lưu và khởi động lại. Màn khởi động có thời lượng tùy chỉnh 0–15 giây và tốc độ mục tiêu 30 FPS. Logo này chỉ thay đổi màn TFT.

<a id="test"></a>

## 10. Kiểm thử sau khi nâng cấp

| Thử nghiệm | Kết quả cần thấy |
|---|---|
| RESET và xem log COM | Đúng `privatekey_s3`, phiên bản 3.7.0, không khởi động lặp |
| Nhấn từng nút ở menu | Di chuyển, chọn đúng mục. Nhấn đơn không kích hoạt phím tắt khác |
| Mở kho bằng Master cũ | Tài khoản và tên vân tay còn đúng |
| Quét đúng và quét sai một lần | Ngón chính được chấp nhận, ngón lạ bị từ chối, đèn về nền |
| Thử Nhập USB với username giả | Đúng `demo123`, không gõ mật khẩu |
| Bluetooth → Thử bàn phím | Gõ đúng `demo123`, không xuống dòng |
| Đăng ký rồi xác thực WebAuthn | Cùng tài khoản thử đăng nhập thành công |
| Ngắt và cấp lại nguồn | Đọc lại đủ cấu hình đèn, logo và phím tắt đã lưu |
| Đọc TFT → Thử 15s → Hủy thử | Giao diện cũ trở lại. Không ghi thay đổi nếu chưa bấm lưu. |
| Studio qua COM rồi qua Wi-Fi | Kết thúc phiên trước khi chuyển. Cả hai đường đều xác minh đúng chứng chỉ và đọc được dữ liệu. |

<a id="loi"></a>

## 11. Xử lý sự cố

| Hiện tượng | Việc nên làm trước |
|---|---|
| Không thấy COM | Cắm CH343, thử cáp dữ liệu khác, đóng ứng dụng đang giữ cổng. Không cố định COM4 |
| Cổng USB không sáng đèn, TFT tối | Ngắt kết nối. Kiểm tra cáp, đầu cắm, nguồn và sơ đồ bo trước khi tiếp tục. Lỗi không có nguồn khác với HID không hiện COM |
| TFT không phản hồi | Mở monitor, xem `pk_keys`. GPIO4/5/6 phải chuyển từ 1 xuống 0 khi nhấn. Nếu có thay đổi, kiểm tra log `pk_tft` và lỗi SPI |
| ZW111 ngoại tuyến | Kiểm tra GND, nguồn, TX/RX chéo và log `Online baud=… templates=…`. Không xóa mẫu để sửa lỗi UART |
| Lưu đèn được nhưng không đổi màu | Kiểm tra Bình thường có đang để Tự động, cấp lại nguồn cảm biến, thử chu kỳ 0 và cùng màu. Tìm `LED scene` hoặc `no ACK` trong log |
| Studio báo sai chứng chỉ | Chọn lại dấu SHA-256 của đúng lần biên dịch đã nạp. Không tắt kiểm tra chứng chỉ |
| Studio báo `ConnectFailure` | Kiểm tra phiên quản lý còn mở và chọn đúng USB hoặc Wi-Fi. Nếu qua Wi-Fi, xác nhận máy đang nối đúng AP |
| BLE vừa ghép đã ngắt | Ở lại menu Bluetooth, tắt Bluetooth trên máy nhận khác. Xem `pk_ble`, `Host connected`, `Auth`, `Input subscription=1` và lý do ngắt |
| iPhone thấy thiết bị nhưng Windows không thấy | Ngắt kết nối iPhone, mở **Ghép nối mới**. Nếu cần, quên đúng cặp trên cả máy nhận và TFT rồi ghép lại |
| Máy nhận không gõ | Thử bàn phím với dữ liệu giả, kiểm tra máy đích, trạng thái HID, Caps OFF, bố cục US và vị trí con trỏ |
| Quên PIN AutoType | Nếu còn Master và quyền truy cập quản trị, dùng **Vân tay & PIN → Đặt PIN mới** |
| Quên Master hoặc PIN FIDO bị khóa | Dừng thử mã. Dùng phương thức đăng nhập dự phòng. Studio không khôi phục được Master đã quên. Đặt lại PIN AutoType không mở khóa FIDO |
| Colab báo lỗi | Tìm lỗi đầu tiên chứa `error:` trong log. Dòng cuối `Error 2` thường chỉ báo bước biên dịch đã thất bại |
| Không tìm thấy EXE | Kiểm tra đã chạy BAT trong gói 4.1.0, xem lỗi tải NuGet hoặc lỗi CS đầu tiên. Tệp đích nằm trong thư mục Desktop. |
| Mở EXE báo thiếu DLL hoặc WebView2 | Chép đủ thư mục Desktop và kiểm tra Runtime x64 trên máy đích. |
| Chỉ xem được TFT ngoại tuyến | Đóng tệp HTML, chạy EXE từ thư mục Desktop và vào Kết nối thiết bị. |
| Không thấy passkey sau đăng ký | Kiểm tra đã chọn đúng khóa ngoài và đăng ký dạng discoverable. Mở lại Security Key bằng PIN FIDO. |
| Studio không nhận mẫu TFT | Đọc cấu hình hiện tại, thử một mẫu có sẵn, kiểm tra độ sáng và dùng tệp PK1 hợp lệ. |

Khi báo lỗi, chỉ gửi phiên bản, chế độ trên TFT và vài dòng log đã che thông tin cá nhân. Không chia sẻ PIN, Master, khóa TLS, BIN riêng hoặc bản sao flash.

## 12. Kiến trúc và phạm vi kiểm chứng

Studio 4.1.0 dùng `Host.cs` để mở cửa sổ và kiểm tra chứng chỉ, `Wired.cs` cho đường COM, `Web/device.js` cho giao tiếp với ứng dụng và `Web/live.js` cho biểu mẫu quản trị. Tài nguyên giao diện được nhúng trong EXE. Không cần chạy máy chủ localhost.

### Bảng phân vùng legacy

| Phân vùng | Địa chỉ đầu | Kích thước |
|---|---:|---:|
| nvs | `0x9000` | 24 KiB |
| phy_init | `0xF000` | 4 KiB |
| factory | `0x10000` | 3 MiB |
| pkvault | `0x310000` | 128 KiB |
| pkresident | `0x330000` | 256 KiB |

Trong môi trường ESP-IDF v5.5 đã kích hoạt, chạy từ thư mục `firmware_source` để biên dịch bản LAB.

```bash
python security/build_preview.py --profile legacy-lab
```

Nếu tiếp tục một bản build legacy đã được xác minh với cấu hình không đổi, thêm `--resume`. Không hoán đổi `partitions.csv` với `partitions_secure.csv`. Cấu hình `secure-build-only` dùng bố trí khác và không thuộc quy trình nâng cấp bên trên.

**Phạm vi kiểm tra.** README này đối chiếu mã nguồn nhúng trong notebook và ZIP Desktop. Giao diện đã được thử với phản hồi mô phỏng. Chưa xác minh bản EXE trên Windows và các kết nối phần cứng trong lần đối chiếu này. Dùng checklist mục 10 trên bo của bạn trước khi dùng dữ liệu thật.

**Giấy phép.** Giữ các giấy phép trong gói firmware và thư mục Web, bao gồm Inter, Lucide và các điều khoản đi kèm WebView2.
