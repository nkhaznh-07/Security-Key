# PrivateKey S3 — 3.3.0

**Personal Security Key · Biometric Authentication · Secure Wired Management**

PrivateKey S3 là dự án khóa bảo mật cá nhân sử dụng ESP32-S3, màn hình TFT và cảm biến vân tay ZW111. Thiết bị kết hợp xác thực FIDO2/WebAuthn, lưu trữ thông tin đăng nhập, tự động nhập bằng USB HID và quản trị thông qua Wi-Fi hoặc kết nối có dây.

| Thông tin | Giá trị |
|---|---|
| Firmware | 3.3.0 Secure Wired Management |
| Nền tảng | ESP32-S3, SPI Flash 16 MB (ví dụ N16R8) |
| Framework | ESP-IDF v5.5 |
| Màn hình | TFT ST7735 SPI 1,8 inch, 128 × 160 |
| Xác thực vật lý | ZW111, vân tay chính |
| Điều hướng | UP / DOWN / OK |
| Phần mềm quản trị | PrivateKey Studio 2.1 trở lên có hỗ trợ Secure Wired (khuyến nghị Studio 3.0 Portable) |
| Trạng thái | Bản thử nghiệm, chưa được chứng nhận FIDO |

> **Quan trọng:** README này mô tả đúng phần cứng DevKit hai cổng USB của bản 3.3.0. Không dùng firmware này nguyên trạng trên XIAO ESP32-S3 hoặc bo flash 8 MB. Không sử dụng thiết bị làm phương thức đăng nhập duy nhất cho tài khoản quan trọng.

## Mục lục

