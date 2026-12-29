# PrivateKey S3 — 3.6.7 LAB

**Personal Security Key · FIDO2 / WebAuthn · Biometric Authentication · Password Vault · USB HID · BLE HID · ZW111 LED Profiles · Secure Wired Management**

PrivateKey S3 là khóa bảo mật cá nhân sử dụng ESP32-S3, cảm biến vân tay ZW111 và màn hình TFT. Thiết bị vừa làm khóa xác thực WebAuthn, vừa quản lý kho thông tin đăng nhập và tự động điền tên đăng nhập/mật khẩu qua USB HID hoặc BLE HID. Người dùng điều khiển trực tiếp bằng ba nút vật lý và quản trị bằng Dashboard Wi-Fi trên điện thoại hoặc PrivateKey Studio Portable trên máy tính.

| Thông tin | Phiên bản / cấu hình |
|---|---|
| Firmware | **3.6.7 LAB** |
| Ứng dụng PC | **PrivateKey Studio 3.2.4 Portable** |
| Dashboard | Wi-Fi HTTPS trực tiếp trên ESP32-S3 |
| Framework | ESP-IDF v5.5 |
| Vi điều khiển | ESP32-S3 DevKit, flash 16 MB, ví dụ N16R8 |
| Màn hình | ST7735 SPI 128 × 160, RGB565, 1,8 inch |
| Sinh trắc | ZW111 UART, mẫu vân tay chính |
| Nút vật lý | UP, DOWN, OK |
| Máy tính mục tiêu | Windows 11 x64; .NET Framework 4.5+ |
| Ngày cập nhật tài liệu | 29/12/2026 |
| Trạng thái | Thử nghiệm, chưa chứng nhận FIDO / chưa kiểm toán độc lập |

> **Đọc trước khi sử dụng:** Không dùng thiết bị thử nghiệm làm phương thức đăng nhập duy nhất cho tài khoản quan trọng. Luôn giữ phương thức phục hồi độc lập và ít nhất một bản sao lưu riêng tư. Bản nguồn 3.4.2 và Studio 3.1.2 chưa được xác nhận build và chạy trên phần cứng thật trong gói phát hành. Tài liệu này mô tả hành vi theo mã nguồn, không phải giấy chứng nhận an toàn hay kết quả nghiệm thu.

> **Phạm vi cập nhật:** README này giữ nguyên tài liệu kỹ thuật 3.4.2 / Studio 3.1.2 làm baseline và bổ sung thay đổi 3.6.7 LAB / Studio 3.2.4 theo lịch sử phát triển. Chưa đối chiếu trực tiếp ZIP mã nguồn mới nhất hoặc nghiệm thu trên bo thật. Các thông số, menu, giới hạn, tên tệp và quy trình cũ ở mục 1–24 chỉ là tham chiếu kế thừa, không phải xác nhận rằng chúng không thay đổi. Khi có khác biệt, ưu tiên mục 25–29 và kiểm tra gói phát hành thực tế.

## Mục lục

