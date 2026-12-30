const codes=['A11201523467080A10F5F7FF990E32', 'B11201523467080A10F5F7FF234BA5', 'C11201523467080A10F5F7FFD9B137', 'D11201523467080A10F5F7FF00755A', 'E11201523467080A10F5F7FF6325AB', 'F11201523467080A10F5F7FF00C8DB', 'G11201523467F5F7FE10182A233959', 'H11201523467080A10F5F7FF555D6B', 'I11201523467080A10F5F7FF990E32', 'J11201523467080A10F5F7FFD9B137', 'K11201523467080A10F5F7FFF5F6FA', 'L11201523467080A10F5F7FF234BA5', 'M11201523467080A10F5F7FF00654E', 'N11201523467080A10F5F7FF6325AB', 'O11201523467080A10F5F7FF00798C', 'P11201523467F5F7FE10182A233959', 'Q11201523467080A10F5F7FFE6BB32', 'R11201523467080A10F5F7FFC33252', 'S11201523467080A10F5F7FF234BA5', 'T11201523467080A10F5F7FF6325AB', 'U11201523467080A10F5F7FF00654E', 'V11201523467080A10F5F7FFF5F6FA', 'W11201523467080A10F5F7FF00798C', 'X11201523467080A10F5F7FF990E32'];

const logo=new Image;logo.src='data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAQAAAAEACAMAAABrrFhUAAAAIGNIUk0AAHomAACAhAAA+gAAAIDoAAB1MAAA6mAAADqYAAAXcJy6UTwAAAKUUExURf///3EvOHIvN3IvN3IwN3IuNnIvN3IuOHIvOHIwOHEvNnEuOXMtOYAgQHIvN3IvN3IuN3IvN3MuN3EvOXIuOHIuOHQuNoArK3ErOXMtNYAAAHIuN3UrNXIvN3IvN3AxNnMvN3IvOG0xPXIvNoBAQHEvN20kSXIwN3EwN3EwN3IvNnIwOHIvNnIvN3EvN3IvN3IvN2YzM3UsOnMvOHIvNwAAAHIvN20kJHAwMHgtPHIvOHIvN3IvOHIvN3QwNnIvN3EtNXIvOHIvN3IvN3IvN3EvNXEvN3IuOHIvN3MuNnEwN3MtOHIvN3IvN3E5OXMuN3IwN3IvN3ExOXIvN3IwNnIvN3IvN3MvNnIvN3IvN28sN3EvN3MwNnczM3EvN3IvN3MxN3IvNnAyOHEwNmsoNnIvNlVVVXIwN3IvN3MxOnMvN3IvN3IsNXExNnIvN3EwN3IuN3QsN3IvN3IvN3IwN3IvOHIvNnEvN3EuOHIwNnMvNnMuOHAwNXEtOXMwOHAuOHEvOXEvN3IvN3IvN3IwOXIvOHEvN3MuOHIvOHIwNnIvN3AzM3MuN3MuN3EwN3IvN3MvN3IvNnMvN3MwN3YuN3QuNHMwNnIvN3MtN3MwN3IvNnEvN3MzM3YnO3IvN3IvN3IvN3MvN3IvN3IvOHQuOnIvN3IvN2orQHEwNnEwN3IuN3IvN3UwN3IvOHIvOXEvOHQuLnIwOHIwN3IvN3IwN3EvNm03N3IvN3EwNnIuNXEvN2YzM3IvN3MuNm8uNHEuNnIuN3EvN3EuN3EyOXQwOHIvN3MvOHMvNnEvN3IvNnMuN3QuOHIvN3MuN3IwNnIuOHMvN3IvN3IuNnIvOHIvN3MvN3IwOHEvNnIvNnExOHIvN////6zh5CUAAADadFJOUwCO3dfMwLilk4BoSCgIo96wglQb4WkhBhI+AtYY5ZE52HcVrgS0B7HRts57iJitwvwFI1LrAX0HEBFX9a79S+4iyvvV+Su9Ttugakn+5gmVcNk/YpvU70es+hdhdg/a0iomKV8T6gOG5B+enx008JC1Lveda7OkmU2WqWQwLVsyNn7iyTqqv6CJ3PEZim9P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'
let c,g;const names='Burgundy Black|Midnight Blue|Titanium Gray|Emerald Green|Obsidian Gold|Pure Black|Arctic White|Cyber Purple|Ocean Cyan|Custom Theme'.split('|'),titles='Khởi động|Menu chính|Nhập mã PIN|Đặt ngón tay|Đang xác thực|Đã xác thực|Không khớp|Khóa bảo mật|Nhập USB|Bluetooth|Quản lý Wi-Fi|Quản lý USB|Chủ sở hữu|Cài đặt|Thông tin thiết bị|Nhập BLE|Cách nhập|Xác nhận nhập|Đã gửi xong|Ghép nối|Thiết bị Wi-Fi|Ngắt kết nối|Chủ đề|Kiểu menu|Yêu cầu FIDO2|Đã hủy|Cảm biến ngoại tuyến|Thiết bị bị khóa|Nhấc ngón tay|Chờ vân tay|Thử lại|Đang gửi|Bàn phím BLE|Thiết bị đã lưu|Trạng thái USB|Hết thời gian|Yêu cầu bị từ chối|Sai PIN|PIN hợp lệ|Chặn trong phiên|Kết nối BLE|Đăng ký khóa|Tùy chọn thiết bị|Đã ngắt kết nối|Đã chặn'.split('|')

