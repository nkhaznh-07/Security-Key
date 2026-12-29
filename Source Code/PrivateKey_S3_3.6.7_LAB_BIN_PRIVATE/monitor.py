import serial.tools.list_ports as ports
import subprocess,sys
devices=list(ports.comports())
for i,d in enumerate(devices,1):print(i,d.device,d.description)
x=input("COM hoac so thu tu: ").replace(" ","").upper()
port=next((d.device for i,d in enumerate(devices,1) if x in (str(i),d.device.upper())),None)
if not port:sys.exit("Khong tim thay cong UART")
print("Nhan RESET. Thoat bang Ctrl+]")
subprocess.run([sys.executable,"-m","serial.tools.miniterm",port,"115200"],check=True)
