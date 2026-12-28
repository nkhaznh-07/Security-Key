"""Pure test with synthetic flash, no hardware or real credentials."""
import tempfile, subprocess
from pathlib import Path
from unittest.mock import patch
import flash_windows as f

def fixture():
    table=b"\xaa\x50"+bytes(3070)
    m=bytearray(b"\xff"*f.FAST_META_SIZE)
    m[:len(table)]=table
    a=0x8000
    m[a]=0xe9
    m[a+32:a+36]=b"\x32\x54\xcd\xab"
    m[a+48:a+80]=b"3.0.1".ljust(32,b"\0")
    m[a+80:a+112]=b"privatekey_s3".ljust(32,b"\0")
    return table, bytes(m)

table,meta=fixture()
assert f.fast_layout_check(meta,table)=="3.0.1"
for wrong in [b"x"+table[1:],table[:-1]]:
    try: f.fast_layout_check(meta,wrong)
    except ValueError: pass
    else: raise AssertionError("must reject mismatch")
wrong=bytearray(meta);wrong[0x8000+48:0x8000+80]=b"9.9.9".ljust(32,b"\0")
try: f.fast_layout_check(wrong,table)
except ValueError: pass
else: raise AssertionError("must reject unknown version")
with tempfile.TemporaryDirectory() as temp:
    root=Path(temp);(root/"partition-table.bin").write_bytes(table)
    folder=root/"backup";folder.mkdir()
    calls=[]
    def fake(port,*args,baud,**kw):
        calls.append((args,baud))
        if len(calls)==1: raise subprocess.CalledProcessError(1,"esptool")
        assert args[0]=="read_flash"
        off,size=int(args[1],16),int(args[2],16)
        Path(args[3]).write_bytes(meta if off==f.FAST_META_OFFSET else bytes(size))
    with patch.object(f,"ROOT",root),patch.object(f,"call_esptool",fake):
        assert f.backup_fast("COM6",folder,921600)==460800
    assert all(c[0][0]=="read_flash" for c in calls)
    assert sum(p.stat().st_size for p in folder.glob("*.bin"))==416*1024
    assert (folder/"backup_manifest.json").exists()
    assert not list(folder.glob("*.part"))
print("PASS: valid layout, mismatches refused, lower-baud retry, 416 KiB backup")
