3.3.0: NEW QUAN LY USB. TFT > Quan ly USB > van tay chinh, Studio 2.1 > Ket noi USB. Dung fingerprint tu goi firmware moi. Khong xoa NVS.
CAPS LOCK GUARD: AUTO TYPE chi go sau khi host bao Caps Lock OFF.
Neu TFT PRESS PC CAPS LOCK, nhan Caps Lock tren ban phim PC mot lan.
AUTO LOGIN: chon AUTO TYPE > tai khoan > DOWN mot lan tu USER ENTER PASS.
Enter cuoi chi gui sau 1 giay neu khong huy; phim bat ky/rut USB de huy.
COM4 CH343 da duoc xac nhan trong log cua ban. Dong MONITOR truoc khi nap.
Ban 3.3.0 toi uu hieu nang, giu giao dien 3.1.2. Kiem tra RGB test 1/3 den 3/3 va Splash frame slots / transfers; CPU 240 MHz.
Nang cap 3.3.0: KHONG reset PIN/erase_flash. Uu tien sao luu.
Dung cong USB-to-UART CH343 (COM4 trong log, co the doi so).
Sau nap, Native USB dung cho Security Key; UART dung nap/monitor.

PRIVATEKEY S3 3.3.0 - BIOMETRIC / WINDOWS LITE

1. Giai nen toan bo ZIP. Can Python 3.9+ va Internet lan dau de cai esptool 4.x.
2. Cam cap USB DATA vao cong USB-to-UART cua ESP32-S3 (khong phai Native USB).
3. Dong cac chuong trinh dang mo COM, chay FLASH_WINDOWS.bat, chon dung cong.
4. Chon 1 nang cap nhanh (backup 416 KiB + chi ghi app), chi khi
   bang phan vung va app cu duoc xac minh. Chon 2 de backup full 16MB
   va ghi 3 file; 3/4 chi backup. Giu it nhat mot backup full rieng tu.
   Khong upload/share backup. Mac dinh 921600, neu loi chon 460800/115200.
5. Xac nhan NAP. Khong rut cap khi ghi. Neu khong ket noi duoc bootloader,
   giu BOOT, bam/nha RESET, tha BOOT, thu lai. BOOT chi dung de nap, khong
   phai de xac thuc. Khong co lenh erase_flash hay --force trong cong cu.
6. Sau nap, doi sang cong Native USB. TFT hien MAIN MENU. UP/DOWN chon
   SECURITY KEY, AUTO TYPE, WIFI DASHBOARD hoac OWNER SETUP; OK de mo.
   Khong can BOOT/RESET de doi che do binh thuong. Xem README_SOURCE.md.
   Co the giu UART de xem log 115200 trong luc thu. Hang ngay chi can Native.
7. Neu muon giai phong dung luong, co the xoa venv dung chung %LOCALAPPDATA%\PrivateKeyS3\esptool4, nhung lan sau phai cai lai. Giu ZIP va
   backup o noi rieng tu, file zip khong chua moc du lieu ca nhan cua thiet bi.

Chi danh cho bo ESP32-S3 flash 16MB (vi du N16R8); DIO 40MHz. Neu bo khac,
dung lai. ZIP nay chi duoc xuat sau khi Colab build thanh cong, kiem tra
flasher_args.json va SHA-256. SHA-256 khong phai chu ky xac thuc phat hanh.
Khong co chung nhan FIDO; chua duoc test phan cung. Chi dung tai khoan thu.
Giữ phương thức đăng nhập dự phòng. 

TFT theo dung day BioKey Mini 1.2.0. Xem README_SOURCE.md.

3.3.0 Performance Optimization: nang cap tu 3.1.2 giu PIN/NVS. WIFI AP mat khau 8 chu so moi phien.
Dashboard > Van tay ZW111. Dung PIN AutoType cu, giu OK, quet van tay chinh hien tai,
sau do lam theo TFT. Chi van tay chinh duoc xac thuc FIDO/AutoType/Wi-Fi.