- [1. Chức năng](#1-chức-năng)
- [2. Điểm mới trong 330](#2-điểm-mới-trong-330)
- [3. Phần cứng](#3-phần-cứng)
- [4. Hai cổng USB-C](#4-hai-cổng-usb-c)
- [5. Biên dịch và nạp](#5-biên-dịch-và-nạp)
- [6. Hướng dẫn vận hành](#6-hướng-dẫn-vận-hành)
- [7. Dashboard và Studio](#7-dashboard-và-studio)
- [8. Bảo mật và dữ liệu](#8-bảo-mật-và-dữ-liệu)
- [9. Hiệu năng](#9-hiệu-năng)
- [10. Kiểm thử](#10-kiểm-thử)
- [11. Xử lý sự cố](#11-xử-lý-sự-cố)
- [12. Cấu trúc dự án](#12-cấu-trúc-dự-án)
- [13. Định hướng phát triển](#13-định-hướng-phát-triển)

## 1. Chức năng

| Nhóm chức năng | Nội dung |
|---|---|
| Security Key | FIDO2/CTAP2 qua USB HID; xác thực WebAuthn bằng PIN và vân tay theo yêu cầu của thiết bị |
| Passkey | Credential ES256; hỗ trợ resident/discoverable credential, tối đa 128 slot theo cấu hình mã nguồn |
| AutoType | Tự gõ tên đăng nhập và mật khẩu qua USB keyboard HID, xác nhận trực tiếp trên thiết bị |
| Auto Login | Tên đăng nhập → Enter → đợi → mật khẩu → Enter cuối có thể hủy |
| Caps Lock Guard | Kiểm tra LED report từ máy tính; không gõ nếu chưa xác nhận Caps Lock OFF |
| Kho tài khoản | Tối đa 16 mục; thêm, sửa, xóa; Master Password riêng |
| PIN AutoType | PIN 6 chữ số có giới hạn thử và xác thực vân tay |
| Sinh trắc học | Quản lý tối đa 10 mẫu có tên; một mẫu chính; thêm, đặt tên, thử và đổi mẫu chính |
| Màn hình | Menu tiếng Việt, thông báo trạng thái, tùy chỉnh logo và màu khởi động |
| Wi-Fi | AP quản trị cục bộ, WPA2, HTTPS, tối đa 3 máy khách; danh sách máy khách trên TFT |
| Quản trị USB | TLS 1.2 qua UART/CH343 bằng giao thức frame PK33; không cần Wi-Fi |
| Phần mềm PC | Studio Portable: quản trị tài khoản, vân tay/PIN, Passkey, khởi động, chẩn đoán |
| Khôi phục và bảo trì | Sao lưu flash, cập nhật có kiểm tra phù hợp, monitor UART; không tự xóa NVS |

Không phải mọi website hoặc hệ điều hành đều chấp nhận authenticator thử nghiệm. Không hỗ trợ xác thực NFC, BLE FIDO hay USB CDC quản trị trên một cổng trong bản này. Firmware không có chức năng đọc URL đang mở, tự nhận biết ô nhập mật khẩu, hay xác nhận website đã đăng nhập thành công.

## 2. Điểm mới trong 3.3.0

- Thêm chế độ **Quản lý USB** trong menu chính; yêu cầu vân tay chính.
- Dùng UART0 qua CH343 để truyền TLS 1.2 trong frame PK33, tách khỏi cổng USB HID.
- Sử dụng cùng API quản trị kho như Dashboard Wi-Fi; không cung cấp giao thức quản trị plaintext qua UART.
- Kiểm tra SHA-256 chứng chỉ của đúng firmware đã nạp.
- Giữ cấu trúc phân vùng và định dạng dữ liệu của 3.2.0 theo thiết kế; nâng cấp phần mềm không chủ động xóa PIN và dữ liệu.
- Kế thừa tối ưu CPU, SPI DMA, xử lý ZW111, CTAPHID và AutoType của 3.2.0.
- Studio 3.0 Portable là phần mềm quản trị nâng cấp riêng, có giao diện sáng/tối và tìm kiếm tài khoản.

## 3. Phần cứng

### Danh sách linh kiện

| SL | Linh kiện | Ghi chú |
|---:|---|---|
| 1 | ESP32-S3 DevKit 16 MB | Hai cổng USB-C (Native USB và USB-UART) |
| 1 | TFT ST7735 128 × 160 | SPI, không cảm ứng, profile BLACKTAB |
| 1 | ZW111 | Cảm biến vân tay UART |
| 3 | Nút bấm | UP, DOWN, OK |
| 1 | Cáp USB-C truyền dữ liệu | Có thể dùng thêm cáp cho monitor |
| 1 bộ | Dây nối/vỏ | Đảm bảo cách điện và chắc chắn |

### Kết nối TFT

| Chân TFT | ESP32-S3 | Vai trò |
|---|---|---|
| SCL / SCK | GPIO12 | Clock SPI |
| SDA / MOSI | GPIO11 | Dữ liệu SPI |
| CS | GPIO10 | Chọn màn hình |
| DC / A0 | GPIO9 | Lệnh/dữ liệu |
| RES / RST | GPIO8 | Reset màn hình |
| VCC | 3V3 | Nguồn nếu module tương thích |
| GND | GND | Mass |
| BL / LED | 3V3 | Chỉ khi module có mạch giới hạn dòng và hỗ trợ cách cấp này |

### Kết nối ZW111

| Chân ZW111 theo pinout bản 1.2.0 | ESP32-S3 |
|---|---|
| 1 – V_SENSOR | 3V3 |
| 2 – TOUCH_OUT | GPIO40 |
| 3 – VCC | 3V3 |
| 4 – TX | GPIO42 (RX ESP32) |
| 5 – RX | GPIO41 (TX ESP32) |
| 6 – GND | GND |

ZW111 sử dụng UART1; thử baud 57600 trước. TOUCH_OUT không dùng để quyết định xác thực. Mã nguồn xác nhận TX ESP32 là GPIO41, RX là GPIO42. Các chân nguồn trên bảng dựa trên sơ đồ 1.2.0 của dự án; **phải đối chiếu đúng biến thể ZW111, thứ tự đầu nối, điện áp cấp và mức logic trước khi cấp điện. Không suy đoán theo màu dây.**

### Nút bấm

| Nút | Chân tín hiệu | Chân còn lại |
|---|---|---|
| UP | GPIO4 | GND |
| DOWN | GPIO5 | GND |
| OK | GPIO6 | GND |

GPIO có pull-up nội, mức HIGH khi thả, LOW khi nhấn. Không nối nút vào 5 V. Không dùng BOOT để thay thế vân tay.

### Sơ đồ khối

```mermaid
flowchart LR
    PC[Máy tính / Studio] <-->|UART0 CH343 / TLS PK33| MCU[ESP32-S3]
    HOST[Máy tính / USB host] <-->|Native USB HID| MCU
    PHONE[Điện thoại / PC] <-->|Wi-Fi AP / HTTPS| MCU
    MCU -->|SPI| TFT[TFT ST7735]
    MCU <-->|UART1| FP[ZW111]
    BTN[UP / DOWN / OK] -->|GPIO4 / 5 / 6| MCU
```

Không đấu thêm pin 603450 hoặc mạch sạc vào nguồn USB khi chưa có thiết kế bảo vệ và quản lý đường nguồn thích hợp. Bản 3.3.0 chưa có chức năng quản lý pin chuyên dụng; ưu tiên cấp USB khi kiểm thử.

## 4. Hai cổng USB-C

| Cổng | Công dụng |
|---|---|
| USB / Native | FIDO HID, WebAuthn, Passkey, keyboard HID AutoType; đường D− GPIO19 và D+ GPIO20 |
| COM / UART | Nạp firmware, đọc log UART 115200, quản trị Studio qua CH343 khi mở chế độ Quản lý USB |

- Đăng nhập và AutoType hằng ngày chỉ cần Native USB.
- Quản trị có dây chỉ cần cổng COM/UART và chọn đúng chế độ trên TFT.
- Kết nối Wi-Fi có thể dùng một dây cấp nguồn; không cần PC nối UART để mở Dashboard.
- Không mở UART Monitor và Studio quản trị USB trên cùng một COM đồng thời.
- COM4 là số cổng từng được ghi nhận trên máy của dự án; Windows có thể cấp số khác.

## 5. Biên dịch và nạp

### Google Colab (khuyến nghị nếu máy ít dung lượng)

1. Sử dụng notebook **PrivateKey_S3_3.3.0_Secure_Wired_Colab.ipynb** và nguồn **PrivateKey_S3_3.3.0_Secure_Wired_Source.zip** đúng phiên bản.
2. Mở notebook trong Colab CPU. Chạy từng ô theo thứ tự, chờ cài ESP-IDF 5.5 và build xong.
3. Xác nhận log có `Project build complete`, đủ bootloader, partition table, application BIN và file tham số flash.
4. Tải gói Windows được notebook xuất. Gói chỉ có source không phải gói flash.
5. Giữ riêng file `dashboard_fingerprint.txt` của đúng bản firmware vừa build; không chia sẻ khóa riêng TLS hoặc backup.

### Nạp trên Windows

1. Giải nén toàn bộ gói flash; dùng Python 3.9+ và esptool 4.x (bộ nạp có thể cài phụ thuộc lần đầu).
2. Kết nối USB-UART, thoát Studio và Monitor đang giữ COM.
3. Chạy `FLASH_WINDOWS.bat`, chọn đúng số thứ tự hoặc tên COM hợp lệ được chương trình hỗ trợ.
4. Ưu tiên **sao lưu full 16 MB lần đầu**. Chỉ nâng cấp nhanh nếu công cụ xác nhận app cũ và bảng phân vùng khớp.
5. Xác nhận NAP; không rút cáp khi đang ghi. Mặc định 921600 baud, hạ 460800/115200 nếu lỗi.
6. Reset, đọc log với `MONITOR.bat` và xác nhận `App version: 3.3.0`.
7. Chuyển sang Native USB khi kiểm thử Security Key.

| Chế độ bộ nạp | Chức năng |
|---:|---|
| 1 | Nâng cấp nhanh có backup dữ liệu (~416 KiB), chỉ ghi app khi kiểm tra phù hợp |
| 2 | Backup full 16 MB rồi ghi bộ firmware |
| 3 | Chỉ backup full |
| 4 | Chỉ backup nhanh dữ liệu |

Backup nhanh không phải ảnh flash có thể khởi động độc lập. Giữ backup full an toàn, không upload/chia sẻ. Không dùng `erase_flash` hoặc ghi cưỡng bức để xử lý lỗi TFT/COM.

## 6. Hướng dẫn vận hành

Sau khởi động, dùng UP/DOWN chọn mục, OK để vào. Các thao tác giữ nút và quay lại theo chỉ dẫn của TFT (khác nhau giữa các chế độ).

### A. OWNER SETUP — thiết lập chủ sở hữu

Chỉ sử dụng khi chưa có chủ sở hữu. Xác nhận giữ OK theo TFT rồi làm theo hướng dẫn quét/nhấc tay. Firmware không tự thay chủ sở hữu đang tồn tại hoặc tự xóa mẫu. Nếu mất bản ghi chủ và cảm biến có nhiều mẫu, dừng và dùng dữ liệu sao lưu; không tùy tiện xóa cảm biến.

### B. SECURITY KEY / WEBAUTHN

1. Cắm Native USB, chọn Security Key.
2. TFT hiện READY / WAIT FOR REQUEST: thiết bị đang chờ yêu cầu FIDO từ host, chưa phải đã xác thực.
3. Mở [WebAuthn.io](https://webauthn.io/) và dùng một tên tài khoản thử mới.
4. Trong Advanced Settings, chọn Cross-Platform, Security Key, ES256; thử trước với Discoverable Credential = Discouraged và User Verification = Preferred, sau đó kiểm thử Required riêng.
5. Register theo hộp thoại của host; thiết lập hoặc nhập PIN FIDO khi được yêu cầu. Quét vân tay chính khi TFT yêu cầu.
6. Authenticate với đúng tên tài khoản và cùng thiết bị. Kiểm tra kết quả và thử ngón lạ phải bị từ chối.

PIN FIDO của firmware mới yêu cầu tối thiểu 12 ký tự Unicode và tối đa 63 byte UTF-8 khi thiết lập. PIN đã lưu từ phiên bản trước không tự động bị thay thế. Đây không phải PIN Windows Hello hay PIN AutoType. Không reset khóa nếu đang dùng khóa đó cho tài khoản thật. Có thể trở về menu bằng giữ OK khoảng 1,5 giây khi không có giao dịch FIDO đang chạy, rồi thả.

### C. AUTO TYPE

Điều kiện: kho đã khởi tạo bằng Master, có mục tài khoản, PIN AutoType đã thiết lập và vân tay chính hoạt động.

1. Cắm Native USB, chọn AutoType.
2. Xác thực PIN AutoType 6 số và vân tay chính theo TFT.
3. Chọn tài khoản bằng UP/DOWN/OK.
4. Chọn cách nhập, đặt con trỏ vào đúng ô trên máy tính.
5. Xác nhận vật lý, quét vân tay chính mới theo yêu cầu TFT.
6. Quan sát trạng thái Caps Lock và quá trình gửi HID.

| Chế độ | Hành vi |
|---|---|
| USERNAME ONLY | Chỉ gõ tên đăng nhập |
| PASSWORD ONLY | Chỉ gõ mật khẩu |
| USER ENTER PASS | Tên đăng nhập → Enter → đợi 2,5 giây → mật khẩu, không Enter cuối |
| ENTER + OK PASS | Gõ tên và Enter; đợi xác nhận OK để gõ mật khẩu |
| AUTO LOGIN | Tên đăng nhập → Enter → đợi 2,5 giây → mật khẩu → đợi 1 giây → Enter cuối |

- Chọn chế độ bằng nút vật lý, không tự gõ chỉ vì cắm USB.
- Chỉ dùng Auto Login khi đã chắc chắn đúng trang và ô nhập. Nếu trang chậm, dùng ENTER + OK PASS.
- Nếu hiện PRESS PC CAPS LOCK, nhấn một lần trên bàn phím PC để host có thể gửi LED report. Nếu không xác nhận OFF, firmware hủy tự gõ.
- Nhấn nút bất kỳ hoặc rút USB để hủy theo hướng dẫn TFT; có thể phải xóa thủ công phần dữ liệu đã gõ.
- HID dùng bố cục US ASCII. Giao diện TFT có tiếng Việt nhưng điều đó không nghĩa là HID gõ được mọi ký tự tiếng Việt.

## 7. Dashboard và Studio

### A. Quản lý Wi-Fi

1. Trên TFT chọn Quản lý Wi-Fi (Wi-Fi Dashboard), quét vân tay chính.
2. Vào Wi-Fi trên điện thoại hoặc máy tính, kết nối SSID PrivateKey-S3 với mật khẩu 8 chữ số ngẫu nhiên hiển thị trên TFT.
3. Mở `https://192.168.4.1`.
4. Xác minh chứng chỉ đúng firmware trước khi nhập bất kỳ bí mật nào.
5. Mở kho bằng Master hiện tại, sau đó thêm/sửa/quản lý tài khoản.
6. Khóa kho và thoát bằng thao tác UP theo TFT khi hoàn tất.

AP cục bộ không yêu cầu Internet; tối đa 3 máy khách, WPA2, phiên quản trị tối đa 300 giây. Quản lý máy khách AP qua TFT chỉ áp dụng khi Wi-Fi đang hoạt động.

### B. Quản lý USB / COM bằng PrivateKey Studio

1. Mở Studio hỗ trợ firmware 3.3.0 (ví dụ 3.0 Portable).
2. Cắm USB-UART CH343; TFT chọn **Quản lý USB**, xác thực vân tay chính.
3. Vào Kết nối, chọn file `dashboard_fingerprint.txt` đúng bản flash.
4. Quét COM và chọn đúng cổng CH343, bấm **Kết nối USB** (không phải nút Wi-Fi).
5. Nhập Master hiện tại, bấm Mở kho.
6. Dùng các trang Tài khoản, Vân tay & PIN, Passkey, Khởi động TFT.
7. Khi hoàn tất, Khóa kho → Ngắt USB → giữ UP theo TFT để thoát.

Studio Portable 3.0: giải nén thư mục mới, chạy OPEN_STUDIO.bat lần đầu để biên dịch EXE bằng .NET Framework có sẵn trên Windows. Sau đó mở PrivateKeyStudio.exe. Chưa kiểm chứng biên dịch và giao diện thực tế trên Windows trong môi trường tạo gói.

### C. Vân tay, PIN và khởi động TFT

- Trong mục Vân tay: thêm tên, nhập PIN AutoType hiện tại, xác nhận giữ OK và quét vân tay chính cũ. Khi thêm hoặc đổi mẫu chính, làm tiếp đúng yêu cầu quét trên TFT.
- Chỉ vân tay chính được dùng cho các chức năng quan trọng. Mẫu phụ không tự động mở khóa. Bản 3.3.0 không có xóa mẫu vân tay trong Dashboard.
- Mục PIN AutoType: xem trạng thái, đặt/đổi PIN bằng Master; tắt PIN cần xác nhận. Không tác động PIN FIDO.
- Mục Passkey: mở danh sách resident bằng PIN FIDO; chỉ xóa khi có cách đăng nhập dự phòng. Không phải mọi credential đều được liệt kê trong danh sách resident.
- Mục khởi động TFT: tiêu đề tối đa 18 ký tự, dòng phụ 20 ký tự, 12 phối màu hoặc màu tùy chọn RGB565, 6 biểu tượng hoặc ảnh logo chuyển 24×24. Tải cấu hình cũ trước khi lưu.

## 8. Bảo mật và dữ liệu

### Ba loại bí mật riêng biệt

| Bí mật | Vai trò |
|---|---|
| FIDO PIN | Bảo vệ thao tác xác thực/credential FIDO |
| PIN AutoType | 6 chữ số, tối đa 5 lần thử theo cơ chế lưu trữ; kết hợp vân tay |
| Master Password | 14–96 byte, để mở kho quản trị và quản lý PIN AutoType |

Không dùng chung ba bí mật. Nếu quên Master, Studio không có cơ chế khôi phục bí mật đã quên. Khi có lỗi khóa, dùng quy trình khôi phục hợp lệ và phương thức đăng nhập dự phòng.

### Phân vùng flash

| Partition | Offset | Kích thước |
|---|---|---:|
| nvs | 0x9000 | 24 KiB |
| phy_init | 0xF000 | 4 KiB |
| factory | 0x10000 | 3 MiB |
| pkvault | 0x310000 | 128 KiB |
| pkresident | 0x330000 | 256 KiB |

Đây là layout trong nguồn 3.3.0, không tự giả định layout firmware đang chạy đã khớp. Dữ liệu kho và resident được bảo vệ ở tầng ứng dụng theo thiết kế; ZW111 lưu mẫu trên cảm biến. Studio không xuất mật khẩu cũ để xem lại.

### Giới hạn bảo mật

- Bản thử nghiệm chưa có chứng nhận FIDO chính thức, chưa qua đánh giá bảo mật độc lập.
- Chưa bật Secure Boot/Flash Encryption trong cấu hình dự án này.
- UART ZW111 không xác thực mật mã; người tiếp cận phần cứng có khả năng giả mạo liên lạc.
- SHA-256 chứng chỉ dùng để pin chứng chỉ TLS, không phải chữ ký nhà phát hành firmware. Phải lấy từ gói tin cậy.
- Mật khẩu AP ngắn chỉ dành cho phiên cục bộ, không mở AP dài hạn.
- Sao lưu flash là dữ liệu nhạy cảm; mã hóa nơi lưu và không chia sẻ.
- Không sử dụng tài khoản quan trọng làm đối tượng thử nghiệm duy nhất.

## 9. Hiệu năng

| Tham số trong nguồn | Cấu hình |
|---|---:|
| CPU mục tiêu | 240 MHz |
| SPI TFT | 16 MHz, DMA |
| Payload full RGB565 | 40.960 byte |
| Khối DMA | 3.840 byte (15 hàng) |
| Splash | 5 giây |
| FPS mục tiêu | 30 FPS |
| RGB test | 250 ms/màu |
| CTAPHID khi hoạt động | Poll 2 ms |
| CTAPHID khi rảnh | Poll 10 ms |
| ZW111 | Poll 5 ms trong luồng AutoType; đọc tới 128 byte/lần |
| Thời gian nghỉ bổ sung HID giữa ký tự | 5 ms |
| Vault PBKDF2 | 180.000 vòng |
| FIDO KDF | 40.000 vòng |

Các giá trị là cấu hình hoặc mục tiêu, **không phải số đo FPS/độ trễ thực tế**. Không giảm số vòng KDF hoặc bỏ xác thực để tăng tốc. Khi đo, dùng log Owner verified, PIN unlock completed và FIDO post-touch processing; lấy trung vị 10 lượt thử trên cùng phần cứng và tài khoản thử.

## 10. Kiểm thử

| ID | Kiểm thử | Kết quả mong đợi |
|---|---|---|
| T01 | Khởi động | App version 3.3.0, CPU 240 MHz theo cấu hình, main menu |
| T02 | TFT | RGB test, chữ tiếng Việt rõ, splash, không lỗi SPI |
| T03 | UP/DOWN/OK | Điều hướng, xác nhận, quay lại đúng chức năng |
| T04 | ZW111 | Online; ngón chính đúng, ngón khác bị từ chối |
| T05 | FIDO đăng ký | WebAuthn.io báo thành công bằng tài khoản thử |
| T06 | FIDO xác thực | Cùng credential đăng nhập được; từ chối ngón sai |
| T07 | AutoType | PIN và vân tay; thử Notepad/tài khoản giả |
| T08 | Caps Lock | Xác nhận OFF trước khi gõ; hủy nếu không rõ |
| T09 | Auto Login | Enter cuối đúng chế độ; có thể hủy |
| T10 | Wi-Fi | AP xuất hiện, HTTPS, xác minh chứng chỉ |
| T11 | USB | Studio kết nối COM sau xác thực, không bật AP |
| T12 | TLS sai | Chứng chỉ SHA-256 không khớp phải bị từ chối |
| T13 | Kho tài khoản | Thêm/sửa/xóa mục thử, khóa và mở lại |
| T14 | Vân tay | Đặt tên, thử và đổi chính khi đã có phương án dự phòng |
| T15 | Passkey | Xem credential resident, không xóa mục thật |
| T16 | TFT custom | Tải/lưu cấu hình thử; reboot kiểm tra |
| T17 | Hết phiên | Khóa kho và đóng quản trị sau thời hạn |
| T18 | Mất cáp | Hủy thao tác; không tự gõ lại khi cắm |
| T19 | Backup | Sao lưu kiểm tra kích thước/checksum, lưu riêng |
| T20 | Reboot | Dữ liệu thử vẫn còn sau ngắt nguồn |

Báo cáo KIEM_THU_330.txt trong gói nguồn ghi nhận 15 nhóm native test PASS, gồm CTAP, PIN, NVS mock, frame CRC32 và các logic liên quan. Tài liệu cũng ghi **ESP-IDF build, WinForms compile và TLS UART vật lý chưa chạy** tại thời điểm tạo nguồn. Không đánh đồng native test với kiểm thử trên bo thật. Checklist trên là kế hoạch nghiệm thu, không phải kết quả đã PASS.

## 11. Xử lý sự cố

| Hiện tượng | Cách kiểm tra |
|---|---|
| TFT trắng hoặc version cũ | Kiểm tra app version qua UART, đầu dây GPIO8–12, log SPI; không xóa NVS |
| Nút không phản hồi | Kiểm tra GPIO4/5/6, GND, log pk_keys HIGH khi thả/LOW khi nhấn |
| ZW111 OFFLINE | Kiểm tra nguồn đúng biến thể, TX/RX chéo, GND, UART và log ZW111 |
| Không thấy COM | Chọn cổng UART CH343, thử cáp data, Device Manager, đóng chương trình giữ cổng |
| Native USB không có COM | Bình thường khi firmware hoạt động HID; không dùng để kết nối Studio UART |
| HTTPS ConnectFailure | Nếu chỉ cắm UART, dùng Kết nối USB; nếu dùng Wi-Fi, kiểm tra AP/TFT/chứng chỉ |
| Sai SHA-256 | Dùng fingerprint của đúng gói đã nạp; không bỏ xác minh |
| Kho bị khóa | Dùng Master đúng; tránh thử PIN nhiều lần, giữ cách đăng nhập dự phòng |
| Security key doesn't look familiar | Kiểm tra đúng tài khoản, cùng host/rp, credential đăng ký, cùng khóa; không reset tùy tiện |
| Lỗi tự gõ | Kiểm tra đúng chế độ, layout US, Caps Lock report, ô nhập và thời gian trang |
| Studio không mở | Giải nén toàn bộ, dùng OPEN_STUDIO.bat và kiểm tra lỗi csc; không vô hiệu bảo mật Windows |

## 12. Cấu trúc dự án

```text
PrivateKey_S3_3.3.0_Biometric/
├── README.md
├── BUILD_AND_FLASH.bat
├── KIEM_THU_330.txt
├── PIN_RESET_README.txt
├── firmware_source/
│   ├── CMakeLists.txt
│   ├── sdkconfig.defaults
│   ├── partitions.csv
│   ├── main/
│   │   ├── fido_usb_main.c       # USB và chọn chế độ
│   │   ├── fido_engine.c        # CTAP2
│   │   ├── fido_crypto.c
│   │   ├── fido_pin.c
│   │   ├── ctaphid.c
│   │   ├── zw_owner.c            # Sensor/chủ sở hữu
│   │   ├── zw_packet.c
│   │   ├── pk_ui.c              # TFT
│   │   ├── dash_hid.c           # AutoType
│   │   ├── dash_vault.c         # Kho tài khoản
│   │   ├── resident.c           # Credential resident
│   │   ├── dashboard.c          # API HTTPS
│   │   ├── dashboard.html
│   │   ├── wired_transport.c    # Bridge quản trị
│   │   ├── wired_frame.h        # Frame PK33
│   │   ├── startup_config.c
│   │   └── ...
│   └── tests/
└── windows/
    ├── FLASH_WINDOWS.bat
    ├── MONITOR.bat
    ├── flash_windows.py
    └── README_WINDOWS.txt
```

Notebook Colab và PrivateKey Studio được phát hành riêng, không bắt buộc chứa trong thư mục nguồn firmware. Xem giấy phép thư viện và font trong gói mã nguồn; README không tự cấp thêm quyền sử dụng phần mềm của bên thứ ba.

## 13. Định hướng phát triển

- PrivateKey Nano: XIAO ESP32-S3 và màn hình IPS nhỏ hơn, gọn dạng móc chìa khóa.
- USB composite FIDO HID + keyboard HID + CDC, nghiên cứu quản trị một cổng trên phần cứng mới.
- Đo và cải thiện tiêu thụ năng lượng, quản lý pin và chế độ ngủ.
- Nâng cấp bảo vệ vật lý, Secure Boot/Flash Encryption theo quy trình cấp khóa và phục hồi được kiểm chứng.
- Kiểm thử tương thích FIDO, tối ưu TFT và Studio; nghiên cứu chuyển dữ liệu an toàn giữa bo.

Các mục này là kế hoạch tương lai, **không phải chức năng đã có trong 3.3.0**.

---

Tài liệu biên soạn từ README, mã nguồn, cấu hình phân vùng và báo cáo kiểm thử trong gói PrivateKey S3 3.3.0 Secure Wired; phần Studio tham chiếu bản 3.0 Portable của dự án. Không chỉnh sửa firmware hoặc dữ liệu thiết bị.

