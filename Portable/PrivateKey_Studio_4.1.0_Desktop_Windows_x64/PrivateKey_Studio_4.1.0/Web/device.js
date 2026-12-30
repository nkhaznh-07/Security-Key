// © 2026 Nguyễn Duy Khánh
const nativeMode=location.origin==='https://studio.invalid'&&!!window.chrome?.webview
let serial4=0
const inflight=new Map()
if(nativeMode)chrome.webview.addEventListener('message',e=>{
 const {id,result}=e.data
 const cb=inflight.get(id)
 if(cb){inflight.delete(id);cb(result)}
})
function send4(path,body){
 return new Promise((resolve,reject)=>{
  const id=++serial4
  const timer=setTimeout(()=>{inflight.delete(id);reject(Error("Mất phản hồi. Kiểm tra TFT trước khi thử lại."))},200000)
  inflight.set(id,x=>{clearTimeout(timer);resolve(x)})
  try{chrome.webview.postMessage(JSON.stringify({id,path,raw:JSON.stringify(body)}))}
  catch(err){clearTimeout(timer);inflight.delete(id);reject(err)}
 })
}

const device={connected:false,version:'—',locked:true,link:'',counts:{},exists:true}
let pending=false,trialTimer,viewId=0
function safe(s){let el=document.createElement('span');el.textContent=s;return el.innerHTML}
function linkText(){return device.connected?device.link+(device.locked?' · Đã khóa':' · Kho mở'):nativeMode?'Chưa kết nối':'Ngoại tuyến'}
function offline(){modal('Tính năng chưa hỗ trợ','<p>Chức năng này chưa có API trong firmware 3.7.0. Dùng bộ nạp Windows riêng để cập nhật hoặc sao lưu flash.</p>')}
async function digest(file){return [...new Uint8Array(await crypto.subtle.digest('SHA-256',await file.arrayBuffer()))].map(n=>n.toString(16).padStart(2,'0')).join('')}
function resetLink(drop){
 device.locked=true;device.counts={}
 if(drop)Object.assign(device,{connected:false,version:'—',link:''})
 clearTimeout(trialTimer);goPage(1)
}
async function request(path,body=null){
 if(!nativeMode)throw Error('Mở BUILD_AND_OPEN.bat trên Windows để kết nối. HTML riêng chỉ dùng ngoại tuyến.')
 const x=await send4(path,body)
 if(!x.ok){
  if(x.connected===false&&device.connected)resetLink(true)
  else if(x.unlocked===false&&!device.locked)resetLink(false)
  throw Error(x.error||'Không đọc được phản hồi')
 }
 if(Array.isArray(x.items)&&['/api/list','/api/fingers','/api/ble'].includes(path))device.counts[path]=x.items.length
 return x
}
async function task(fn){
 if(pending)return notify('Đang chờ thiết bị…')
 pending=true;document.body.classList.add('working')
 try{await fn()}catch(e){notify(e.message)}finally{pending=false;document.body.classList.remove('working')}
}
function lock(){
 if(device.locked)return notify('Kho đang khóa.')
 task(async()=>{try{await request('/api/logout',{});notify('Đã khóa kho.')}catch{notify('Phiên cục bộ đã đóng. Hãy thoát quản trị trên TFT để khóa thiết bị.')}finally{resetLink(false)}})
}
async function closeDevice(){try{await request('/close')}finally{resetLink(true)}}
async function readPorts(){
 const el=$('ports4');if(!el||!nativeMode)return
 const x=await request('/ports');el.replaceChildren(new Option('Chọn cổng COM',''))
 for(const s of x.ports)el.add(new Option(s,s))
 if(!x.ports.length)notify('Chưa thấy cổng COM. Kiểm tra cáp dữ liệu và CH343.')
}
async function certFile(f){
 if(!f)return
 const el=$('fp4'),m=f.size<4096&&(await f.text()).match(/^[ \t]*([a-f0-9]{64}|(?:[a-f0-9]{2}:){31}[a-f0-9]{2})[ \t\r]*$/im)
 el.value=m?m[1]:''
 if(!m)notify('Tệp không chứa SHA-256 hợp lệ.')
}
async function connect4(){
 let pin=$('fp4').value.replace(/[:\s-]/g,'').toUpperCase(),port=tab?'':$('ports4').value
 if(!tab&&!port)throw Error('Chọn cổng CH343 của thiết bị.')
 if(!/^[0-9A-F]{64}$/.test(pin))throw Error('Chọn dashboard_fingerprint.txt của firmware đã nạp.')
 const x=await request('/connect',{port,pin})
 Object.assign(device,{version:safe(String(x.firmware||'—')),link:port?'USB · '+port:'Wi-Fi',connected:true,exists:x.exists!==false})
 goPage(1);notify('Đã xác minh chứng chỉ thiết bị.')
}
async function open4(){
 const m=$('master4'),master=m.value;m.value=''
 if(!device.exists){
  const again=$('again4');const ok=again.value===master;again.value=''
  if(!ok||!confirm('Khởi tạo kho mới trên thiết bị trống?'))return notify('Chưa tạo kho.')
 }
 if(!master)throw Error('Nhập Master của kho.')
 await request('/api/unlock',{master,create:!device.exists})
 device.locked=false;device.exists=true;goPage(0);notify('Đã mở kho.')
}
function applySkin(op){
 if(device.locked)return goPage(1)
 task(async()=>{
  if(op<0&&dirty&&!confirm('Thay các thay đổi đang chỉnh bằng cấu hình trên thiết bị?'))return
  const code=op===0||op===1?encode().slice(4):codes[0]
  const r=await request('/api/skin',op<0?null:{skin:code,action:op})
  clearTimeout(trialTimer)
  if(op<0){let next=parse(r.skin);saved='PK1:'+r.skin.toUpperCase();change(next)}
  if(op===1){saved='PK1:'+code;statusLine()}
  if(op===0)trialTimer=setTimeout(()=>notify('Đã hết thời gian xem thử.'),15000)
  notify(op<0?'Đã đọc giao diện.':op===0?'Xem thử trên TFT trong 15 giây.':op===1?'Đã lưu. Thoát quản trị để mở menu.':'Đã hủy xem thử.')
 })
}
if(nativeMode){
 setInterval(async()=>{if(!pending)try{let x=await request('/ping');if(!pending&&((device.connected&&!x.connected)||(!device.locked&&!x.unlocked)))resetLink(!x.connected)}catch{if(!pending&&device.connected){resetLink(true);notify('Mất kết nối Studio. Mở lại ứng dụng.')}}},15000)
}