const paths=[
'M12 2L21 6V11Q21 18 12 22Q3 18 3 11V6Z M8 12L11 15L16 9',
'M12 20V3M9 6L12 2L15 6M12 16L5 12V9M12 13L19 9V7M4 8h2v2H4zM18 5h2v2h-2zM10 20a2 2 0 1 0 4 0a2 2 0 1 0-4 0',
'M5 6L19 17L12 22V2L19 7L5 18',
'M2 8Q12 -1 22 8M5 12Q12 5 19 12M8 16Q12 12 16 16M12 20h.1',
'M6 10V3H18V10M4 10H20V16Q20 21 15 21H9Q4 21 4 16ZM10 6V7M14 6V7',
'M7 7a5 5 0 1 0 10 0a5 5 0 1 0-10 0M3 22Q3 15 12 15T21 22',
'M3 6H9M14 6H21M3 17H13M18 17H21M9 4h5v4H9ZM13 15h5v4h-5Z',
'M2 12a10 10 0 1 0 20 0a10 10 0 1 0-20 0M12 11V17M12 7h.1',
'M5 10H19V21H5ZM8 10V7a4 4 0 0 1 8 0V10M12 14V17',
'M4 12L10 18L21 6','M5 5L19 19M5 19L19 5',
'M5 5Q12 -1 19 5M2 13C2 1 22 1 22 13M3 17C6 14 3 8 11 7C21 6 17 15 21 17M5 20C10 16 5 11 11 10C17 9 13 16 18 20M9 22Q12 18 12 13M13 20L15 22',
'M2 5H22V19H2ZM6 10h.2M10 10h.2M14 10h.2M18 10h.2M8 15h8',
'M12 2L15 9L22 10L17 15L18 22L12 18L6 22L7 15L2 10L9 9Z']
let v=0,p=1,i=0,stack=[],digit=0,n=0,ble=false,account=0,mode=0,started=0,outcome=true,manual=false,zoom=2,tm=0,tries=3,client=0
const home=titles.slice(7,15),accounts=['Cá nhân','Công việc','Phòng lab','Tài khoản dự phòng'],menus={1:home,8:accounts,9:['Nhập BLE','Thử bàn phím','Ghép nối mới','Nhập khách','Thiết bị đã lưu','Quay lại'],11:['Trạng thái USB','Thử bàn phím','Quay lại'],12:['Xác thực vân tay','Nhập PIN','Quay lại'],13:['Kiểu menu','Chủ đề','Khởi động','Thông tin','Đặt lại giao diện'],15:accounts,16:['Tên đăng nhập','Mật khẩu','Tên → Enter → Mật khẩu','Tên → Chờ OK → MK','Tự đăng nhập'],20:['Laptop · A4:2E','Điện thoại · 3F:09'],22:names,23:['Danh sách','Lưới 2 cột','Carousel'],33:['Laptop · DK','Điện thoại'],42:['Ngắt kết nối','Chặn trong phiên','Quay lại']}
function rect(x,y,w,h,r,f){g.fillStyle=f;g.beginPath();g.roundRect(x,y,w,h,r);g.fill()}
function icon(k,x,y,s,f){if(!D.icons)return;if(p==1&&k<8&&y>18)k=order()[k];g.save();g.translate(x-s/2,y-s/2);g.scale(s/24,s/24);g.strokeStyle=f;g.lineCap=g.lineJoin='round';g.lineWidth=D.bold?2.6:k==11?1.12:Math.max(1.55,25/s);g.stroke(new Path2D(paths[k]));g.restore()}
function txt(t,y,s=11,f=fg,x=64,a='center',w=120,b=0){g.font=(b?'700 ':'')+(s+D.size)+'px '+D.font;g.textAlign=a;g.textBaseline='middle';g.fillStyle=f;g.fillText(String(t).normalize(),x,y,w)}
function ring(x,y,r,f){g.strokeStyle=f;g.lineWidth=1.5;g.beginPath();g.arc(x,y,r,0,7);g.stroke()}
let bg,fg,mut,surf,ac,hi,ink
const styles24='Thẻ dọc|Bốn ô|Băng chuyền|Quỹ đạo|Thanh bên|Mặt số|Tiêu điểm|Bàn phím|Dòng thời gian|Vé đôi|Mục lục|Cánh cung|Bậc thang|Thẻ ngang|La bàn|Cửa sổ|Đường ray|Chữ lớn|Khảm ô|Ống kính|Nhãn dọc|Ma trận|Trục xoay|Dấu ấn DK'.split('|')
const colors24=[0,1,4,3,7,8,6,2,0,4,5,1,3,7,8,6,4,0,1,7,3,5,8,0]
const num=x=>String(x+1).padStart(2,'0')
function layout(){
let at=k=>(i+k+80)%8,name=home[i],ix=num(i)+' / 08',label=['FIDO2','USB HID','BLE','Wi-Fi','USB','Hồ sơ','Cài đặt','Chi tiết'][order()[i]]
let T=(s,x,y,z=11,f=fg,w=120,b=0)=>txt(s,y,z,f,x,'center',w,b)
let badge=(k,x,y,d,rad=d/2)=>{rect(x-d/2,y-d/2,d,d,rad,k==i?ac:surf);icon(k,x,y,d*.58,k==i?ink:mut)}
let line=(x,y,X,Y,f=mut)=>{g.beginPath();g.moveTo(x,y);g.lineTo(X,Y);g.strokeStyle=f;g.lineWidth=1;g.stroke()}
let each=(m,fn)=>{for(let k=0;k<m;k++)fn(k)}
let dots=y=>each(8,k=>rect(25+k*10,y,7,3,1,k==i?hi:surf))
let title=(y,z=14)=>T(name,64,y,z,fg,117,1)
let row=(k,y,x=5,w=118,h=24,r=5)=>{let on=k==i;rect(x,y,w,h,r,on?ac:surf);icon(k,x+14,y+h/2,15,on?ink:mut);txt(home[k],y+h/2,11,on?ink:fg,x+27,'left',w-31,on)}
let circle=(m,x,y,r,fn,start=-Math.PI/2,step=2*Math.PI/m)=>each(m,k=>fn(k,x+r*Math.cos(start+step*k),y+r*Math.sin(start+step*k)))
switch(v){
case 3: ring(64,76,43,surf);circle(8,64,76,43,(k,x,y)=>badge(k,x,y,23));icon(i,64,74,30,hi);title(143);break
case 4:rect(4,22,31,134,11,surf);each(5,k=>badge(at(k-2),20,36+26*k,24,6));T(ix,81,37,10,mut);icon(i,81,78,40,hi);T(name,81,117,13,fg,86,1);T('OK mở',81,141,10,mut);break
case 5:circle(48,64,81,51,(k,x,y)=>{let r=k%6?47:41;line(x,y,64+(x-64)*r/51,81+(y-81)*r/51,k<=i*6?hi:mut)});circle(8,64,81,51,(k,x,y)=>{if(k==i)rect(x-4,y-4,8,8,4,hi)});icon(i,64,70,30,fg);T(ix,64,101,11,hi);title(146);break
case 6:rect(5,23,118,75,10,ac);icon(i,30,49,30,ink);T(ix,94,45,10,ink);txt(name,80,15,ink,13,'left',104,1);row(at(1),103);row(at(2),131);break
case 7:each(9,k=>{let x=25+39*(k%3),y=41+37*Math.floor(k/3);if(k==4)T(ix,x,y,9,mut);else badge(k>4?k-1:k,x,y,34,8)});title(146);break
case 8:line(19,28,19,152,mut);each(5,k=>{let a=at(k-2),y=36+k*26;badge(a,19,y,22);txt(home[a],y,k==2?13:10,k==2?fg:mut,37,'left',87,k==2);if(k==2)rect(38,y+10,35,2,1,hi)});break
case 9:rect(8,25,112,104,9,ac);T('PRIVATEKEY',51,39,10,ink);T(num(i),103,39,11,ink);icon(i,64,70,32,ink);each(14,k=>rect(12+k*8,92,4,1,0,ink));[8,120].forEach(x=>rect(x-5,87,10,10,5,bg));T(name,64,111,14,ink,104,1);T('↓  '+home[at(1)],64,145,10,mut);break
case 10:each(8,k=>{let y=28+k*17;if(k==i)rect(3,y-8,122,16,3,ac);T(num(k),16,y,9,k==i?ink:mut);txt(home[k],y,10,k==i?ink:fg,31,'left',92,k==i)});break
case 11:ring(121,87,82,surf);circle(5,121,87,82,(k,x,y)=>badge(at(k-2),x,y,k==2?36:24),Math.PI+.72,-.36);T(ix,93,67,10,mut);T(name,93,89,12,fg,65,1);T('OK mở',94,109,9,hi);break
case 12:each(4,k=>row(at(k),24+k*33,4+k*7,120-k*7,29,10));break
case 13:T(ix,64,32,10,mut);each(3,k=>{let x=64+(k-1)*47;rect(x-(k==1?25:15),k==1?45:55,k==1?50:30,k==1?71:51,9,k==1?ac:surf);icon(at(k-1),x,80,k==1?32:20,k==1?ink:mut)});title(133);dots(149);break
case 14:each(4,k=>{let x=64+[0,43,0,-43][k],y=78+[-40,0,40,0][k];line(64,78,x,y,mut);badge(at([-2,1,2,-1][k]),x,y,27,7)});badge(i,64,78,45);title(146);break
case 15:rect(6,24,116,130,9,surf);rect(6,24,116,23,7,ac);T('PrivateKey',47,36,11,ink,77,1);T(ix,100,36,9,ink);each(3,k=>{let a=at(k-1),y=66+k*34;icon(a,22,y,17,k==1?hi:mut);txt(home[a],y,12,k==1?fg:mut,36,'left',82,k==1);if(k==1)rect(8,y-10,3,20,1,hi)});break
case 16:icon(i,64,55,39,hi);title(94);line(8,118,120,118,mut);each(8,k=>rect(5+k*16,118-(k==i?9:3),6,k==i?18:6,3,k==i?hi:mut));T(ix,64,145,10,mut);break
case 17:txt(num(i),56,48,hi,5,'left',74,1);icon(i,103,52,28,fg);rect(7,85,114,2,0,hi);txt(name,107,18,fg,6,'left',116,1);txt('↓  '+home[at(1)],139,11,mut,7,'left',113);break
case 18:rect(5,23,74,83,9,ac);icon(i,42,52,32,ink);T(label,42,88,12,ink,69,1);badge(at(1),103,42,38,9);badge(at(2),103,87,38,9);row(at(3),112,5,117,23);T(name,64,148,11,fg,116,1);break
case 19:each(4,k=>ring(64,77,29+k*7,k==0?hi:surf));icon(i,64,77,34,fg);rect(46,117,36,15,7,ac);T(ix,64,125,9,ink);title(147);break
case 20:rect(4,22,26,134,5,ac);g.save();g.translate(17,89);g.rotate(-Math.PI/2);T('PRIVATEKEY   /   '+num(i),0,0,10,ink);g.restore();each(4,k=>{let y=39+k*33;txt(home[at(k)],y,k?10:12,k?mut:fg,37,'left',86,!k);rect(37,y+13,82,1,0,k?surf:hi)});break
case 21:each(8,k=>badge(k,19+k%4*30,43+32*Math.floor(k/4),27,5));rect(5,99,118,55,7,surf);icon(i,24,126,23,hi);T(name,80,117,12,fg,79,1);T(ix,80,137,10,mut);break
case 22:each(5,k=>{let y=34+k*27;if(k==2)rect(4,y-15,120,30,15,ac);T(home[at(k-2)],64,y,[9,11,14,11,9][k],k==2?ink:mut,108,k==2)});break
case 23:g.drawImage(logo,7,21,39,39);T('PHANTOM',84,36,11,fg,75,1);T('O R I G I N',84,51,9,mut);rect(6,65,116,1,0,hi);icon(i,23,94,25,hi);T(name,81,94,12,fg,82,1);each(8,k=>{let x=11+15*k;if(i==k)rect(x-7,121,14,23,4,ac);T(k+1,x,133,10,k==i?ink:mut)});break
}}