- [1. Tổng quan chức năng](#1-tổng-quan-chức-năng)
- [2. Điểm mới và tương thích phiên bản](#2-điểm-mới-và-tương-thích-phiên-bản)
- [3. Phần cứng và sơ đồ kết nối](#3-phần-cứng-và-sơ-đồ-kết-nối)
- [4. Hai cổng USB](#4-hai-cổng-usb)
- [5. Biên dịch bằng Google Colab](#5-biên-dịch-bằng-google-colab)
- [6. Sao lưu và nạp firmware Windows](#6-sao-lưu-và-nạp-firmware-windows)
- [7. Khởi tạo và điều hướng TFT](#7-khởi-tạo-và-điều-hướng-tft)
- [8. Security Key và Passkey](#8-security-key-và-passkey)
- [9. AutoType và Auto Login](#9-autotype-và-auto-login)
- [10. Dashboard Wi-Fi](#10-dashboard-wi-fi)
- [11. PrivateKey Studio Portable](#11-privatekey-studio-portable)
- [12. Truy cập nhanh và 13 phím tắt](#12-truy-cập-nhanh-và-13-phím-tắt)
- [13. Tài khoản yêu thích và chế độ nhập riêng](#13-tài-khoản-yêu-thích-và-chế-độ-nhập-riêng)
- [14. Quản lý kho và tài khoản](#14-quản-lý-kho-và-tài-khoản)
- [15. Quản lý vân tay và PIN](#15-quản-lý-vân-tay-và-pin)
- [16. Quản lý Passkey resident](#16-quản-lý-passkey-resident)
- [17. Tùy chỉnh màn hình khởi động](#17-tùy-chỉnh-màn-hình-khởi-động)
- [18. Khôi phục và bảo vệ dữ liệu](#18-khôi-phục-và-bảo-vệ-dữ-liệu)
- [19. Kiến trúc và bảo mật](#19-kiến-trúc-và-bảo-mật)
- [20. Hiệu năng](#20-hiệu-năng)
- [21. Kế hoạch kiểm thử](#21-kế-hoạch-kiểm-thử)
- [22. Xử lý sự cố](#22-xử-lý-sự-cố)
- [23. Cấu trúc dự án và tài liệu đối chiếu](#23-cấu-trúc-dự-án-và-tài-liệu-đối-chiếu)
- [24. Giới hạn và định hướng](#24-giới-hạn-và-định-hướng)

- [25. Cập nhật 3.6.7 LAB](#25-cập-nhật-367-lab)
- [26. USB HID và BLE HID](#26-usb-hid-và-ble-hid)
- [27. Cấu hình LED ZW111](#27-cấu-hình-led-zw111)
- [28. Nâng cấp firmware và Studio](#28-nâng-cấp-firmware-và-studio)
- [29. Kiểm thử bổ sung](#29-kiểm-thử-bổ-sung)

## 1. Tổng quan chức năng

| Nhóm | Khả năng kế thừa từ 3.4.2 |
|---|---|
| Security Key | USB HID FIDO2/CTAP2, ES256, PIN FIDO và xác thực chủ bằng ZW111 |
| Passkey | Credential resident/discoverable tối đa 128 slot; không phải mọi credential đều hiện trong kho resident |
| AutoType | Chọn tài khoản trên TFT, sau xác thực mới gửi USB keyboard HID |
| Auto Login | Username → Enter → đợi → password → Enter cuối có thể hủy |
| Caps Lock | Đọc LED report từ host, tự tắt nếu biết đang bật, chỉ gõ khi xác nhận OFF |
| Kho | Tối đa 16 tài khoản; thêm/sửa/xóa, tìm kiếm, khóa/mở kho |
| Vân tay | Tối đa 10 mẫu có tên trong registry; thêm, đổi tên, kiểm tra, chọn mẫu chính |
| PIN AutoType | 6 chữ số, 5 lượt thử; kết hợp vân tay chủ |
| TFT | Giao diện tiếng Việt, 3 màu kiểm tra, splash 5 giây, logo và phối màu tùy chọn |
| Wi-Fi | AP cục bộ WPA2, HTTPS, tối đa 3 máy khách, mật khẩu ngẫu nhiên 8 số từng phiên |
| USB quản trị | TLS 1.2 qua UART0/CH343, frame PK33, dùng chung API với Wi-Fi |
| Phím tắt | 13 gesture tại menu chính, hỗ trợ nhấn 2/3 lần, giữ và tổ hợp 2/3 nút |
| Favorite | Chọn 1 tài khoản yêu thích để giảm bước điều hướng, không giảm bước xác thực |
| Studio | 9 trang, sáng/tối, chạy portable, quản trị cả USB/COM và Wi-Fi |
| Bảo trì | Monitor UART 115200, mở công cụ backup/nạp từ Studio, đổi PIN AutoType khi có Master |

### Luồng sử dụng hằng ngày

```mermaid
flowchart TD
    A[Khởi động] --> B[Menu chính TFT]
    B --> C[Security Key]
    B --> D[AutoType / Favorite]
    B --> E[Quản lý Wi-Fi]
    B --> F[Quản lý USB]
    B --> G[Owner Setup]
    C --> H[PIN FIDO + vân tay theo yêu cầu]
    D --> I[PIN 6 số + vân tay + xác nhận vật lý]
    E --> J[Vân tay chính + HTTPS + Master]
    F --> K[Vân tay chính + TLS UART + Master]
    H --> B
    I --> B
    J --> B
    K --> B
    G --> B
```

Security Key và AutoType là hai chức năng khác nhau. Passkey không tự điền mật khẩu; AutoType không phải Passkey, không chống được website giả mạo bằng việc kiểm tra RP ID như WebAuthn.

## 2. Điểm mới và tương thích phiên bản

| Bản | Nội dung chính |
|---|---|
| 3.3.0 | Quản trị USB/COM an toàn song song Wi-Fi, giữ menu truyền thống |
| 3.4.0 | Quick Access, favorite, cấu hình cách nhập từng tài khoản |
| 3.4.1 | Quay lại điều hướng cổ điển; phím tắt dùng gesture thay nhấn đơn |
| **3.4.2** | 13 gesture; nhấn ba lần, giữ OK và tổ hợp ba nút; schema 3 |
| **Studio 3.1.2** | Giao diện 13 gesture, tải danh sách favorite thật từ vault, đọc phiên bản firmware qua API |

- Bản 3.4.2 luôn khởi động vào menu chính. Không dùng các phím nhấn đơn làm shortcut và không tự chạy AutoType lúc bật nguồn.
- Cấu hình cũ 5/9 phím được chuyển sang schema 3 khi đọc/lưu, giữ các giá trị gán hợp lệ cũ và favorite/mode; các gesture bổ sung mặc định tắt. Với bản nâng cấp, bảng mặc định bên dưới có thể khác cấu hình hiện tại.
- Studio 3.1.2 yêu cầu mảng 13 gesture và 16 mode. Firmware 3.4.2 từ chối ghi mảng 5/9 phần tử của client cũ. Không hạ phiên bản rồi chỉnh kho nếu chưa kiểm tra lại cấu hình.
- **Biết trước một sai khác nhãn:** dashboard.html còn ghi “3.4.0 · Wi-Fi” ở header. API /api/status trả firmware 3.4.2 và quick_keys 13; xác minh bằng Studio và log khởi động, không dựa riêng vào header web.
- Studio có 9 trang; tài liệu TXT kế thừa nói 8 trang là mô tả cũ trước khi thêm Truy cập nhanh.

## 3. Phần cứng và sơ đồ kết nối

| Linh kiện | Số lượng | Ghi chú |
|---|---:|---|
| ESP32-S3 DevKit 16 MB | 1 | Cổng Native USB và UART (CH343/CH910 tùy bo) |
| ST7735 1,8 inch SPI | 1 | 128 × 160, không cảm ứng, profile BLACKTAB |
| ZW111 | 1 | UART TTL 3,3 V, mặc định 57600 |
| Nút nhấn | 3 | Nối GND, active-low |
| Cáp USB data | 1–2 | Phân biệt với cáp chỉ sạc |

### TFT

| TFT | ESP32-S3 | Chức năng |
|---|---|---|
| SCL/SCK | GPIO12 | SPI clock |
| SDA/MOSI | GPIO11 | SPI data |
| CS | GPIO10 | Chip select |
| DC/A0 | GPIO9 | Command/Data |
| RST/RES | GPIO8 | Reset |
| VCC | 3V3 | Nếu module hỗ trợ 3,3 V |
| GND | GND | Mass |
| BL/LED | Theo module | Chỉ nối 3V3 nếu có giới hạn dòng phù hợp |

### ZW111

| Chân theo sơ đồ BioKey Mini 1.2.0 | ESP32-S3 |
|---|---|
| 1 — V_SENSOR | 3V3 |
| 2 — TOUCH_OUT | GPIO40 |
| 3 — VCC | 3V3 |
| 4 — TX | GPIO42 (RX ESP32) |
| 5 — RX | GPIO41 (TX ESP32) |
| 6 — GND | GND |

Đối chiếu pinout của đúng module trước khi cấp điện, không dựa vào màu dây. UART1 GPIO41/42 được xác nhận trong chương trình; sơ đồ nguồn/touch kế thừa dự án trước. TOUCH_OUT không thay thế thao tác đối chiếu mẫu vân tay.

### Nút

| Nút | Tín hiệu | Chân thứ hai |
|---|---|---|
| UP | GPIO4 | GND |
| DOWN | GPIO5 | GND |
| OK | GPIO6 | GND |

Pull-up nội: thả = 1, nhấn = 0. Không cấp 5 V vào GPIO.

```mermaid
flowchart LR
    PC[Studio trên máy tính] <-->|COM UART0 / TLS| S3[ESP32-S3]
    Host[Máy tính đăng nhập] <-->|Native USB HID| S3
    Phone[Điện thoại hoặc PC] <-->|Wi-Fi AP HTTPS| S3
    S3 -->|SPI 8–12| LCD[TFT ST7735]
    S3 <-->|UART1 GPIO41/42| Bio[ZW111]
    Keys[UP / DOWN / OK] -->|GPIO4/5/6| S3
```

**Nguồn và phiên bản mini:** dùng USB khi kiểm thử. Chưa có quản lý pin, phần trăm pin hay sạc riêng trong firmware. Không nối pin LiPo 603450 hoặc mạch sạc song song nguồn USB khi chưa xác minh sơ đồ bảo vệ, power path và điện áp. Không nạp nguyên bản cho XIAO ESP32-S3, TFT ST7789 1,14 inch hoặc cảm biến khác mà chưa chỉnh driver, GPIO và phân vùng.

## 4. Hai cổng USB

| Mục đích | Native USB | COM/UART |
|---|---|---|
| FIDO / WebAuthn | Có | Không |
| Keyboard AutoType | Có | Không |
| Studio quản trị có dây | Không | Có |
| Nạp firmware thông thường | Không ưu tiên | Có |
| Đọc log 115200 | Không phải cổng HID | Có |
| Cấp nguồn | Theo bo | Theo bo |

Native USB dùng GPIO19 (D−), GPIO20 (D+). Khi firmware đang chạy HID, Windows không nhất thiết tạo COM cho cổng Native USB — đây không phải dấu hiệu lỗi. Cổng CH343 COM4 đã xuất hiện trong log trước đây, nhưng số COM có thể đổi. Không mở Monitor và Studio USB trên cùng một COM.

## 5. Biên dịch bằng Google Colab

### Tệp cần có

| Tệp | Vai trò |
|---|---|
| PrivateKey_S3_3.4.2_Multi_Gestures_Source.zip | Full source để nghiên cứu/chỉnh sửa |
| PrivateKey_S3_3.4.2_Multi_Gestures_Colab.ipynb | Notebook có nguồn nhúng sẵn; build tự động |
| PrivateKey_Studio_3.1.2_Multi_Gestures_Portable.zip | Mã nguồn và BAT tạo EXE trên Windows |
| PrivateKey_S3_3.4.2_Biometric_Flash_Windows.zip | Gói kết quả chỉ xuất hiện sau build thành công |

### Các bước

1. Mở [Google Colab](https://colab.research.google.com/), tải notebook 3.4.2 lên.
2. Dùng runtime CPU, chưa cần GPU. Chạy ô code đầu tiên bằng nút ▶.
3. Notebook kiểm tra SHA-256 nguồn nhúng, giải nén, cài/tận dụng ESP-IDF 5.5, build ESP32-S3 và kiểm tra cấu hình.
4. Chờ hoàn tất. Các mốc `[100/1112]`, tải toolchain, “All done” hay “ESP-IDF v5.5” chưa chứng minh có firmware. Chỉ tiếp tục khi build thành công, ZIP kiểm tra hợp lệ và có thông báo “ĐÃ TẠO BỘ NẠP WINDOWS”.
5. Tải ZIP kết quả. Nếu tự tải báo Failed to fetch, chạy ô thứ hai “Tải lại hoặc xem 25 dòng cuối khi chưa có ZIP”, hoặc mở Files trong Colab và tải tệp `/content/PrivateKey_S3_3.4.2_Biometric_Flash_Windows.zip` khi tệp tồn tại.
6. Kiểm tra đủ BIN, manifest, checksum, flasher_args, BAT và dashboard_fingerprint.txt. Giữ gói này riêng tư; mỗi build có thể tạo chứng chỉ TLS khác.

Nếu runtime ngắt, tệp /content có thể mất. Không dùng BIN bản cũ đổi tên. Không tìm tệp ở thư mục build của bản 2.x. Khi cần kiểm tra tiến trình, chạy ô chẩn đoán của notebook; log build nằm tại /content/privatekey_s3_210/build_342.log, log cài đặt install_342.log.

### Biên dịch thủ công (tùy chọn dành cho lập trình viên)

Giải nén source, mở môi trường ESP-IDF 5.5 đã kích hoạt, vào firmware_source và build:

```bash
idf.py set-target esp32s3
idf.py build
```

Giữ cấu hình SDK và dependencies.lock đi kèm. Khuyến nghị dùng notebook vì nó đóng gói, xác minh BIN và thông tin TLS; chỉnh sdkconfig hoặc phân vùng phải kiểm tra tương thích trước khi nạp. Không chạy lệnh nạp thô lên thiết bị đang lưu dữ liệu quan trọng khi chưa sao lưu.

## 6. Sao lưu và nạp firmware Windows

### Trước khi nạp

- Đảm bảo nguồn ổn định, loại bo flash 16 MB đúng, cáp data cắm cổng UART.
- Giữ Master, PIN cũ, phương thức đăng nhập dự phòng (không lưu mã bí mật chung với backup).
- Đóng Studio, Serial Monitor, cửa sổ quản lý Security Key. Không giữ nút UP+OK lúc reset bình thường.
- Giải nén toàn bộ gói Flash_Windows, không dùng trực tiếp source ZIP. Python 3.9+; internet lần đầu để cài esptool 4.x.

### Thực hiện

1. Chạy `FLASH_WINDOWS.bat`.
2. Chọn số thứ tự hoặc tên COM hợp lệ (ví dụ COM4).
3. Chọn chế độ phù hợp:

| Số | Hành vi thật trong flash_windows.py |
|---:|---|
| 1 | Backup nhanh 416 KiB, xác minh layout/app cũ trước; chỉ ghi application tại 0x10000 |
| 2 | Backup full 16 MB, rồi ghi bootloader, partition table, app |
| 3 | Chỉ backup full 16 MB |
| 4 | Chỉ backup nhanh 416 KiB |

4. Lần đầu ưu tiên có ít nhất một backup **full**. Với thiết bị 3.3/3.4 có layout khớp, dùng 1 cho nâng cấp thường ngày.
5. Nếu công cụ yêu cầu xác nhận, nhập `NAP`. Không rút cáp trong quá trình ghi. Baud mặc định 921600; nếu lỗi giảm 460800 hoặc 115200.
6. Nếu không vào bootloader, giữ BOOT, nhấn/nhả RESET, thả BOOT, thử lại (chỉ phục vụ nạp).
7. Sau nạp, RESET nếu cần, mở `MONITOR.bat`: xác minh `Project name: privatekey_s3`, `App version: 3.4.2`, CPU và log TFT. Sau đó đóng Monitor.
8. Chọn đúng file dashboard_fingerprint.txt của gói vừa nạp trong Studio, thay file cũ nếu chứng chỉ thay đổi.

Công cụ không gọi erase_flash hoặc --force. Chế độ 2 vẫn ghi lại bảng phân vùng; không mặc nhiên bảo toàn dữ liệu nếu layout cũ khác. Backup nhanh chỉ là một số vùng dữ liệu, không phải ảnh full có thể boot. Nếu bố cục không khớp, dừng để lập phương án di trú. Không ghi đè hoặc tự phục hồi dữ liệu từ bo khác.

## 7. Khởi tạo và điều hướng TFT

### Menu bình thường

| Điều khiển | Hành động |
|---|---|
| UP một lần | Di chuyển lên |
| DOWN một lần | Di chuyển xuống |
| OK một lần | Vào chức năng đang chọn |
| Nhấn 2–3 lần, giữ, tổ hợp | Phím tắt chỉ ở menu chính (xem mục 12) |

Các mục: Security Key, AutoType, Quản lý Wi-Fi, Quản lý USB, Owner Setup. Chức năng con dùng thao tác riêng, không kích hoạt gesture menu chính. Không cần BOOT để chuyển chế độ. Đợi TFT hiển thị yêu cầu trở về rồi nhấn OK nếu cần.

### Thiết lập lần đầu

- Chỉ chọn Owner Setup nếu chưa có chủ sở hữu.
- OK vào bước xác nhận, giữ OK theo TFT; UP/DOWN để quay lại.
- Làm theo các lần đặt/ngấc tay để đăng ký mẫu chính.
- Nếu đã có Owner và vân tay hoạt động, **bỏ qua bước này**. Không đăng ký chủ mới chỉ vì cập nhật firmware. Nếu dữ liệu owner thiếu mà cảm biến còn mẫu, dừng kiểm tra backup thay vì xóa mẫu.
- Quản lý Wi-Fi hoặc USB → quét vân tay chính → tạo kho nếu thực sự chưa có kho → đặt Master → thêm tài khoản thử → nếu dùng AutoType, đặt PIN 6 số.
- FIDO PIN được đặt riêng khi trình duyệt/Windows yêu cầu.

## 8. Security Key và Passkey

### Cách dùng

1. Cắm cổng Native USB và chọn Security Key trên TFT (OK ở menu, hoặc phím tắt mặc định UP × 2).
2. Chờ READY / WAIT FOR REQUEST. Đây là trạng thái chờ host gửi yêu cầu FIDO, **không có nghĩa là đã đăng nhập**.
3. Dùng trình duyệt/ứng dụng có hỗ trợ khóa bảo mật ngoài. Chọn USB Security Key, không chọn vân tay tích hợp laptop hoặc passkey điện thoại nếu muốn kiểm thử ESP32.
4. Nhập PIN FIDO chính xác khi host yêu cầu, rồi quét vân tay chính theo TFT. Không gõ mã PIN thật vào trang web văn bản thông thường.
5. Sau khi kết thúc giao dịch, giữ OK khoảng 1,5 giây rồi nhả để về menu. Không cố thoát giữa giao dịch đang xử lý.

### Kiểm thử WebAuthn.io

Vào https://webauthn.io/ với tên thử mới (ví dụ PK342_Test_A, không phải tài khoản thật).

| Advanced Settings | Đăng ký thử ban đầu |
|---|---|
| Attachment | Cross-Platform |
| User Verification | Required (để kiểm tra PIN/UV) |
| Discoverable Credential | Discouraged trước, Required ở bài riêng |
| Attestation | None |
| Supported Public Key Algorithms | Chỉ ES256 |
| Registration Hints | Security Key |
| Authentication User Verification | Required |
| Authentication Hints | Security Key |

Bấm Register, chọn khóa USB, làm theo PIN và yêu cầu vân tay. Khi báo Success, giữ nguyên tên thử, bấm Authenticate và làm theo yêu cầu. Kết quả mong đợi “You're logged in!”. Thử thêm xác thực từ ngón chưa đăng ký và phải bị từ chối; không cố tình thử sai PIN nhiều lần. Sau đó mới thử Discoverable Credential = Required bằng tên thử khác và kiểm tra kho resident.

### PIN FIDO và Windows 11

Windows Settings → Accounts → Sign-in options → Security key → Manage để xem/đổi PIN nếu host hỗ trợ. PIN mới theo firmware tối thiểu 12 ký tự Unicode, tối đa 63 byte UTF-8; PIN cũ đã lưu không tự đổi. Không nhầm PIN Windows Hello với PIN thiết bị. Chức năng Reset Security Key của Windows không được đảm bảo hỗ trợ (firmware không triển khai authenticatorReset); không sử dụng reset để sửa lỗi liên kết credential.

### Dùng với dịch vụ thực tế

WebAuthn.io là môi trường thử nghiệm; các dịch vụ như Google, Microsoft, GitHub có thể có lựa chọn khóa bảo mật/passkey tùy tài khoản/chính sách. Không cam kết mọi dịch vụ chấp nhận firmware tự phát triển. Kiểm tra mục Security / 2FA / Passkeys của chính tài khoản, đăng ký bằng khóa ngoài nếu có, giữ phương thức cũ, thử đăng nhập ở phiên riêng rồi mới đánh giá. Không xóa phương thức khôi phục.

## 9. AutoType và Auto Login

Trong baseline 3.4.2, AutoType cần Native USB; từ dòng 3.6.x có thêm BLE HID độc lập (mục 26). Dashboard/Studio chỉ quản lý mục lưu và tùy chọn, **không có lệnh từ xa để tự gõ mật khẩu**.

### Nhập PIN bằng ba nút

| Thao tác | Trong màn PIN AutoType |
|---|---|
| UP | Tăng chữ số 0–9 (vòng) |
| DOWN | Giảm chữ số |
| OK | Chốt mỗi chữ số |
| Giữ UP | Xóa chữ số vừa nhập |
| Giữ DOWN | Hủy và quay ra |
| Giữ OK sau đủ 6 số | Gửi PIN để xác thực |

TFT chỉ hiện chữ số đang chọn và số lượng chữ số đã nhập. Sau đủ PIN, quét vân tay chính. Firmware đối chiếu vân tay trước khi tiêu lượt thử PIN/mở vault. PIN sai có ngân sách 5 lần được lưu; không thử liên tục.

### Quy trình tự gõ

1. Chọn AutoType tại menu, nhập PIN 6 số và quét vân tay chính.
2. UP/DOWN chọn mục tài khoản, OK để chọn.
3. Nếu chế độ từng tài khoản đặt Chọn trên TFT, chọn một trong năm mode dưới đây. Nếu đã gán preset, bỏ qua menu mode và chuyển đến xác nhận.
4. Chuẩn bị đúng ứng dụng/website và đưa con trỏ vào đúng trường (ví dụ ô username).
5. Khi TFT yêu cầu, **giữ OK rồi nhả**, quét lại vân tay chính. Chờ thiết bị kiểm tra Caps Lock và khoảng đếm ngược trước khi gõ. Không đổi focus trong lúc gửi HID.
6. Nếu thấy hoàn thành, kiểm tra nội dung trên máy tính. Trong luồng thường, OK sau màn kết quả trở về danh sách; giữ OK ở màn mode để quay về tài khoản, giữ OK ở danh sách để thoát. Nếu timeout/hủy làm theo TFT để trở về menu.

| Mode | Hành vi |
|---|---|
| USER ENTER PASS | Username → Enter → 2,5 giây → password. Không Enter cuối. |
| AUTO LOGIN | Username → Enter → 2,5 giây → password → 1 giây → Enter cuối |
| USERNAME ONLY | Chỉ username |
| PASSWORD ONLY | Chỉ password |
| ENTER + OK PASS | Username → Enter → đợi nhấn OK mới gõ password; không Enter cuối |
| BACK | Quay về danh sách |

Điều kiện thời gian chờ sẽ khác nhau tùy host/trang web; mode ENTER + OK PASS là lựa chọn an toàn hơn khi website tải không đều.

### Caps Lock Guard

- Nếu host báo Caps Lock ON thì firmware gửi phím Caps Lock để chuyển sang OFF, chờ LED report xác nhận.
- Nếu chưa có LED report, TFT yêu cầu thao tác Caps Lock trên PC; nhấn trên **bàn phím máy tính** một lần để host gửi trạng thái.
- Không xác nhận được OFF trong thời hạn, hoặc host đổi trạng thái giữa chừng: hủy, không đoán mù.
- Dùng layout US keyboard (ENG US); chỉ US ASCII in được hỗ trợ, font tiếng Việt trên TFT không đồng nghĩa với hỗ trợ gõ Unicode.
- Nhấn nút hoặc rút cáp trong giai đoạn gửi/countdown để hủy theo TFT. Những ký tự đã gửi không tự xóa. Nếu lỡ điền sai nơi, xóa thủ công và đổi mật khẩu nếu bị lộ.
- HID không biết URL, không nhận diện ô password và không xác minh đăng nhập thành công. Chỉ thử với dữ liệu giả trong Notepad trước; không dùng mật khẩu thật để thử.

## 10. Dashboard Wi-Fi

1. TFT → Quản lý Wi-Fi → quét vân tay chính.
2. Khi AP hiện, mở Wi-Fi trên điện thoại hoặc PC và chọn **PrivateKey-S3**.
3. Nhập mật khẩu 8 chữ số ngẫu nhiên trên TFT của phiên này. Không tìm mật khẩu cố định.
4. Nếu điện thoại báo không có Internet, chọn giữ kết nối mạng cục bộ nếu hệ điều hành cho phép.
5. Mở **https://192.168.4.1**. Dashboard nằm trên ESP32, không cần server Internet, không sử dụng HTTP thay HTTPS.
6. Xác minh chứng chỉ tự ký với dấu SHA-256 của đúng gói nạp. Nếu trình duyệt/điện thoại không hỗ trợ kiểm tra tin cậy độc lập, **không nhập Master hoặc tài khoản thật**; dùng Studio có pin chứng chỉ. Không bỏ qua cảnh báo bằng cách tắt kiểm tra TLS.
7. Nhập Master hiện tại → mở kho. Nếu thiết bị xác nhận chưa có kho và đây là thiết bị mới, thiết lập Master bằng form tạo kho rồi xác nhận.
8. Quản lý account, PIN, vân tay, Passkey, 13 phím tắt và splash.
9. Bấm Đăng xuất rồi giữ UP hoặc OK theo TFT để đóng quản trị; nhấn OK ở màn kết thúc để về menu.

### Nhiều thiết bị

AP chỉ hỗ trợ tối đa 3 client, 3 token phiên; WPA2-PSK, PMF required, thời hạn toàn phiên 300 giây (5 phút). Thông tin client điều khiển trên TFT. Trong màn AP đang hoạt động, nhấn OK để mở danh sách client. UP/DOWN chọn MAC, OK mở xác nhận, giữ OK trong thời hạn để ngắt/chặn máy đó. Giữ OK tại danh sách để back về màn AP. Khi chặn, firmware thu hồi phiên quản trị hiện có để bảo vệ kho; các máy còn lại có thể phải mở kho lại. Không nhầm với gesture OK × 2 ở menu chính. Chặn theo MAC chỉ có hiệu lực phiên hiện tại và mang tính best effort; khi phiên mới danh sách chặn được xóa. Không phải hệ thống phân quyền nhiều người dùng. Thay đổi đồng thời có thể gây xung đột revision; tải lại danh sách trước khi lưu.

## 11. PrivateKey Studio Portable

### Cài/chạy trên ổ cứng di động

1. Giải nén toàn bộ PrivateKey_Studio_3.1.2_Multi_Gestures_Portable.zip vào thư mục MỚI trên USB/ổ cứng (ví dụ E:\PrivateKeyStudio_3.1.2). Không chép đè lên Studio 3.1.
2. Đóng ứng dụng cũ. Chạy **BUILD_AND_OPEN.bat** lần đầu (hoặc OPEN_STUDIO.bat sẽ gọi build nếu thiếu EXE).
3. BAT sử dụng csc.exe .NET Framework Windows (ưu tiên Framework64, dự phòng Framework32), biên dịch WinForms AnyCPU với manifest và UTF-8. Không cần ESP-IDF/Python/PowerShell cho Studio.
4. Khi thành công, có **PrivateKeyStudio_3.1.2.exe**. Mở trực tiếp EXE ở những lần sau, hoặc OPEN_STUDIO.bat.
5. Có thể chép EXE sang máy Windows tương thích .NET Framework 4.5+; nên giữ bộ nguồn cùng BAT để có thể build lại. Cần driver USB-UART phù hợp nếu dùng COM, và Python/esptool riêng nếu gọi bộ nạp.
6. Kiểm tra title “PrivateKey Studio 3.1.2 • Portable”. Gói này không chứa EXE dựng sẵn. Không vô hiệu hóa bảo mật Windows hoặc cần administrator để mở Studio bình thường.

Giao diện Fluent sáng/tối, Segoe UI, system DPI aware; không phải bản sao giao diện Windows. DPI 125/150% cần kiểm thử thực tế. Gói mới không có XEM_TRUOC_GIAO_DIEN.html như dòng hướng dẫn kế thừa cũ.

### Quản trị bằng USB/COM — không cần Wi-Fi

1. Cắm USB-UART (CH343), đóng mọi Monitor.
2. Trên TFT, chọn Quản lý USB → xác thực vân tay chính. Chờ màn báo COM 115200.
3. Studio → Kết nối → Chọn tệp dashboard_fingerprint.txt đúng gói flash.
4. Quét COM → chọn CH343 (ví dụ COM4) → **Kết nối USB**. Không bấm Kết nối Wi-Fi.
5. Chờ xác minh TLS thành công, xem trạng thái USB/COM và firmware 3.4.2.
6. Nhập Master hiện tại → Mở kho. Không chọn Khởi tạo kho trống nếu đã có dữ liệu.
7. Sử dụng các tab quản trị.
8. Khi xong, Khóa kho → Ngắt USB → giữ UP (hoặc OK) trên TFT để đóng chế độ quản trị; OK ở màn kết thúc. Nếu mất cáp, khóa trực tiếp trên TFT.

### Quản trị bằng Wi-Fi từ Studio

1. TFT → Quản lý Wi-Fi → vân tay chính.
2. Máy tính kết nối AP PrivateKey-S3 theo mật khẩu đang hiện.
3. Studio → Kết nối → chọn fingerprint TLS → Kết nối Wi-Fi.
4. Mở kho bằng Master. Sử dụng các chức năng quản trị như USB.
5. Khóa kho trước khi chuyển loại kết nối; đóng chế độ trên TFT khi xong.

### Các trang trong ứng dụng

| Trang | Cách sử dụng |
|---|---|
| Tổng quan | Xem phương thức kết nối đã xác minh, trạng thái kho, số mục đã tải |
| Kết nối | Chọn chứng chỉ, USB/COM/Wi-Fi, Master, mở/khóa kho, tạo kho khi chưa có |
| Tài khoản | Làm mới, tìm theo tên/site/username, thêm/sửa/xóa |
| Vân tay & PIN | Danh sách mẫu chính/phụ, thêm/test/đổi tên/đặt chính; xem/đặt/tắt PIN AutoType |
| Passkey | Mở bằng PIN FIDO, phân trang, xóa resident, mở Windows settings/WebAuthn.io |
| Khởi động TFT | Tải cấu hình, xem trước, chỉnh màu, title/logo, lưu |
| USB / COM | Monitor UART 115200 chỉ đọc, log, Device Manager |
| Khôi phục | Hướng dẫn lỗi, mở FLASH_WINDOWS.bat của gói build, đổi PIN AutoType bằng Master |
| Truy cập nhanh | Cấu hình 13 phím tắt, favorite, mode từng account |

### So sánh Dashboard và Studio

| Tính năng | Wi-Fi web | Studio Wi-Fi | Studio USB |
|---|---:|---:|---:|
| Thêm/sửa/xóa account | Có | Có | Có |
| Quản lý vân tay/PIN | Có | Có | Có |
| Passkey resident | Có | Có | Có |
| Logo/màu TFT | Có | Có | Có |
| 13 gesture/favorite | Có | Có | Có |
| Monitor UART | Không | Tab COM riêng | Tab COM riêng, cần đóng USB quản trị |
| Gọi bộ nạp Windows | Không | Có | Có, ngắt quản trị trước |
| Quản lý máy khách AP | TFT | TFT | Không có AP |
| Gửi phím HID từ Dashboard | Không | Không | Không |

Studio không chủ động lưu PIN, Master, mật khẩu tài khoản hoặc token xuống đĩa; không tự kết nối hay tự nạp. Dữ liệu hiện trong RAM và clipboard/log vẫn có rủi ro nếu máy tính không tin cậy. Không xem nhãn “Kho đã mở” là bằng chứng mới nếu kết nối đã mất.

## 12. Truy cập nhanh và 13 phím tắt

### Nguyên tắc

Giữ điều hướng giống v3.3: mỗi lần nhấn ngắn UP/DOWN để di chuyển, OK để mở. Shortcut chỉ nhận ở menu chính; không hoạt động tại PIN, owner confirmation, FIDO, AutoType hoặc các màn con.

| Nhóm | Thao tác | Mặc định mới |
|---|---|---|
| Nhấn đúp | UP × 2 | Security Key |
| Nhấn đúp | DOWN × 2 | AutoType |
| Nhấn đúp | OK × 2 | Tài khoản yêu thích |
| Nhấn ba | UP × 3 | Không dùng |
| Nhấn ba | DOWN × 3 | Không dùng |
| Nhấn ba | OK × 3 | Không dùng |
| Nhấn giữ | Giữ UP | Quản lý Wi-Fi |
| Nhấn giữ | Giữ DOWN | Quản lý USB/COM |
| Nhấn giữ | Giữ OK | Không dùng |
| Tổ hợp | UP + DOWN | Không dùng |
| Tổ hợp | UP + OK | Không dùng |
| Tổ hợp | DOWN + OK | Không dùng |
| Tổ hợp | UP + DOWN + OK | Không dùng |

### Cách nhấn

- Đúp/ba lần: nhấn và nhả cùng một nút nhanh; mỗi khoảng giữa hai lần tối đa 280 ms. Nếu có gán nhấn ba, nhận nhấn đúp có thể chờ thêm tới 280 ms.
- Nhấn đơn có thể trễ tối đa 280 ms nếu nút đó đã gán đúp/ba; nếu không, xử lý ngay sau khi nhả ổn định.
- Giữ: khoảng 1,5 giây rồi nhả. Không cần giữ 5 giây khi điều hướng thường.
- Tổ hợp: 2/3 nút phải có khoảng cùng giữ ổn định tối thiểu 20 ms; nhả toàn bộ. Các cặp bấm chồng tuần tự không tạo thành tổ hợp ba.
- Nếu chỉ gán nhấn ba và tắt nhấn đúp, nhấn đúp được nhận nhưng không làm gì; nếu chưa gán tổ hợp thì không kích hoạt chức năng.
- UP+OK khi **khởi động/reset** là tổ hợp recovery đặc biệt, không phải phím tắt thường; tránh nhấn trong lúc bật nguồn.

### Gán trên Studio

1. Quản lý USB hoặc Wi-Fi → xác minh chứng chỉ → mở kho.
2. Vào Truy cập nhanh → **Tải cấu hình**.
3. Chọn hành động ở từng hàng: Ở lại menu, Security Key, AutoType, Tài khoản yêu thích, Quản lý Wi-Fi, Quản lý USB/COM, Không dùng.
4. Bấm **Lưu phím tắt** → xác nhận.
5. Tải lại/kiểm tra giá trị. Khóa kho, ngắt/thoát quản trị về menu chính.
6. Thử một gesture tại một thời điểm. Lưu vào NVS, kiểm tra lại sau reset.

### Gán trên Dashboard Wi-Fi

Mở kho → Truy cập nhanh • 13 thao tác → tải cấu hình → chỉnh dropdown từng gesture → lưu → đăng xuất và thoát AP về menu. Hai giao diện dùng chung cấu hình; không phải hai profile riêng.

### Profile gợi ý (không phải mặc định đã nạp)

| Gesture | Gán đề xuất |
|---|---|
| UP × 2 | Security Key |
| DOWN × 2 | AutoType |
| OK × 2 | Tài khoản yêu thích |
| Giữ UP / DOWN | Wi-Fi / USB quản trị |
| UP × 3, DOWN × 3, OK × 3 | Không dùng cho đến khi cần |
| Các tổ hợp | Không dùng hoặc chọn chức năng ít dùng theo ý thích |

Giữ ít shortcut hơn giúp dễ nhớ và giảm thời gian phân biệt đúp/ba. Gán phím tắt không cấp quyền truy cập kho, không bỏ PIN/vân tay, và không tự gõ khi chưa xác nhận.

## 13. Tài khoản yêu thích và chế độ nhập riêng

### Thiết lập yêu thích (ví dụ account thử)

1. Cắm COM, vào Quản lý USB trên TFT và xác thực vân tay chính (hoặc dùng Wi-Fi).
2. Studio → Kết nối → kết nối → mở kho bằng Master.
3. Vào Tài khoản → Thêm mục tên TEST_LOGIN, website example.test, username/password giả → lưu.
4. Truy cập nhanh → Tải cấu hình. Kéo xuống **Tài khoản yêu thích**, chọn TEST_LOGIN · example.test.
5. Dưới “Chế độ nhập từng tài khoản”, chọn **Enter + OK Pass** hoặc “User → Enter → Pass” tùy cách thử; chỉ chọn Auto Login khi chắc chắn trường nhập.
6. Ở “Nhấn đúp”, chọn OK × 2 = Tài khoản yêu thích (hoặc gán gesture khác).
7. Lưu phím tắt → xác nhận → tải lại để kiểm tra favorite không đổi.
8. Khóa kho, ngắt quản trị, về TFT menu chính. Dùng Native USB nối PC.
9. Nhấn OK hai lần nhanh → nhập PIN 6 số, quét vân tay chính → TFT chuyển thẳng xác nhận tài khoản đã chọn, giữ OK và quét lại vân tay chủ → kiểm tra Caps Lock → gõ theo mode. Chuẩn bị đúng ô nhập trước.

### Lưu ý đặc biệt

- Favorite chỉ chọn được một mục đang có trong vault. Nếu chưa tạo tài khoản, dropdown chỉ có “Chưa chọn (mở AutoType)”.
- Nếu không chọn favorite, shortcut mở AutoType bình thường.
- **Favorite với mode “Chọn trên TFT” thực tế mặc định USER ENTER PASS, không hỏi menu mode** (theo autotype_session trong dashboard.c). Muốn nhập theo cách cụ thể, hãy gán preset rõ ràng.
- Trong AutoType thông thường, “Chọn trên TFT” sẽ mở menu chọn mode; preset giúp giảm một bước nhưng không bỏ xác nhận.
- Mỗi lần sửa hoặc xóa tài khoản, firmware xóa gán favorite/mode của slot đó để tránh vô tình dùng thông tin đã thay đổi. Phải tải lại và gán lại.
- Nếu dropdown trống hoặc chỉ hiện 5 thao tác như Studio 3.1 cũ, kiểm tra kho đã mở, title Studio 3.1.2, firmware API 3.4.2, danh sách có mục, tải lại sau mọi thay đổi.

## 14. Quản lý kho và tài khoản

### Ba thao tác cơ bản

- Thêm: Tên hiển thị (ví dụ GitHub test), Website / ứng dụng, Username, Password. Bấm lưu; mục mới được ghi trong ESP32, không nằm trong thư mục portable.
- Sửa: chọn mục → Sửa → thay thông tin. Để trống mật khẩu khi sửa nếu muốn giữ mật khẩu cũ; phần mềm không đọc trả lại password hiện có.
- Xóa: chọn đúng mục, xác nhận. Xóa local vault không xóa tài khoản thật trên dịch vụ. Không xóa hàng loạt để sửa lỗi kết nối.

| Trường | Giới hạn mã nguồn |
|---|---|
| Số mục | 16 |
| Tên hiển thị | 32 byte UTF-8 |
| Website/site | 96 byte |
| Username | 96 byte |
| Password | 96 byte |
| Master | 14–96 byte |

Tên có dấu tốn nhiều byte; giới hạn byte khác số ký tự. Chỉ điền dữ liệu HID US ASCII nếu muốn AutoType. Khi có lỗi Account list changed / 409, tải lại dữ liệu rồi chỉnh sửa. Không để phiên quản trị mở sau sử dụng.

## 15. Quản lý vân tay và PIN

### Phân biệt ba loại bí mật

| Loại | Dùng ở đâu | Điều kiện |
|---|---|---|
| PIN FIDO | WebAuthn/Windows Security Key, mở quản lý resident | PIN mới 12 ký tự Unicode trở lên, tối đa 63 byte UTF-8 |
| PIN AutoType | TFT, thao tác quản lý vân tay | 6 số, 5 lượt thử, kết hợp chủ sở hữu |
| Master Password | Mở vault quản trị và đổi PIN AutoType | 14–96 byte |

Giữ PIN cũ sau cập nhật nếu đang hoạt động. Không dùng cùng một bí mật cho cả ba.

### Vân tay (Wi-Fi hoặc USB)

1. Mở quản trị bằng vân tay chính, TLS và Master → Vân tay & PIN (hoặc Vân tay ZW111).
2. Làm mới để xem ID, tên, vai trò Chính/Phụ.
3. Chọn Thêm, nhập tên (tối đa 32 byte UTF-8), nhập PIN AutoType **hiện tại**, xác nhận.
4. Khi TFT yêu cầu, giữ OK, nhả và quét vân tay chính **cũ**. Đặt/ngấc ngón mới theo hướng dẫn cho đến khi hoàn tất.
5. Kiểm tra: bấm Kiểm tra, nhập PIN và xác thực chủ; quét ngón cần test để biết ID.
6. Đổi tên: chọn mẫu, đổi tên, nhập PIN, xác nhận chủ trên TFT.
7. Đặt làm chính: chọn mẫu phụ đã đăng ký, nhập PIN, xác nhận chủ hiện tại rồi đối chiếu đúng ngón sẽ thành chính. Kiểm tra lại trước khi thoát.
8. UP để hủy khi TFT cho phép. Nếu phiên gần hết hạn (còn dưới 55 giây lúc yêu cầu), mở phiên quản trị mới.

Chỉ mẫu chính được dùng cho FIDO/AutoType/Wi-Fi/USB quản trị. Mẫu phụ dành cho quản lý/kiểm tra, không tự có quyền mở kho. Không có nút xóa mẫu sensor trong bản này; registry tối đa 10 mục, mẫu bị bỏ dở có thể nằm ngoài registry. Không tự xóa vân tay hoặc tái sử dụng ID khi thay sensor.

### Đặt/đổi PIN AutoType

Mở kho bằng Master → Vân tay & PIN → Đặt PIN mới → nhập Master hiện tại, PIN mới 6 số và xác nhận → lưu. Đọc Trạng thái PIN kiểm tra. Cách này không chủ động đổi PIN FIDO, xóa account hay passkey. Nếu PIN hết lượt, dùng đúng Master trong phiên quản trị xác thực chủ để đặt PIN mới. Tắt PIN chỉ khi hiểu AutoType không hoạt động cho tới khi đặt lại. PIN 6 số là lớp tiện lợi, không bảo vệ tốt trước người đã sao chép raw flash.

## 16. Quản lý Passkey resident

1. Vào quản trị, xác minh TLS, mở vault bằng Master.
2. Tab Passkey → Mở bằng PIN FIDO hiện tại.
3. Xem danh sách slot/RP/tên; 16 trang, tối đa 128 slot.
4. Chỉ khi có phương thức đăng nhập dự phòng mới chọn xóa credential thử → xác nhận.
5. Xóa local không xóa đăng ký phía server: cần quản lý khóa trên website riêng. Non-discoverable credential không hiện trong kho resident; thiếu một mục ở đây không chứng minh khóa chưa đăng ký.
6. Khi hết phiên hoặc logout, quyền quản lý bị thu hồi theo firmware.

Không dùng Passkey cho auto-fill mật khẩu. Không có chức năng xuất toàn bộ khóa riêng để chuyển sang thiết bị khác.

## 17. Tùy chỉnh màn hình khởi động

Studio → Khởi động TFT → Tải cấu hình → sửa tiêu đề và dòng phụ → chọn preset màu hoặc Customize → chọn logo → xem trước → Lưu cấu hình. Wi-Fi web có chức năng tương ứng.

| Cấu hình | Khả năng |
|---|---|
| Splash | 5 giây, thời lượng cố định |
| Tiêu đề | Tối đa 18 ký tự (theo UI, có giới hạn byte/ký tự firmware) |
| Dòng phụ | Tối đa 20 ký tự |
| Màu | 12 preset + màu nền/nhấn tùy chỉnh RGB565 |
| Logo | 6 biểu tượng có sẵn hoặc ảnh riêng |
| Ảnh custom | PNG/JPG → 24×24 RGB565; Studio chấp nhận tệp tới 5 MB trước chuyển đổi |
| Tiếng Việt | Font pixel/UTF-8 theo bảng glyph của firmware; preview PC có thể khác |
| Hiệu lực | Lần bật nguồn sau |

Logo cần tương phản tốt, nét đơn giản; không dùng chữ nhỏ. Bộ font không bảo đảm mọi Unicode/emoji. Không thay đổi tên project hay firmware chỉ bằng thay title splash. Sau reboot kiểm tra title, màu và log phiên bản.

## 18. Khôi phục và bảo vệ dữ liệu

| Vấn đề | Hướng xử lý |
|---|---|
| Quên PIN AutoType hoặc hết 5 lượt | Dùng vân tay chủ + Master hiện tại trên Studio/Wi-Fi, Đặt PIN mới |
| Quên Master | Không có chức năng đọc lại, reset hay bypass Master mà giữ bí mật. Dùng phương thức đăng nhập/backup hợp lệ |
| Quên PIN FIDO | Ưu tiên phương thức đăng nhập dự phòng, tránh khóa thử sai. Reset FIDO chỉ khi chấp nhận mất liên kết cũ |
| USB không nhận | Kiểm tra đúng cổng/cáp, UART COM, nguồn và log trước khi nạp |
| TFT/nút lỗi | Đọc UART xác định app đang chạy, GPIO, SPI; không xóa NVS |
| Phần mềm Studio lỗi | Tạo EXE bằng BAT mới, kiểm tra lỗi compiler; không ghi lại firmware chỉ vì lỗi UI |
| Nghi ngờ dữ liệu mất | Dừng ghi/xóa; giữ backup gốc, kiểm tra đúng bo và partition với người phát triển |

### Khôi phục FIDO (phạm vi phá hủy, chỉ đọc khi cần)

Bản nguồn có quy trình recovery vật lý UP+OK tại boot và một bước giữ OK riêng để xác nhận. **Không thực hiện nếu vẫn muốn dùng các đăng ký FIDO cũ.** Mã nguồn fido_crypto.c xóa root FIDO và kho resident; vault password pkvault và mẫu ZW111 không bị chủ động xóa bởi thao tác này. Không phải secure wipe. Chỉ cấu hình PIN FIDO mới và đăng ký lại sau khi có phương thức truy cập độc lập, sao lưu hợp lệ và chấp nhận toàn bộ ảnh hưởng.

Quy trình trên **thiết bị của chính bạn**, khi đã chấp nhận xóa toàn bộ FIDO cũ:

1. Đóng giao dịch FIDO/Studio; xác minh đúng firmware 3.4.2 và backup.
2. Giữ UP + OK, không nhấn DOWN, nhấn/nhả RESET. Giữ tổ hợp tới màn PIN RESET và yêu cầu nhả hết nút (khoảng 5 giây ở bước xác nhận).
3. Nhả tất cả. Nếu muốn hủy, không thực hiện bước xác nhận tiếp.
4. Khi TFT yêu cầu, giữ riêng OK 5 giây rồi nhả. Chỉ khi TFT báo RESET COMPLETE mới coi thao tác đã được xác nhận; nếu FAILED/CANCELLED, dừng kiểm tra trạng thái, không giả định dữ liệu còn nguyên.
5. Nhấn OK theo TFT để khởi động lại. Thiết lập PIN FIDO mới và đăng ký lại bằng tài khoản kiểm thử trước.

Xem PIN_RESET_README.txt nhưng lưu ý hướng dẫn nạp cũ trong file đó không đúng menu 1–4 hiện hành; dùng mục 6 ở README này. Không reset PIN để giải quyết thông báo “This security key doesn't look familiar”.

### Backup

- Lưu full_flash.bin và backup_manifest.json trong vùng lưu trữ riêng được mã hóa. Gói firmware có private TLS key nhúng; không công khai BIN, backup, log nhạy cảm.
- Bản sao nhanh lưu partition-table.bin (4 KiB), nvs_phy.bin (28 KiB), vault_resident.bin (384 KiB): tổng 416 KiB, không kể manifest. Công cụ đọc thêm sector đầu của app để kiểm tra phiên bản nhưng không lưu toàn bộ app/bootloader.
- Backup ESP32 không đồng nghĩa backup mẫu vật lý trên ZW111; mẫu được lưu trong sensor, không bảo đảm tương thích khi thay module.
- Studio Khôi phục chỉ dẫn và mở bộ nạp gốc, không có khôi phục Master, phục hồi full flash tự động, hoặc bỏ qua PIN. Không khôi phục ảnh full tùy tiện vì có thể rollback counter/dữ liệu.
- Phân biệt dữ liệu lưu trên thiết bị với bản sao portable: xóa EXE không xóa kho ESP32; việc sao chép EXE không sao chép tài khoản.

## 19. Kiến trúc và bảo mật

### Phân vùng (16 MB, DIO 40 MHz)

| Vùng | Offset | Kích thước |
|---|---:|---:|
| Bootloader | 0x0000 | Xem kích thước BIN |
| Partition table | 0x8000 | Vùng bảng |
| nvs | 0x9000 | 24 KiB |
| phy_init | 0xF000 | 4 KiB |
| factory | 0x10000 | 3 MiB |
| pkvault | 0x310000 | 128 KiB |
| pkresident | 0x330000 | 256 KiB |

Config shortcut lưu NVS namespace pkquick, key config3, schema 3. Không thay layout vì thêm gesture; không có OTA dual slot trong bảng này.

### Cơ chế đang có

- FIDO credential root mã hóa AES-256-GCM với khóa dẫn xuất từ PIN; ES256. ClientPIN protocol 1/2 thử nghiệm, không tuyên bố CTAP2.1 đầy đủ.
- Vault AES-256-GCM với PBKDF2-HMAC-SHA256 180.000 vòng; PIN 6 số có wrapper riêng, không ràng buộc phần cứng.
- Resident lưu partition riêng dùng khóa dẫn xuất từ root; không có anti-rollback.
- Quản trị Wi-Fi và UART dùng chung HTTPS API, token trong RAM, owner check và Master. Với UART, frame PK33 CRC32 để phát hiện lỗi truyền, không phải chữ ký xác thực; TLS bảo vệ dữ liệu. Khi USB quản trị không bật AP.
- Chứng chỉ tự ký ECDSA P-256 riêng theo build; Studio pin SHA-256 và kiểm tra thời hạn. Tệp dashboard_cert.pem là chứng chỉ công khai; không chia sẻ private key / flash image. SHA-256 của chứng chỉ khác checksum ZIP/BIN.
- Bảo vệ Caps Lock, xác nhận vật lý, vân tay mới trước HID.

### Giới hạn nghiêm túc

Secure Boot và Flash Encryption chưa bật; không có khóa eFuse bảo vệ bí mật. Người truy cập vật lý có thể trích flash, thay firmware, giả mạo UART ZW111 hoặc rollback. Pin 6 số có thể bị đoán offline (1 triệu khả năng) nếu sao chép flash; giới hạn thử dựa trên firmware không chống được điều này. Không mặc định chống tấn công vật lý, host độc hại, malware, server giả mạo do nhập sai nơi, hoặc tấn công từ kênh bên. Mật khẩu Wi-Fi 8 số chỉ dành cho phiên ngắn; không dùng như mật khẩu Internet lâu dài. Không bỏ kiểm tra TLS hoặc giảm KDF để tăng tốc.

## 20. Hiệu năng

| Thông số | Mục tiêu / giá trị cấu hình |
|---|---:|
| CPU | 240 MHz |
| TFT SPI | 16 MHz DMA |
| Frame RGB565 | 128×160×2 = 40.960 byte |
| Chunk DMA | 3.840 byte, 15 hàng |
| Splash | 5 giây |
| FPS splash mục tiêu | 30 FPS |
| RGB test | 250 ms/màu |
| FIDO poll active / idle | 2 / 10 ms |
| Bio poll trong AutoType | 5 ms |
| UART batch | 128 byte/lần, ngân sách 512 byte |
| HID inter-key bổ sung | 5 ms |
| Quản trị | 300 giây |
| Chọn account AutoType | 180 giây sau mở kho |

Đây là cấu hình, không phải benchmark thiết bị. Độ trễ còn phụ thuộc ZW111, USB host, PBKDF2, giao diện và thời gian người dùng. Splash log phân biệt frame slots và transfers (không đồng nhất với FPS thực). Đo ít nhất 10 lần trên cùng bo/host/tài khoản thử: ghi trung vị, min/max, percentile nếu đủ mẫu; lưu log PIN unlock completed / owner verified / FIDO post-touch processing và độ trễ từ chạm đến xác nhận. Không bỏ bước xác thực để tăng tốc.

## 21. Kế hoạch kiểm thử

Dùng dữ liệu giả và máy thử. Đánh dấu PASS/FAIL thực tế sau khi chạy, không coi bảng là kết quả đã nghiệm thu.

| ID | Kiểm thử | Kết quả mong đợi |
|---|---|---|
| T01 | Build Colab | Build thành công, đủ BIN/checksum/cert |
| T02 | Backup full | 16 MB, manifest và checksum |
| T03 | Nâng cấp nhanh | Layout được xác minh, giữ PIN/kho/passkey |
| T04 | UART boot | App version 3.4.2, không loop reset |
| T05 | TFT | 3 màu, splash, tiếng Việt, không lỗi DMA |
| T06 | Nút đơn | UP/DOWN di chuyển, OK mở, không BOOT |
| T07 | Nhấn đúp 3 nút | Chỉ chạy đúng action gán, không tap đơn |
| T08 | Nhấn ba 3 nút | Không phát action đúp trước hạn |
| T09 | Giữ 3 nút | Khoảng 1,5 s, chỉ nhận sau nhả |
| T10 | Tổ hợp 4 loại | 2/3 nút, chồng đủ, nhả hết, đúng action |
| T11 | Gesture đã tắt | Không phát action/secret |
| T12 | Dội nút / held-at-entry | Không kích hoạt ngoài ý muốn |
| T13 | Gesture ở màn PIN/FIDO | Không chạy shortcut |
| T14 | Lưu config USB | Đọc lại 13 gesture, giữ sau reset |
| T15 | Lưu config Wi-Fi | Same settings như USB |
| T16 | Client 5/9 gesture | Từ chối ghi cấu hình cũ |
| T17 | Favorite | Chọn đúng mục, vẫn yêu cầu PIN/vân tay |
| T18 | Sửa/xóa favorite | Gán slot bị xóa, không tự gõ nhầm |
| T19 | ZW111 owner | Mẫu chính đúng, ngón lạ bị từ chối |
| T20 | Đăng ký FIDO | ES256 Register thành công trên WebAuthn.io |
| T21 | Authenticate FIDO | Cùng tên/RP/key, đăng nhập đúng |
| T22 | Resident | Discoverable test hiện đúng ở Passkey |
| T23 | AutoType PIN | Nhập đủ 6 số, giữ OK, xác thực chủ |
| T24 | Username/password only | Đúng dữ liệu giả, không gửi dư phím |
| T25 | USER ENTER PASS | Enter sau username, không Enter cuối |
| T26 | ENTER + OK PASS | Chờ xác nhận OK mới gửi password |
| T27 | AUTO LOGIN | 1 giây hủy được trước Enter cuối |
| T28 | Caps ON/OFF/unknown | Chỉ gửi khi host xác nhận OFF |
| T29 | Ngắt cáp/hủy | Không tiếp tục gửi dữ liệu, không tự gõ khi cắm lại |
| T30 | AP 1–3 client | Kết nối, client thứ tư không được cấp thêm |
| T31 | AP client quản lý | Xem, kick/block qua TFT theo phiên |
| T32 | USB quản trị | TLS COM thành công, không cần Wi-Fi |
| T33 | Sai certificate | Bị từ chối, không plaintext fallback |
| T34 | Hết hạn phiên | Kho khóa, quản trị đóng sau timeout |
| T35 | Account | Thêm, tìm, sửa giữ pass cũ, xóa mục thử |
| T36 | Đồng bộ revision | Xung đột bị từ chối, tải lại |
| T37 | Quản lý vân tay | Thêm/đổi tên/test có PIN + chủ xác nhận |
| T38 | Đặt mẫu chính | Kiểm tra ngón đích trước khi chuyển |
| T39 | Tùy chỉnh TFT | Lưu logo/màu, áp dụng sau reboot |
| T40 | Studio Portable | Build EXE, chạy từ ổ ngoài, 9 trang |
| T41 | DPI và theme | Sáng/tối, 100%/125%/150%, không cắt control |
| T42 | Monitor COM | Đọc log, đóng trước khi quản trị/nạp |
| T43 | Khóa/mở kho | Danh sách bị ẩn khi khóa, mở đúng Master |
| T44 | Phục hồi PIN AutoType | Trên thiết bị thử, đổi PIN bằng Master, vault/FIDO giữ |
| T45 | Ngắt nguồn | Dữ liệu thử, gesture và logo còn sau reboot |
| T46 | Quản trị gần hết phiên | Không bắt đầu thao tác bio khi còn quá ít thời gian |

**Không chủ động thử reset FIDO hoặc hết lượt PIN trên khóa đang dùng thật.** Tệp KIEM_THU_342.txt ghi các kiểm thử host ASan/UBSan (LSAN tắt), TFT/HID/UART, JS syntax và flasher synthetic. Không có xác nhận ESP-IDF build thành công, WinForms thật hoặc bo thật trong gói này. Checklist trên là kế hoạch, không phải 46 kết quả PASS.

## 22. Xử lý sự cố

| Lỗi | Kiểm tra và hành động |
|---|---|
| “Chưa có firmware” | Chờ notebook báo build/ZIP thành công; tải ô thứ hai; xem build_342.log |
| Failed to fetch | Tải từ Files Colab hoặc ô tải lại khi file tồn tại; nếu runtime mất phải build lại |
| Thiếu bootloader.bin | Không lấy nhầm thư mục 2.x hoặc ZIP source; dùng gói build cùng phiên bản |
| TFT báo 2.x/3.x cũ | Đọc App version UART; header Wi-Fi 3.4.0 là nhãn tồn dư; title splash có thể custom |
| Nút không phản hồi | Kiểm tra GPIO4/5/6 log HIGH thả, LOW nhấn; lỗi TFT DMA có thể làm màn đứng dù nút nhận |
| Nút có độ trễ | Gesture 280 ms là chủ ý; tắt đúp/ba ở nút ít dùng để giảm chờ |
| Thiếu nhấn ba/tổ hợp | Studio phải đúng 3.1.2, FW 3.4.2, 13 keys, kho mở và tải config |
| ZW111 offline | Nguồn đúng, GND, TX/RX chéo, baud 57600, log; không thay/xóa mẫu |
| Không thấy COM | Cắm UART, thử cáp data, Device Manager, đóng Monitor/Studio khác |
| Không có COM Native USB | HID có thể bình thường; dùng UART để quản trị |
| Native USB không sáng/không nhận gì | Thử cáp/nguồn/cổng và kiểm tra bo riêng; không kết luận do firmware nếu không có điện |
| ClearCommError sau reset | Cổng có thể tái enumerate; quét COM lại, đọc log để xác minh trạng thái; không khẳng định reset đã xong |
| “This app can't run on your PC” | Dùng thư mục mới 3.1.2, BUILD_AND_OPEN.bat, đúng Windows/.NET; gửi lỗi csc |
| PowerShell script not digitally signed | Studio 3.1.2 dùng WinForms BAT/csc, không yêu cầu PowerShell execution policy thay đổi |
| Remote certificate is invalid | Đúng fingerprint SHA-256 bản flash, thời gian Windows, cert còn hạn, đúng chế độ; không bỏ verify |
| HTTPS ConnectFailure | Đang COM thì bấm Kết nối USB; Wi-Fi thì kiểm tra AP, https://192.168.4.1, phiên còn hạn |
| Fingerprint SHA-256 cũ | Chọn file từ gói vừa build/nạp; không tải fingerprint từ host chưa xác minh rồi tự tin cậy |
| Kho đang khóa | Master đúng; phân biệt với PIN. Không chọn tạo kho trống |
| Favorite dropdown trống | Mở kho, có tài khoản, tải lại Truy cập nhanh; sau sửa phải gán lại |
| PIN AutoType locked | Đổi PIN bằng đúng Master và owner qua quản trị |
| This security key doesn't look familiar | Đúng cùng account, RP, credential và khóa, đăng ký thành công, chọn external key; thử tài khoản giả mới, xem log; không reset tùy tiện |
| AutoType sai ký tự | US keyboard, Caps OFF, dữ liệu ASCII, không có IME xen vào |
| Enter trước khi web sẵn sàng | Dùng ENTER + OK PASS, chờ ô password xuất hiện rồi xác nhận |
| Mất nguồn/hết phiên quản trị | Về menu, mở phiên mới; kiểm tra thay đổi đã lưu trước khi chỉnh lại |
| Không thấy AP | Chọn Quản lý Wi-Fi, xác thực chủ, kiểm tra TFT và timeout; USB mode không phát AP |

### Chẩn đoán PowerShell chỉ đọc

Chỉ sao chép dòng lệnh, không sao chép dấu nhắc PS hoặc >>:

```powershell
Get-CimInstance Win32_SerialPort | Format-List Name,DeviceID,PNPDeviceID
Get-PnpDevice -PresentOnly | Where-Object { $_.InstanceId -like "USB\*" } | Format-Table Status,FriendlyName,InstanceId -AutoSize
```

Sau đó đóng các phần mềm đang giữ COM trước khi monitor/nạp. Không gửi log chứa PIN, Master, tài khoản thật hoặc raw flash cho bên khác.

## 23. Cấu trúc dự án và tài liệu đối chiếu

```text
PrivateKey_S3_3.4.2_Biometric/
├── README.md
├── README_330_HISTORY.md
├── KIEM_THU_342.txt
├── PIN_RESET_README.txt
├── BUILD_AND_FLASH.bat
├── firmware_source/
│   ├── CMakeLists.txt
│   ├── sdkconfig.defaults
│   ├── partitions.csv
│   ├── dependencies.lock
│   ├── SECURITY.md
│   ├── FONT_LICENSE.txt
│   ├── main/
│   │   ├── fido_usb_main.c       # USB lifecycle, main menu
│   │   ├── fido_engine.c         # CTAP, MakeCredential/GetAssertion
│   │   ├── fido_crypto.c         # root, PIN storage, crypto
│   │   ├── fido_pin.c / ctaphid.c
│   │   ├── mode_menu.c           # điều hướng
│   │   ├── menu_gesture.c        # 13 gesture
│   │   ├── menu_logic.c
│   │   ├── quick_config.c        # NVS schema 3, favorite, mode
│   │   ├── pk_ui.c / tft_font_data.h
│   │   ├── startup_config.c
│   │   ├── zw_owner.c / zw_packet.c
│   │   ├── dash_vault.c / dash_hid.c
│   │   ├── resident.c
│   │   ├── dashboard.c / dashboard.html
│   │   ├── wired_transport.c / wired_frame.h
│   │   ├── gen_tls.py
│   │   └── ...
│   └── tests/
└── windows/
    ├── FLASH_WINDOWS.bat
    ├── MONITOR.bat
    ├── flash_windows.py
    ├── monitor.py
    └── README_WINDOWS.txt

PrivateKey_Studio_3.1.2_Portable/
├── BUILD_AND_OPEN.bat
├── OPEN_STUDIO.bat
├── Studio.cs
├── Wired.cs
├── ModernUI.cs
├── AssemblyInfo.cs
├── Studio.manifest
├── SHA256SUMS.txt
├── README_VI.txt
└── KIEM_THU.txt
   (PrivateKeyStudio_3.1.2.exe được tạo sau khi build trên Windows)
```

### Các gói đã đối chiếu

- [Firmware source 3.4.2 Multi Gestures](https://chatgpt.com/library?file_id=libfile_1ba0791b4dc48191a48260123e70380c&account_id=personal)
- [Notebook Colab 3.4.2](https://chatgpt.com/library?file_id=libfile_43b55fcf00e08191b5017f5e07e06476&account_id=personal)
- [Studio 3.1.2 Multi Gestures Portable](https://chatgpt.com/library?file_id=libfile_1e19856c9d9c8191bd45e1779f0532f5&account_id=personal)

Dấu mốc tài liệu: đọc trực tiếp ZIP source, notebook và ZIP Studio, đối chiếu README kế thừa, quick_config.c, mode_menu.c, dashboard.c/html, local_select.h, pin_reset.c, security policy, flash_windows.py, Studio.cs và BAT. Tài liệu mới không chỉnh các tệp gốc.

## 24. Giới hạn và định hướng

- Chưa có chứng nhận FIDO, Secure Boot/Flash Encryption đã cấu hình và kiểm toán bảo mật độc lập, NFC/BLE FIDO, hay quản trị CDC chung cổng Native USB.
- Chưa cam kết mọi website hỗ trợ, mọi loại Windows/driver/TFT hoặc mọi loại Unicode.
- Định hướng PrivateKey Mini: XIAO ESP32-S3, TFT 1,14 inch, cảm biến nhỏ hơn, nút SMD, pin có bảo vệ và vỏ in 3D; cần port phần cứng riêng.
- Có thể cải tiến tự kiểm tra điện áp/pin, chuyển dữ liệu với xác thực chủ, tích hợp UART bảo mật hơn, test CI, kiểm thử DPI và profile thiết bị mới.
- Những mục định hướng là kế hoạch, không phải chức năng đã triển khai trong 3.4.2.

---

**PrivateKey S3 / PrivateKey Studio — baseline kỹ thuật 3.4.2 / 3.1.2, cập nhật 3.6.7 LAB / 3.2.4.** Luôn giữ khóa dự phòng, kiểm thử bằng dữ liệu giả và sử dụng đúng gói firmware đã xác minh.


## 25. Cập nhật 3.6.7 LAB

| Phiên bản | Thay đổi theo lịch sử phát triển |
|---|---|
| 3.6.2 | Cải tiến nhập liệu và kết nối |
| 3.6.4 | Tách USB HID và BLE HID, tùy chỉnh màu LED |
| 3.6.5 | Cải tiến ổn định BLE, xử lý lỗi ngắt khi vừa kết nối |
| 3.6.7 LAB | Cấu hình hiệu ứng LED riêng theo bốn trạng thái vân tay; kế thừa cải tiến BLE 3.6.5 |
| Studio 3.2.4 Portable | Quản trị cấu hình LED theo trạng thái |

Các thay đổi trên là mô tả phát hành từ lịch sử dự án, chưa phải kết quả kiểm thử. BLE HID là bàn phím Bluetooth, không đồng nghĩa với FIDO qua BLE. Các chức năng FIDO, vault, PIN, gesture và quản trị TLS ở baseline vẫn là yêu cầu cần kiểm tra hồi quy.

## 26. USB HID và BLE HID

| Tiêu chí | USB HID | BLE HID |
|---|---|---|
| Kênh nhập | Native USB | Bluetooth LE |
| Kết nối máy đích | Cáp data | Ghép nối bàn phím |
| Cấp nguồn ESP32 | USB | USB, không cần cáp data đến máy đích |
| Chọn chế độ | Nhập USB | Nhập Bluetooth |
| Xác thực | PIN AutoType và vân tay chủ | Yêu cầu giữ nguyên PIN AutoType và vân tay chủ |
| FIDO | Native USB | Không xác nhận hỗ trợ |

### Sử dụng BLE

1. Cấp nguồn ESP32-S3, chọn chế độ nhập Bluetooth trên TFT.
2. Bật Bluetooth trên máy đích, tìm tên thiết bị đang quảng bá và ghép nối.
3. Chờ trạng thái HID sẵn sàng, mở trình soạn thảo với dữ liệu giả.
4. Chọn chức năng thử bàn phím nếu có; chuỗi thử được mô tả ở phiên bản trước là `demo123`.
5. Chọn tài khoản, nhập PIN AutoType, xác thực vân tay chủ và xác nhận vật lý theo TFT trước khi gửi phím.
6. Kiểm tra kết quả, thoát chế độ khi hoàn tất.

Không tự chuyển sang USB nếu BLE mất kết nối. Yêu cầu an toàn: hủy lượt nhập đang dang dở, không tự gửi lại bí mật sau reconnect, không gửi đồng thời qua hai transport. Cần xác minh hành vi này trên firmware thật. Caps Lock Guard qua BLE cũng cần kiểm thử riêng vì host có thể xử lý LED report khác USB.

### Khi BLE không ổn định

- Kiểm tra nguồn USB và log reset/brownout.
- Xóa ghép nối cũ trên host rồi ghép nối lại; không xóa vault hoặc FIDO.
- Kiểm tra đúng chế độ BLE và trạng thái HID, không chỉ trạng thái Connected của hệ điều hành.
- Thử trên một host, kiểm tra log khi kết nối/ngắt, thử lại sau reboot.
- Không coi bản 3.6.5/3.6.7 đã khắc phục hoàn toàn nếu chưa chạy thử liên tục.

## 27. Cấu hình LED ZW111

Studio 3.2.4 Portable được mô tả hỗ trợ bốn profile độc lập:

| Trạng thái | Cấu hình gợi ý |
|---|---|
| Bình thường | Tắt hoặc sáng nhẹ |
| Chuẩn bị quét | Hiệu ứng thở |
| Quét thành công | Xanh lá, sáng 1 giây |
| Quét thất bại | Đỏ, nhấp nháy 2 lần |

Mỗi profile được mô tả hỗ trợ tắt LED hoặc chọn trong 7 màu, sáng liên tục, thở, nhấp nháy, fade, màu chuyển tiếp, tốc độ và số lần lặp. Không khẳng định mã màu, đơn vị tốc độ hoặc giới hạn tham số khi chưa đọc driver ZW111 mới nhất. Tắt LED không đồng nghĩa tắt cảm biến.

### Thiết lập

1. Mở Studio 3.2.4, vào phiên quản trị USB hoặc Wi-Fi bằng vân tay chủ, xác minh TLS và mở kho bằng Master.
2. Tìm phần cấu hình LED ZW111, tải cấu hình hiện tại nếu giao diện hỗ trợ.
3. Chọn từng trạng thái, màu, hiệu ứng, tốc độ, số lần lặp và màu chuyển tiếp nếu có.
4. Lưu cấu hình; thử từng trạng thái bằng vân tay đúng và ngón chưa đăng ký.
5. Ngắt nguồn, bật lại và kiểm tra cấu hình còn giữ. Kiểm tra hiệu ứng thành công/thất bại kết thúc đúng và trở về trạng thái bình thường.

Tên nút và vị trí tab cụ thể cần đối chiếu EXE mới. Cấu hình lưu sau mất nguồn là tính năng được mô tả, cần xác nhận bằng kiểm thử. LED chỉ phản ánh trạng thái, không phải bằng chứng độc lập rằng quyền truy cập đã được cấp.

## 28. Nâng cấp firmware và Studio

Gói được xác định từ lịch sử phát hành:

- `PrivateKey_S3_3.6.7_Source.zip`
- `PrivateKey_S3_3.6.7_Colab.ipynb`
- PrivateKey Studio 3.2.4 Portable (tên ZIP/EXE chính xác chưa đối chiếu).

Không dùng các liên kết 3.4.2 ở mục 23 để tải bản mới. Build notebook 3.6.7 trên Colab, chỉ tải gói nạp khi build thành công và có đầy đủ BIN, manifest, checksum, flasher_args và fingerprint TLS nếu được tạo. Sao lưu full 16 MB trước nâng cấp; kiểm tra bảng phân vùng và tương thích dữ liệu. Dùng chế độ nâng cấp giữ dữ liệu nếu công cụ mới xác nhận hỗ trợ. Không mặc định menu nạp 1–4 hoặc offset cũ còn nguyên. Không erase flash để xử lý lỗi BLE/LED.

Sau nạp, đọc App version qua UART, kiểm tra 3.6.7 LAB, chọn fingerprint TLS đúng gói mới. Giải nén Studio 3.2.4 vào thư mục riêng, chạy BAT đi kèm nếu cần build EXE. Kiểm tra title/version, kết nối COM và Wi-Fi, đọc vault trước khi thay đổi. Không tạo lại owner hoặc kho nếu dữ liệu cũ còn hoạt động.

## 29. Kiểm thử bổ sung

Toàn bộ T01–T46 ở mục 21 là kiểm thử hồi quy; thay kỳ vọng phiên bản bằng 3.6.7 / 3.2.4, xác minh lại số tab, cấu hình gesture và layout theo mã nguồn mới. Các ca bổ sung dưới đây chưa chạy.

| ID | Kiểm thử | Kỳ vọng |
|---|---|---|
| T47 | Ghép nối BLE | HID sẵn sàng, không reset |
| T48 | BLE liên tục 30 phút | Không ngắt ngoài ý muốn |
| T49 | Ngắt và ghép nối lại | Không tự nhập dữ liệu |
| T50 | Thử bàn phím BLE | Chuỗi thử đúng |
| T51 | USB/BLE cùng kết nối | Chỉ gửi qua kênh đã chọn |
| T52 | BLE mất kết nối giữa AutoType | Hủy, không phát lại bí mật |
| T53 | BLE PIN/vân tay sai | Không gửi thông tin |
| T54 | Caps Lock BLE | Kiểm tra LED report, không gõ khi chưa xác minh |
| T55 | LED bình thường | Đúng profile đã lưu |
| T56 | LED chuẩn bị quét | Đúng hiệu ứng |
| T57 | LED thành công | Đúng màu, thời gian, số lần lặp |
| T58 | LED thất bại | Đúng màu, hiệu ứng, số lần lặp |
| T59 | Tắt LED | Không sáng, cảm biến vẫn xác thực |
| T60 | Đổi màu/hiệu ứng/tốc độ | Áp dụng đúng giới hạn module |
| T61 | Ngắt nguồn | Bốn profile được duy trì |
| T62 | Nâng cấp từ bản cũ | Giữ dữ liệu, không ghi đè cấu hình ngoài ý muốn |
| T63 | Studio 3.2.4 | Đọc/lưu cấu hình LED và tải lại đúng |
| T64 | LED và BLE đồng thời | Không treo, không làm gián đoạn xác thực |

**Trạng thái nghiệm thu:** chưa xác nhận PASS trên firmware 3.6.7 LAB. Không sử dụng khóa làm phương thức đăng nhập duy nhất. Giữ bản sao lưu riêng tư và phương thức phục hồi độc lập.
