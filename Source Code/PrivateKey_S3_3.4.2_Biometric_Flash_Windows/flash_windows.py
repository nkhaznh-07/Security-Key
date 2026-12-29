"""PrivateKey S3 3.4.2 - local Windows flasher (Python 3.9+)."""
import hashlib
import json
import re
import subprocess
import sys
import tempfile
import time
from datetime import datetime
from pathlib import Path

ROOT = Path(__file__).resolve().parent
EXPECTED = {0: "bootloader.bin", 0x8000: "partition-table.bin", 0x10000: "privatekey_s3.bin"}
SIZE = 16 * 1024 * 1024


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def validated_files(root=ROOT):
    m = json.loads((root / "manifest.json").read_text(encoding="utf-8"))
    if m["version"] != "3.4.2" or m["chip"] != "esp32s3":
        raise ValueError("Sai phien ban hoac chip.")
    if m["source_sha256"] != "192a7ce446f5823681b78c8be78a16d1352fb838fa58d78adbbc98c54102a8bd":
        raise ValueError("Sai ma nguon.")
    if m["flash_settings"] != {"flash_mode": "dio", "flash_freq": "40m", "flash_size": "16MB"}:
        raise ValueError("Sai cau hinh flash.")
    seen = set()
    args = []
    for entry in sorted(m["files"], key=lambda e: int(e["offset"], 16)):
        offset = int(entry["offset"], 16)
        if offset in seen or EXPECTED.get(offset) != entry["name"]:
            raise ValueError("Sai offset / ten tep.")
        seen.add(offset)
        p = root / entry["name"]
        if not p.is_file() or p.stat().st_size <= 0 or p.stat().st_size != entry["size"] or sha256(p) != entry["sha256"]:
            raise ValueError(f"SHA-256 / kich thuoc khong hop le: {p.name}")
        args += [hex(offset), str(p)]
    if seen != set(EXPECTED):
        raise ValueError("Thieu tep firmware.")
    return args


def call_esptool(port, *args, capture=False, baud=115200):
    cmd = [sys.executable, "-m", "esptool", "--chip", "esp32s3", "--port", port, "--baud", str(baud), *args]
    return subprocess.run(cmd, check=True, text=True, stdout=subprocess.PIPE if capture else None,
                          stderr=subprocess.STDOUT if capture else None)


FAST_VERSIONS = {"2.9.0", "3.0.0", "3.0.1", "3.0.2", "3.0.3", "3.0.4", "3.0.5", "3.0.6", "3.1.0", "3.1.1", "3.1.2", "3.2.0", "3.3.0", "3.4.0", "3.4.1", "3.4.2"}
# Exact layout unchanged from these releases. 0x8000..0x11000 includes
# partition table, default NVS/PHY and first app sector (for descriptor).
FAST_META_OFFSET = 0x8000
FAST_META_SIZE = 0x9000
FAST_DATA_OFFSET = 0x310000
FAST_DATA_SIZE = 0x60000


def fast_layout_check(meta, target_table):
    """Refuse app-only upgrades on unknown/mismatched flash layout."""
    if len(meta) != FAST_META_SIZE:
        raise ValueError("Thieu metadata flash.")
    table = meta[:0x1000]
    if (not target_table or len(target_table) > 0x1000 or
            table != target_table.ljust(0x1000, b"\xff")):
        raise ValueError("Bang phan vung khong khop. Chon sao luu FULL truoc.")
    app = meta[0x8000:]
    if app[0] != 0xe9 or app[32:36] != b"\x32\x54\xcd\xab":
        raise ValueError("Khong doc duoc app descriptor. Chon sao luu FULL.")
    version = app[48:80].split(b"\0", 1)[0].decode("ascii", errors="replace")
    project = app[80:112].split(b"\0", 1)[0]
    if project != b"privatekey_s3" or version not in FAST_VERSIONS:
        raise ValueError("Firmware/cu khong nam trong nhom nang cap nhanh. Chon FULL.")
    return version


def backup_read(port, offset, size, path, baud):
    """Read only, retry at a lower baud. A failed/incomplete file never counts."""
    tmp = path.with_suffix(path.suffix + ".part")
    rates = [baud] + ([460800] if baud > 460800 else [])
    for rate in rates:
        try:
            tmp.unlink(missing_ok=True)
            call_esptool(port, "read_flash", hex(offset), hex(size), str(tmp), baud=rate)
            if not tmp.is_file() or tmp.stat().st_size != size:
                raise RuntimeError("Tep sao luu khong day du.")
            tmp.replace(path)
            return rate
        except (subprocess.CalledProcessError, RuntimeError):
            tmp.unlink(missing_ok=True)
            if rate == rates[-1]:
                raise
            print("Doc loi; thu lai o 460800 baud.")
    raise RuntimeError("Doc flash that bai.")


def record_backup(folder, version, parts, kind):
    files = []
    for name, offset, size in parts:
        p = folder / name
        if p.stat().st_size != size:
            raise ValueError("Backup khong day du.")
        files.append(dict(file=name, offset=hex(offset), size=size, sha256=sha256(p)))
    (folder / "backup_manifest.json").write_text(json.dumps(
        dict(type=kind, old_version=version, chip="esp32s3", files=files),
        indent=2), encoding="utf-8")
    print("Backup OK:", folder)