menus[23]=styles24
function draw(t=0){if(!c?.isConnected)return;
let white=light(D.bg)>150
bg=D.bg;fg=D.fg;mut=D.mut;surf=D.surf;ac=D.ac;hi=D.hi
let green=white?'#086c35':'#22c55e',red=white?'#b41929':'#ef4444',gold=white?'#815400':'#d4af37',blue=white?'#184daf':'#579aff',cyan=white?'#006577':'#06b6d4'
let l=ac.slice(1).match(/../g).reduce((z,h,k)=>z+[.2126,.7152,.0722][k]*Math.pow((parseInt(h,16)/255+.055)/1.055,2.4),0)
ink=light(ac)<145?'#ffffff':'#000000'
rect(0,0,128,160,0,bg)
let foot=(s)=>txt(s,150,9,mut),head=(s)=>txt(s,28,12,fg,64,'center',119,1)
if(p&&D.bar){icon(1,11,9,13,fg);icon(2,28,9,12,blue);icon(3,45,9,13,cyan);icon(11,99,9,13,p==26?red:mut);icon(8,117,9,12,fg);rect(5,17,118,1,0,surf);txt(num(v),9,9,mut);rect(5,17,Math.round(118*(v+1)/24),1,0,hi)}
if(!p){let q=Math.min(1,t/2600);g.globalAlpha=Math.min(1,q*4);g.drawImage(logo,32,3,64,64);g.globalAlpha=1;txt('PrivateKey S3',76,15,fg,64,'center',120,1);txt('PHANTOM ORIGIN',92,9,gold);rect(14,106,100,4,2,white?'#bbb':'#363940');rect(14,106,100*q,4,2,hi);txt(Math.round(q*100)+'%',121,10);txt('v3.7.0',136,9,mut);foot('© Nguyễn Duy Khánh')}
else if(p==1&&v==1){for(let k=0;k<4;k++){let a=k+4*Math.floor(i/4),x=5+k%2*60,y=23+Math.floor(k/2)*59;rect(x,y,56,55,8,i==a?ac:surf);icon(a,x+28,y+19,22,i==a?ink:mut);txt(['Bảo mật','Nhập USB','Bluetooth','Wi-Fi','Cổng USB','Chủ máy','Cài đặt','Thông tin'][order()[a]],y+41,10,i==a?ink:fg,x+28,'center',51)}foot(home[i]+'  ·  '+(i+1)+'/8')}
else if(p==1&&v==2){rect(32,34,64,64,32,ac);icon(i,64,66,36,ink);icon((i+7)%8,10,66,17,mut);icon((i+1)%8,118,66,17,mut);txt(home[i],115,14,fg,64,'center',120,1);for(let k=0;k<8;k++)rect(33+k*8,132,k==i?7:4,4,2,k==i?hi:mut);foot((i+1)+' / 8    ·    OK mở')}
else if(p==1&&v>2)layout()
else if(menus[p]){let a=menus[p],start=Math.max(0,Math.min(i-1,a.length-4));txt(p==1?'PrivateKey':titles[p],30,12,fg,6,'left',89,1);txt((i+1)+'/'+a.length,30,10,mut,121,'right');a.slice(start,start+4).forEach((s,k)=>{let y=43+k*29,m=start+k,h=m==i,f=h?ink:fg;rect(4,y,117,26,6,h?ac:surf);if(p==1||p==8||p==15){icon(p==1?m:m?5:13,17,y+13,15,h?ink:m==0?gold:mut);txt(s,y+13,11,f,30,'left',h?76:87,h)}else txt(s,y+13,11,f,10,'left',h?96:105,h);if(h)txt('›',y+12,16,ink,113)});if(a.length>4){rect(124,43,2,113,1,surf);rect(124,43+Math.round(start*113/a.length),2,452/a.length,1,hi)}}
else if(p==2){icon(8,64,34,21,gold);txt(titles[p],55,14,fg,64,'center',119,1);for(let k=0;k<6;k++){let x=24+16*k;if(v%3==0)ring(x,75,4,k==n?hi:mut);else if(v%3==1)rect(x-6,81,12,2,1,k==n?hi:mut);else{rect(x-6,69,12,12,3,k==n?hi:mut);rect(x-5,70,10,10,2,bg)}if(k<n)rect(x-4,71,8,8,4,fg)}rect(45,87,38,34,8,ac);txt(n==6?'OK':digit,105,n==6?17:25,ink);txt('Còn '+tries+' lượt thử',134,10);foot(n==6?'Giữ OK để gửi':'↑ ↓ Đổi  ·  OK chọn')}
else if([3,4,5,6,26,27,28,29,30].includes(p)){let f=p==5?green:[6,26,27].includes(p)?red:hi;head('Vân tay');if(v%4==0)ring(64,77,33+Math.sin(t/350),f)
else if(v%4==1){rect(30,43,68,68,13,f);rect(32,45,64,64,12,bg)}
else if(v%4==2){for(let k=0;k<32;k++){let a=k*Math.PI/16;rect(63+33*Math.cos(a),76+33*Math.sin(a),2,2,1,f)}}
else for(let x of [30,96])for(let y of [43,109]){rect(x,y==43?y:y-12,2,14,1,f);rect(x==30?x:x-12,y,14,2,1,f)};icon(p==5?9:p==6?10:p==27?8:11,64,77,48,[5,6,27].includes(p)?f:fg);if(p==4)rect(39,55+(t/16)%45,50,2,1,f);txt(titles[p],127,13,[5,6].includes(p)?f:fg,64,'center',121,1);foot(p==6?'OK thử lại':p==3?'OK mô phỏng quét':'Giữ OK để quay lại')}
else if(p==14){g.drawImage(logo,46,18,36,36);txt('PHANTOM ORIGIN',60,10,gold);txt('PrivateKey S3',76,14,fg,64,'center',120,1);['v3.7.0  ·  ESP32-S3','Flash 16 MB  ·  RAM 92 KB','ZW111  ·  Sẵn sàng','USB  /  BLE  /  Wi-Fi'].forEach((s,k)=>txt(s,94+13*k,9));foot('© 2026 Nguyễn Duy Khánh')}
else if(p==10){head('Wi-Fi Dashboard');['PrivateKey-Lab','Mã tạm  ·  DEMO1234','192.168.4.1','2 máy   ·   08:42','Kho đã khóa'].forEach((s,k)=>txt(s,51+k*19,k==2?14:11,k==2?cyan:fg));foot('OK xem thiết bị')}
else{
let data={
7:[0,'FIDO2','Chờ yêu cầu','USB đã kết nối','OK xác thực'],24:[0,'Xác thực','example.org','Cần vân tay','OK tiếp tục'],41:[0,'Đăng ký khóa','example.org','Cần vân tay','OK tiếp tục'],
17:[ble?2:1,accounts[account],ble?'BLE · Laptop DK':'USB · Laptop DK','Caps Lock tắt','OK bắt đầu'],19:[2,'Ghép nối','482 106','Laptop · DK','OK xác nhận'],21:[3,'Ngắt kết nối?',menus[20][client],'Chỉ phiên này','OK ngắt'],39:[3,'Chặn máy?',menus[20][client],'Chỉ phiên này','OK chặn'],31:[12,'AutoType',mode==3?'Chờ xác nhận':'Đang gửi phím',ble?'Bluetooth':'USB',mode==3?'OK tiếp tục':'Giữ OK hủy'],32:[2,'Bluetooth','HID sẵn sàng','Laptop · DK','OK chọn tài khoản'],34:[1,'USB','HID sẵn sàng','Đã kết nối','OK tiếp tục'],40:[2,'Bluetooth','Đã kết nối','Đang chờ HID','OK xem HID']
}[p]||[[18,38,43,44].includes(p)?9:10,'PrivateKey S3',titles[p],p==18?'Kiểm tra máy nhận':'','OK quay lại']
head(data[1]);let f=data[0]==9?green:data[0]==10?red:data[0]==2?blue:data[0]==1?cyan:gold;if([7,24,41].includes(p)){f=hi;if(v%4==1){rect(7,42,114,49,7,surf);txt('FIDO2',65,60,12,fg,64,'left',52,1);txt('USB',65,75,10,mut,64,'left');icon(0,33,66,33,f)}else{if(v%4==2)ring(64,67,25,f);if(v%4==3){rect(6,66,31,2,1,f);rect(91,66,31,2,1,f)}icon(0,64,67,36,f)}}else icon(data[0],64,67,38,f);txt(data[2],103,p==19?22:14,fg,64,'center',119,1);txt(data[3],124,10,mut);foot(data[4])}
let buf=g.getImageData(0,0,128,160),d=buf.data;for(let k=0;k<d.length;k+=4){for(let h=0;h<3;h++){let a=h==1?63:31;d[k+h]=Math.round(d[k+h]*a/255)*255/a}}g.putImageData(buf,0,0)
}
function show(a,k=0,fixed=false){clearTimeout(tm);p=a;i=k;manual=fixed;started=performance.now();if($("screen"))$("screen").value=a;let help=p==2?'↑ tăng, ↓ giảm, OK chọn. Giữ ↑ xóa, giữ ↓ hủy, giữ OK gửi khi đủ 6 số. Mô phỏng chỉ đếm số vị trí đã nhập.':'Dùng ↑ ↓ và Enter hoặc ba nút bên dưới màn hình. Giữ OK 1,5 giây để lùi một cấp. Chọn màn hình để xem riêng từng trạng thái.';draw(fixed?1200:0);if(!fixed){if(!p)tm=setTimeout(()=>stack.length?back():jump(1),2900);if(p==4)tm=setTimeout(()=>show(outcome?5:6),1200);if(p==31&&mode!=3)tm=setTimeout(()=>show(18),1600)}}
function go(a,k=0){stack.push([p,i]);show(a,k)}
function jump(a,f=false){stack=[];digit=n=0;tries=3;ble=a==15;account=mode=client=0;show(a,0,f)}
function back(){if(stack.length)show(...stack.pop());else if(p!=1)jump(1)}
function scan(ok){outcome=ok;if(p!=4)stack.push([p,i]);show(4)}
function press(k,long){
if(p==2){if(long){if(k==0)n=Math.max(0,n-1);if(k==1)back();if(k==2&&n==6){n=digit=0;show(38)}}else if(n<6){if(k==2){n++;digit=0}else digit=(digit+(k?9:1))%10}draw();return}
if(long){if(k==2){if(p==31)show(25);else back()}return}
if(k<2){if(menus[p]){let m=menus[p].length;show(p,(i+(k?1:m-1))%m);c.animate([{transform:'translateY('+(k?2:-2)+'px)'},{transform:'none'}],[0,220,160,100][D.speed])}return}
let dest={1:[7,8,9,10,11,12,13,14],9:[15,32,19,15,33,-1],11:[34,34,-1],12:[3,2,-1],13:[23,22,0,14,-2],42:[21,39,-1]}[p]?.[p===1?order()[i]:i]
if(dest!=null){if(dest==-1)return back();if(dest==-2){pick(0);return}if(dest==2)n=digit=0;return go(dest)}
if(p==37){n=digit=0;return show(2)}if(p==23){return pick(i)}if(p==22){return pick(i)}
if(p==3||p==30){outcome=true;return show(4)}
if(p==8||p==15){ble=p==15;account=i;return go(16)}
if(p==16){mode=i;return go(17)}
if(p==20){client=i;return go(42)}
if(p==31&&mode==3)return show(18);if(p==31)return
let a={6:3,7:24,10:20,17:31,19:40,21:43,24:3,28:3,29:3,32:15,33:40,39:44,40:32,41:3}[p];if(a!=null)go(a);else back()
}