def backup_fast(port, folder, baud):
    # Validate exact existing layout and version before any upload; no overwrite
    # of flash. The private temp file contains NVS and is removed after splitting.
    with tempfile.TemporaryDirectory(dir=folder) as temp:
        meta_path = Path(temp) / "meta.bin"
        baud = backup_read(port, FAST_META_OFFSET, FAST_META_SIZE, meta_path, baud)
        meta = meta_path.read_bytes()
        version = fast_layout_check(meta, (ROOT / "partition-table.bin").read_bytes())
        (folder / "partition-table.bin").write_bytes(meta[:0x1000])
        (folder / "nvs_phy.bin").write_bytes(meta[0x1000:0x8000])
    print("Firmware hien tai:", version, "| Bang phan vung khop.")
    baud = backup_read(port, FAST_DATA_OFFSET, FAST_DATA_SIZE, folder / "vault_resident.bin", baud)
    record_backup(folder, version, [
        ("partition-table.bin", 0x8000, 0x1000),
        ("nvs_phy.bin", 0x9000, 0x7000),
        ("vault_resident.bin", FAST_DATA_OFFSET, FAST_DATA_SIZE),
    ], "data-only")
    return baud


def backup_full(port, folder, baud):
    baud = backup_read(port, 0, SIZE, folder / "full_flash.bin", baud)
    record_backup(folder, "unknown", [("full_flash.bin", 0, SIZE)], "full")
    return baud


def main():
    from serial.tools import list_ports
    args = validated_files()
    print("SHA-256: OK | PrivateKey S3 3.4.2 | ESP32-S3 16MB DIO 40MHz")
    print("Day la firmware thu nghiem, chua xac nhan chay tren phan cung.")
    ports = list(list_ports.comports())
    if not ports:
        raise RuntimeError("Khong co COM. Cam cap DATA vao cong UART/USB-to-UART.")
    for i, p in enumerate(ports, 1):
        print(f"{i}. {p.device} - {p.description}")
    pick = input("Chon so hoac ten cong COM (Q de thoat): ").strip()
    if pick.lower() == "q": return
    if pick.isdigit() and 1 <= int(pick) <= len(ports):
        port = ports[int(pick)-1].device
    else:
        port = next((p.device for p in ports if p.device.upper() == pick.replace(" ", "").upper()), None)
        if port is None: raise ValueError("Lua chon khong hop le.")
    result = call_esptool(port, "flash_id", capture=True)
    print(result.stdout)
    if not re.search(r"Detected flash size:\s*16\s*MB\b", result.stdout, re.IGNORECASE):
        raise RuntimeError("Khong xac minh duoc flash 16MB; dung nap.")
    print("\n1. NANG CAP NHANH: backup du lieu 416 KiB + chi ghi app (khuyen nghi)")
    print("2. FULL: backup 16MB + ghi bootloader, bang phan vung, app")
    print("3. Chi backup FULL 16MB")
    print("4. Chi backup du lieu nhanh 416 KiB")
    print("Q. Thoat")
    choice = input("Chon [1]: ").strip().lower() or "1"
    if choice == "q": return
    if choice not in {"1", "2", "3", "4"}: raise ValueError("Lua chon khong hop le.")
    rate = input("Toc do COM 1=921600 (mac dinh), 2=460800, 3=115200: ").strip() or "1"
    if rate not in {"1","2","3"}: raise ValueError("Toc do khong hop le.")
    baud = {"1":921600,"2":460800,"3":115200}[rate]
    folder = ROOT / f"backup_{datetime.now():%Y%m%d_%H%M%S_%f}"
    folder.mkdir()
    print("Backup co the chua khoa bi mat. Chi luu rieng tu, khong upload/chia se.")
    begin=time.monotonic()
    if choice in {"1","4"}: baud=backup_fast(port, folder, baud)
    else: baud=backup_full(port, folder, baud)
    print(f"Thoi gian doc/backup: {time.monotonic()-begin:.1f}s")
    if choice in {"3","4"}: return
    if choice == "1":
        print("Chi ghi app 0x10000. Giu bootloader, partition va NVS.")
        write_args=["0x10000", str(ROOT / "privatekey_s3.bin")]
    else:
        print("CANH BAO: ghi bootloader, bang phan vung va app; NVS cu co the khong doc duoc.")
        write_args=args
    print("Khong erase_flash, khong ep ghi bao mat. Khong xoa mau ZW111.")
    if input("Nhap NAP de xac nhan ghi firmware: ").strip() != "NAP":
        print("Da huy. Backup van duoc giu."); return
    begin=time.monotonic()
    opts=["write_flash","--compress","--flash_mode","dio","--flash_freq","40m","--flash_size","16MB"]
    try:
        call_esptool(port,*opts,*write_args,baud=baud)
    except subprocess.CalledProcessError:
        if baud<=460800 or input("Ghi loi. Thu lai cung firmware o 460800? Nhap THULAI: ").strip()!="THULAI":
            raise
        call_esptool(port,*opts,*write_args,baud=460800)
    print(f"Ghi xong, {time.monotonic()-begin:.1f}s. Kiem tra log va FIDO.")
    print("Giu folder backup rieng tu. Backup nhanh KHONG phai anh full flash.")

if __name__ == "__main__":
    try:
        main()
    except subprocess.CalledProcessError as e:
        if e.stdout: print(e.stdout)
        print("LOI esptool:", e.returncode)
        print("Dong Serial Monitor, kiem tra cap/COM. Neu can, vao bootloader bang BOOT + RESET chi khi NAP.")
        sys.exit(1)
    except (Exception, KeyboardInterrupt) as e:
        print("DUNG:", e)
        sys.exit(1)
