function manage(root,which){
root.innerHTML="<style>section{background:var(--panel);padding:18px;border:1px solid var(--line);border-radius:16px;margin-top:16px}label{display:block;font-size:13px;color:var(--muted);margin:12px 0 5px}input,select,button{font:inherit;border-radius:9px;padding:12px;border:1px solid var(--line)}input,select{width:100%;background:var(--bg);color:#eff6fc}button{background:var(--accent);color:#0c292b;font-weight:650;border:0;cursor:pointer}button.secondary{background:#25384a;color:#ebf4ff}button.danger{background:#482b38;color:#ffc8d1}button:disabled{opacity:.45}button:active{transform:translateY(1px)}.row{display:flex;align-items:center;gap:8px;flex-wrap:wrap}.row>*{flex:1}.item{padding:14px 0;border-bottom:1px solid var(--line);overflow-wrap:anywhere}.item:last-child{border:0}.item strong{display:block;font-size:17px}.item .sub{font-size:13px;color:var(--muted);margin:5px 0 12px}#msg{padding:12px 0;min-height:25px;white-space:pre-wrap;overflow-wrap:anywhere;color:var(--accent)}[hidden]{display:none!important}dialog{max-width:min(440px,92vw);background:var(--panel);color:#eff6fc;border:1px solid var(--line);border-radius:15px;padding:20px}dialog::backdrop{background:#0009}p{line-height:1.45}#search{margin:3px 0 12px}.grid{display:grid;grid-template-columns:1fr 1fr;gap:8px}@media(max-width:400px){.row>*{min-width:110px}.grid{grid-template-columns:1fr}}\n:host{display:block;--accent:var(--rose);font:14px/1.5 'Segoe UI',I,sans-serif;color:var(--text)}\n*{box-sizing:border-box}section,dialog,.item{color:var(--text);background:var(--panel);border:1px solid var(--line);border-radius:14px;padding:20px}section{margin:0 0 16px}h2{font-size:18px;margin:0 0 12px}h3{font-size:15px}\n.item{background:var(--card);margin:8px 0;padding:14px}.muted,small,.sub,label{color:var(--sub)}\ninput,select,textarea,button{font:inherit;color:var(--text);background:var(--raised);border:1px solid var(--line);border-radius:9px;padding:10px}\nbutton{background:var(--act);color:white;font-weight:600;cursor:pointer}button.secondary{background:var(--raised);color:var(--text)}button.danger{color:var(--err);background:var(--sel)}button:disabled{opacity:.5}\ndialog{width:min(500px,92vw);max-height:85vh;overflow:auto}dialog::backdrop{background:#0009}button:hover{filter:brightness(1.15)}\n[hidden]{display:none!important}#items,#bioItems{display:grid;grid-template-columns:repeat(auto-fit,minmax(min(320px,100%),1fr));gap:12px}\n</style><section id=\"vault\" hidden><div class=\"row\"><h2>Tài khoản <small id=\"count\"></small></h2><button class=\"secondary\" hidden id=\"lock\">Đăng xuất</button></div><input id=\"search\" type=\"search\" placeholder=\"Tìm tên, website, username\"><div id=\"items\"></div><p><button id=\"add\">+ Thêm tài khoản</button> <button id=\"refresh\" class=\"secondary\">Làm mới</button></p><p class=\"muted\">Dashboard quản lý tài khoản, Passkey và vân tay; không tự gõ mật khẩu từ xa. Để tự nhập, thoát Wi-Fi, nhấn OK về MAIN MENU rồi chọn AUTO TYPE trên TFT. Tắt Wi-Fi bằng UP giữ tại màn hình chính AP.</p></section>\n<section id=\"localPin\" hidden><h2>PIN AutoType 6 số</h2><p id=\"localPinState\" class=\"muted\">Đang kiểm tra...</p><p class=\"muted\">PIN này chỉ mở kho trên TFT cùng vân tay ZW111, khác PIN FIDO. Không nhập Master Password trên TFT. PIN ngắn giảm bảo vệ nếu flash bị sao chép; thiết bị thử nghiệm chưa bật Secure Boot/Flash Encryption. Chỉ bật nếu chấp nhận rủi ro này.</p>\n<form id=\"localPinForm\"><label for=\"pinMaster\">Nhập lại Master Password</label><input id=\"pinMaster\" type=\"password\" maxlength=\"96\" autocomplete=\"off\" required>\n<label for=\"localPinNew\">PIN mới (đúng 6 chữ số)</label><input id=\"localPinNew\" type=\"password\" inputmode=\"numeric\" pattern=\"[0-9]{6}\" minlength=\"6\" maxlength=\"6\" autocomplete=\"new-password\" required>\n<label for=\"localPinRepeat\">Nhập lại PIN mới</label><input id=\"localPinRepeat\" type=\"password\" inputmode=\"numeric\" pattern=\"[0-9]{6}\" minlength=\"6\" maxlength=\"6\" autocomplete=\"new-password\" required>\n<label style=\"display:flex;align-items:center;gap:8px\"><input id=\"pinRisk\" type=\"checkbox\" style=\"width:auto\" required> Tôi hiểu giới hạn bảo mật khi bật PIN 6 số.</label>\n<p class=\"row\"><button type=\"submit\">Đặt / đổi PIN</button><button type=\"button\" class=\"danger\" id=\"disablePin\">Tắt PIN</button></p></form></section>\n<section id=\"fingerprints\" hidden><div class=\"row\"><h2>Vân tay ZW111 <small id=\"bioCount\"></small></h2><button id=\"bioRefresh\" class=\"secondary\">Làm mới</button></div>\n<p class=\"muted\">Vân tay chính được dùng cho FIDO, AutoType và mở Wi-Fi. Vân tay phụ chỉ dùng kiểm tra hoặc chọn làm chính. Mẫu vân tay ở trong cảm biến; Dashboard chỉ quản lý tên và ID.</p>\n<div id=\"bioItems\"></div>\n<p class=\"row\"><button id=\"bioAdd\">+ Thêm vân tay</button><button id=\"bioTest\" class=\"secondary\">Quét kiểm tra</button></p>\n</section><section id=\"lamp\" hidden><h2>Đèn ZW111</h2>\n<p class=\"muted\">Lưu từng trạng thái trước khi chuyển. Ở Bình thường, chọn Tắt hoặc một màu để bật tùy chỉnh. Kết quả hiển thị tối đa khoảng 1 giây.</p>\n<label>Trạng thái<select id=\"ls367\"><option value=\"0\">Bình thường</option><option value=\"1\">Chờ quét</option><option value=\"2\">Quét thành công</option><option value=\"3\">Quét thất bại</option></select></label>\n<label>Màu đèn<select id=\"lc\"></select></label>\n<label>Hiệu ứng<select id=\"lf\"></select></label>\n<label>Màu cuối khi thở<select id=\"le\"></select></label>\n<label>Chu kỳ × 0,1 giây (0 = mặc định)<input id=\"lp\" type=\"number\" min=\"0\" max=\"100\" required value=\"0\"></label>\n<label>Số lần lặp (0 = liên tục)<input id=\"ln\" type=\"number\" min=\"0\" max=\"255\" required value=\"0\"></label>\n<button type=\"button\" id=\"lightSave\">Lưu đèn ZW111</button>\n<p id=\"bioResult\" class=\"muted\" role=\"status\"></p>\n</section>\n<dialog id=\"bioEditor\"><h2 id=\"bioTitle\">Vân tay</h2><form id=\"bioForm\">\n<div id=\"bioNameWrap\"><label for=\"bioName\">Tên vân tay (tối đa 32 byte UTF-8)</label><input id=\"bioName\" maxlength=\"32\" autocomplete=\"off\"></div>\n<label for=\"bioPin\">PIN AutoType 6 số hiện tại</label><input id=\"bioPin\" type=\"password\" inputmode=\"numeric\" pattern=\"[0-9]{6}\" minlength=\"6\" maxlength=\"6\" autocomplete=\"off\" required>\n<p class=\"muted\" id=\"bioHelp\">Sau khi gửi, giữ OK trên TFT để xác nhận, quét vân tay chính hiện tại, sau đó làm theo hướng dẫn trên TFT.</p>\n<p class=\"row\"><button type=\"button\" id=\"bioCancel\" class=\"secondary\">Hủy</button><button type=\"submit\" id=\"bioSubmit\">Bắt đầu</button></p></form></dialog>\n<section id=\"quick\" hidden><h2>Truy cập nhanh • 13 thao tác</h2><p class=\"muted\">Menu chính: UP/DOWN di chuyển, OK chọn. Phím tắt chỉ tại menu chính. Nhấn 2–3 lần (280 ms mỗi khoảng), giữ 1,5 giây hoặc nhấn đồng thời 2–3 nút rồi nhả.</p>\n<form id=\"quickForm\"><h3>Nhấn đúp</h3><div class=\"grid\"><div><label>UP nhấn đúp</label><select id=\"q0\"></select></div><div><label>DOWN nhấn đúp</label><select id=\"q1\"></select></div><div><label>OK nhấn đúp</label><select id=\"q2\"></select></div></div><h3>Nhấn ba lần</h3><div class=\"grid\"><div><label>UP nhấn ba lần</label><select id=\"q9\"></select></div><div><label>DOWN nhấn ba lần</label><select id=\"q10\"></select></div><div><label>OK nhấn ba lần</label><select id=\"q11\"></select></div></div><h3>Nhấn giữ</h3><div class=\"grid\"><div><label>UP giữ</label><select id=\"q3\"></select></div><div><label>DOWN giữ</label><select id=\"q4\"></select></div><div><label>OK giữ</label><select id=\"q5\"></select></div></div><h3>Tổ hợp nút</h3><div class=\"grid\"><div><label>UP + DOWN</label><select id=\"q6\"></select></div><div><label>UP + OK</label><select id=\"q7\"></select></div><div><label>DOWN + OK</label><select id=\"q8\"></select></div><div><label>UP + DOWN + OK</label><select id=\"q12\"></select></div></div>\n<label>Tài khoản yêu thích (phím tắt)</label><select id=\"qFavorite\"></select>\n<p class=\"muted\">Cài chế độ nhập cho từng tài khoản. Sửa hoặc xóa tài khoản sẽ bỏ gán của slot đó; cần chọn lại để tránh nhập nhầm.</p><div id=\"qModes\"></div>\n<p class=\"row\"><button id=\"qSave\" type=\"submit\" disabled>Lưu truy cập nhanh</button><button id=\"qLoad\" type=\"button\" class=\"secondary\">Tải lại</button></p></form></section>\n<section id=\"ble\" hidden><h2>Bluetooth AutoType</h2><p class=\"muted\">TFT → Bluetooth → Ghép nối mới (không nhập tài khoản). Sau đó vào Bluetooth → Nhập BLE hoặc Nhập khách. Khách không yêu cầu lưu bond. Danh sách hiển thị địa chỉ Bluetooth; xóa cần giữ OK và vân tay. Dashboard không nhập mật khẩu.</p><button id=\"bleLoad\" class=\"secondary\">Tải thiết bị đã ghép nối</button><div id=\"bleItems\"></div></section>\n<section id=\"startup\" hidden>\n<h2>Khởi động và tên thiết bị</h2><p class=\"muted\">Đổi tên, logo và màu TFT. Cấu hình lưu trên thiết bị, áp dụng lần bật nguồn sau.</p>\n<style>\n.boot-grid{display:grid;grid-template-columns:minmax(150px,1fr) minmax(220px,1.5fr);gap:16px;align-items:start}\n@media(max-width:510px){.boot-grid{grid-template-columns:1fr}}\n.boot-preview{width:192px;height:240px;padding:19px 8px 10px;margin:4px auto 12px;display:flex;flex-direction:column;align-items:center;text-align:center;justify-content:space-between;border-radius:8px;border:3px solid #3dffff;background:#081021;color:white;overflow:hidden}\n.boot-preview strong,.boot-preview small{max-width:100%;overflow:hidden;white-space:nowrap;text-overflow:ellipsis}.boot-preview small{color:inherit}.boot-preview canvas{width:72px;height:72px;image-rendering:pixelated}\n.boot-preview .progressbar{width:92%;height:7px;border-radius:4px;background:currentColor}.boot-preview .progressbar span{display:block;width:64%;height:100%;border-radius:4px;background:#3dffff}\n.boot-colors{display:grid;grid-template-columns:1fr 1fr;gap:10px}.boot-colors input{height:42px;padding:4px}\n</style>\n<div class=\"boot-grid\"><div><div id=\"splashPreview\" class=\"boot-preview\"><canvas id=\"previewLogo\" width=\"24\" height=\"24\"></canvas><strong id=\"previewTitle\">PRIVATEKEY S3</strong><small id=\"previewSub\">Bảo mật cá nhân</small><div class=\"progressbar\"><span id=\"previewProgress\"></span></div><small>© Nguyễn Duy Khánh · V3.7.0</small></div><p class=\"muted\" style=\"text-align:center\">Xem trước mô phỏng TFT</p></div>\n<form id=\"startupForm\">\n<label>Tên thiết bị · BLE, Wi-Fi, USB và TFT<input id=\"dev368\" maxlength=\"15\" placeholder=\"Để trống để dùng tên mặc định\"></label>\n<small>Tối đa 15 ký tự Latin không dấu, số, dấu cách, - hoặc _. Tên phát công khai sau khi khởi động lại.</small>\n<div class=\"boot-colors\"><label>Thử ba màu<select id=\"rgb368\"><option value=\"1\">Bật · 250 ms/màu</option><option value=\"0\">Tắt</option></select></label>\n<label>Logo (giây)<input id=\"sec368\" type=\"number\" min=\"0\" max=\"15\" required value=\"5\"></label></div>\n<small>0 giây để bỏ qua logo. Thử RGB hoạt động độc lập.</small>\n<label>Thanh tiến trình<select id=\"auto368\"><option value=\"1\">Tự phối màu đối lập</option><option value=\"0\">Tự chọn hai màu</option></select></label>\n<div class=\"boot-colors\"><label>Đã chạy<input type=\"color\" id=\"fill368\" value=\"#39ceff\"></label><label>Còn lại<input type=\"color\" id=\"track368\" value=\"#000000\"></label></div>\n<small id=\"warning368\" role=\"status\"></small><label for=\"startupTitle\">Tên (tối đa 18 ký tự)</label><input id=\"startupTitle\" maxlength=\"36\" required><label for=\"startupSub\">Dòng phụ (tối đa 20 ký tự)</label><input id=\"startupSub\" maxlength=\"40\">\n<label for=\"startupTheme\">Phối màu</label><select id=\"startupTheme\"><option value=\"0\">Cyan đêm</option><option value=\"1\">Ngọc lục bảo</option><option value=\"2\">Vàng hổ phách</option><option value=\"3\">Hồng tím</option><option value=\"4\">Tím lavender</option><option value=\"5\">Cam hoàng hôn</option><option value=\"6\">Đỏ san hô</option><option value=\"7\">Xanh mint</option><option value=\"8\">Bạc titan</option><option value=\"9\">Trắng đen</option><option value=\"10\">Xanh chanh</option><option value=\"11\">Xanh đại dương</option><option value=\"12\">Tự chọn màu</option><option value=\"13\">Phantom Origin</option><option value=\"14\">Cyber Security</option><option value=\"15\">Minimal Dark</option><option value=\"16\">Minimal Light</option><option value=\"17\">Midnight Blue</option><option value=\"18\">Luxury Gold</option><option value=\"19\">Cyberpunk</option><option value=\"20\">Terminal Hacker</option><option value=\"21\">Military Tactical</option><option value=\"22\">Ocean Glass</option><option value=\"23\">Retro Pixel</option><option value=\"24\">Pure OLED</option><option value=\"25\">Crimson Guard</option><option value=\"26\">Arctic Security</option><option value=\"27\">Material UI</option><option value=\"28\">Amber Vault</option><option value=\"29\">Neon Matrix</option><option value=\"30\">Royal Purple</option><option value=\"31\">Industrial</option><option value=\"32\">Monochrome Pro</option></select>\n<div class=\"boot-colors\"><div><label for=\"bootAccent\">Màu nhấn</label><input id=\"bootAccent\" type=\"color\" value=\"#3dffff\"></div><div><label for=\"bootBg\">Màu nền</label><input id=\"bootBg\" type=\"color\" value=\"#081021\"></div></div>\n<label for=\"bootLogo\">Logo</label><select id=\"bootLogo\"><option value=\"0\">Khóa</option><option value=\"1\">Chìa khóa</option><option value=\"2\">Vân tay</option><option value=\"3\">Wi-Fi</option><option value=\"4\">Chủ sở hữu</option><option value=\"5\">Dấu xác nhận</option><option value=\"6\">Ảnh của tôi</option></select>\n<div id=\"logoFileWrap\" hidden><label for=\"logoFile\">Ảnh PNG / JPG / WebP (tối đa 5 MB)</label><input id=\"logoFile\" type=\"file\" accept=\"image/png,image/jpeg,image/webp\"><p class=\"muted\">Ảnh thu nhỏ 24×24 RGB565, hiển thị 48×48 trên TFT; PNG trong suốt được giữ dạng 1-bit. Nên chọn logo đơn giản, rõ nét.</p></div>\n<p class=\"row\"><button type=\"submit\">Lưu khởi động</button><button type=\"button\" class=\"secondary\" id=\"startupDefault\">Mặc định</button></p></form></div></section>\n<section id=\"passkeys\" hidden><h2>Passkey FIDO</h2><p class=\"muted\">Kho riêng (128 vị trí). Chỉ quản lý Passkey discoverable tạo từ bản 2.6.0. Nhập PIN FIDO sau khi xác minh chứng chỉ HTTPS.</p>\n<form id=\"rkForm\"><label for=\"fidoPin\">PIN Security Key</label><input id=\"fidoPin\" type=\"password\" maxlength=\"63\" autocomplete=\"off\" required><p><button type=\"submit\">Mở kho Passkey</button></p></form>\n<div id=\"rkList\" hidden><div id=\"rkItems\"></div><div class=\"row\"><button id=\"rkPrev\" class=\"secondary\">Trang trước</button><span id=\"rkPage\"></span><button id=\"rkNext\" class=\"secondary\">Trang sau</button></div></div></section>\n<dialog id=\"editor\"><h2 id=\"editTitle\">Thêm tài khoản</h2><form id=\"editForm\"><label for=\"name\">Tên hiển thị (tối đa 32 byte UTF-8)</label><input id=\"name\" required maxlength=\"32\"><label for=\"site\">Website / ứng dụng</label><input id=\"site\" required maxlength=\"96\"><label for=\"user\">Tên đăng nhập</label><input id=\"user\" required maxlength=\"96\" autocomplete=\"off\"><label for=\"password\">Mật khẩu</label><input id=\"password\" type=\"password\" maxlength=\"96\" autocomplete=\"new-password\"><small id=\"passHelp\"></small><p class=\"row\"><button type=\"button\" id=\"cancelEdit\" class=\"secondary\">Hủy</button><button type=\"submit\">Lưu</button></p></form></dialog>";
const $=id=>root.getElementById(id);let token='',exists=false,items=[],editing=-1,revision=1,rkRevision=1,editRevision=1,busy=false;
const api=request,status=notify;async function run(fn){await task(fn)}
function node(tag,txt,cls){const n=document.createElement(tag);n.textContent=txt;if(cls)n.className=cls;return n}
function btn(txt,cls,fn){let b=node('button',txt,cls);b.type='button';b.onclick=fn;return b}
function render(){const q=$('search').value.toLowerCase();$('count').textContent=items.length+'/16';const box=$('items');box.replaceChildren();for(const e of items){if(![e.name,e.site,e.user].join(' ').toLowerCase().includes(q))continue;const d=node('div','','item');d.append(node('strong',e.name),node('div',e.site+' • '+e.user,'sub'));const row=node('div','','row');row.append(btn('Sửa','secondary',()=>openEdit(e)),btn('Xóa','danger',()=>run(async()=>{if(confirm('Xóa '+e.name+'?')){await api('/api/delete',{id:e.id,revision});await refresh();status('Đã xóa.')}})));d.append(row);box.append(d)}if(!box.children.length)box.append(node('p','Không có tài khoản phù hợp.','muted'));$('add').disabled=items.length>=16}
async function refresh(){const x=await api('/api/list');items=x.items;revision=x.revision;render();$('qSave').disabled=true}
function openEdit(e){editRevision=revision;editing=e?e.id:-1;$('editTitle').textContent=e?'Sửa tài khoản':'Thêm tài khoản';for(const k of ['name','site','user'])$(k).value=e?e[k]:'';$('password').value='';$('password').required=!e;$('passHelp').textContent=e?'Để trống để giữ mật khẩu hiện tại.':'Không hiển thị lại mật khẩu đã lưu.';$('editor').showModal()}
$('refresh').onclick=()=>run(refresh);$('search').oninput=render;$('add').onclick=()=>openEdit(null);$('cancelEdit').onclick=()=>{$('editor').close();$('password').value=''};
$('editForm').onsubmit=e=>{e.preventDefault();run(async()=>{const payload={id:editing,revision:editRevision,name:$('name').value.normalize('NFC'),site:$('site').value,user:$('user').value,password:$('password').value};try{await api('/api/save',payload);$('editor').close();await refresh();status('Đã lưu mã hóa.')}finally{$('password').value=''}})};
function clearPinFields(){for(const k of ['pinMaster','localPinNew','localPinRepeat'])$(k).value='';$('pinRisk').checked=false}
async function localPinStatus(){const x=await api('/api/local-pin/status');$('localPinState').textContent=x.storage_error?'Lỗi dữ liệu PIN. Có thể đặt lại bằng Master.':x.configured?(x.remaining?'Đã thiết lập · còn '+x.remaining+' lượt thử.':'PIN bị khóa · đặt PIN mới bằng Master.'):'Chưa thiết lập PIN AutoType.';$('disablePin').disabled=!x.configured&&!x.storage_error}
$('localPinForm').onsubmit=e=>{e.preventDefault();run(async()=>{try{const pin=$('localPinNew').value,confirm=$('localPinRepeat').value;if(!/^[0-9]{6}$/.test(pin)||pin!==confirm){status('PIN phải có 6 số và khớp nhau.');return}await api('/api/local-pin/set',{master:$('pinMaster').value,pin,confirm,acceptRisk:$('pinRisk').checked});await localPinStatus();status('PIN AutoType đã được đặt. Thoát Wi-Fi và chọn AUTO TYPE.')}finally{clearPinFields()}})};
$('disablePin').onclick=()=>run(async()=>{try{if(!confirm('Tắt PIN AutoType? Không xóa tài khoản; AutoType sẽ cần đặt PIN mới.'))return;await api('/api/local-pin/disable',{master:$('pinMaster').value});await localPinStatus();status('Đã tắt PIN AutoType.')}finally{clearPinFields()}});
async function bleLoad(){const x=await api('/api/ble');const d=$('bleItems');d.replaceChildren(node('p',x.items.length+'/'+x.capacity+' thiết bị đã lưu','muted'));for(const a of x.items){const row=node('div','','item row');row.append(node('strong',a),btn('Quên thiết bị','danger',()=>run(async()=>{if(!confirm('Quên '+a+'?'))return;status('Giữ OK trên TFT, quét vân tay.');await api('/api/ble',{address:a});await bleLoad();status('Đã xóa ghép nối.')})));d.append(row)}}
$('bleLoad').onclick=()=>run(bleLoad);
const palettes=[[0x3e7f,0x0864],[0x4f4f,0x0924],[0xfda8,0x2103],[0xf81f,0x2008],[0x7bff,0x1009],[0xfd45,0x2803],[0xfacc,0x2808],[0x47fb,0x0928],[0xbdf7,0x1084],[0xffff,0],[0x97e0,0x1122],[0x05ff,0x084b],null,[45612,4161],[1969,129],[61309,4258],[8484,63422],[25951,2213],[54701,4225],[60095,6213],[32744,2113],[48723,8483],[26397,359],[65134,8454],[65535,0],[64138,8257],[9042,61343],[48607,6405],[64935,8385],[2041,163],[48319,6277],[62760,8517],[8484,57083]];
const logoIcons=[
[0x0f0,0x108,0x204,0x204,0x7fe,0x402,0x462,0x462,0x422,0x402,0x7fe,0],
[0x380,0x440,0x820,0x820,0x440,0x3f8,0x018,0x018,0x01e,0x018,0x01e,0],
[0xe07,0x801,0x0f0,0x108,0x264,0x294,0x294,0x290,0x110,0x0a0,0x801,0xe07],
[0,0x1f8,0x606,0x801,0x0f0,0x108,0x204,0x060,0x090,0,0x060,0x060],
[0x1f8,0x204,0x402,0x402,0x204,0x1f8,0,0x0f0,0x108,0x204,0x402,0x7fe],
[0,0,0x001,0x002,0x004,0x808,0x410,0x220,0x140,0x080,0,0]];
let logoImage='';
function rgb565(hex){const n=parseInt(hex.slice(1),16);return ((n>>19)&31)<<11|((n>>10)&63)<<5|((n>>3)&31)}
function rgbParts(v){return [Math.round((v>>11)*255/31),Math.round(((v>>5)&63)*255/63),Math.round((v&31)*255/31)]}
function colorHex(v){return '#'+rgbParts(v).map(n=>n.toString(16).padStart(2,'0')).join('')}
function brightness368(n){
 const r=Math.floor((n>>11)*255/31),g=Math.floor(((n>>5)&63)*255/63),b=Math.floor((n&31)*255/31);
 return Math.floor((299*r+587*g+114*b)/1000);
}
function bar368(){
 const a=rgb565($('fill368').value),auto=+$('auto368').value;
 let b=rgb565($('track368').value);
 $('track368').disabled=!!auto;
 if(auto){
  b=65535^a;
  if(Math.abs(brightness368(a)-brightness368(b))<80)b=brightness368(a)>=128?0:65535;
  $('track368').value=colorHex(b);
 }
 const valid=Math.abs(brightness368(a)-brightness368(b))>=80;
 $('warning368').textContent=valid?'':'Hai màu quá gần nhau. Chọn lại hoặc bật tự phối.';
 const el=$('previewProgress');el.style.background=colorHex(a);el.parentElement.style.background=colorHex(b);
 return valid;
}
for(const k of ['auto368','fill368','track368'])$(k).oninput=bar368;
function previewStartup(){
 const accent=colorHex(rgb565($('bootAccent').value)),bgN=rgb565($('bootBg').value),bg=colorHex(bgN),[r,g,b]=rgbParts(bgN);
 const el=$('splashPreview');el.style.background=bg;el.style.borderColor=accent;el.style.color=(299*r+587*g+114*b>=135000)?'#000':'#fff';
 $('previewTitle').textContent=$('startupTitle').value;$('previewSub').textContent=$('startupSub').value;bar368();
 const logo=Number($('bootLogo').value),ctx=$('previewLogo').getContext('2d');ctx.clearRect(0,0,24,24);$('logoFileWrap').hidden=logo!==6;
 if(logo===6&&logoImage){const raw=atob(logoImage);for(let i=0;i<576;i++){let v=raw.charCodeAt(2*i)*256+raw.charCodeAt(2*i+1);if(v!==1){ctx.fillStyle=colorHex(v);ctx.fillRect(i%24,Math.floor(i/24),1,1)}}}
 else if(logo<6){ctx.fillStyle=accent;logoIcons[logo].forEach((row,y)=>{for(let x=0;x<12;x++)if(row&(1<<(11-x)))ctx.fillRect(x*2,y*2,2,2)})}
}
function chooseTheme(){let preset=palettes[Number($('startupTheme').value)];if(preset){$('bootAccent').value=colorHex(preset[0]);$('bootBg').value=colorHex(preset[1])}previewStartup()}
function setStartup(x){
 $('dev368').value=x.device||'';$('sec368').value=x.seconds??5;$('rgb368').value=x.rgb??1;
 $('auto368').value=x.automatic??1;$('fill368').value=colorHex(x.fill??0x3e7f);$('track368').value=colorHex(x.track??0);
 $('startupTitle').value=x.title;$('startupSub').value=x.subtitle;$('startupTheme').value=String(x.theme);$('bootLogo').value=String(x.logo);$('bootAccent').value=colorHex(x.accent);$('bootBg').value=colorHex(x.bg);logoImage=x.image||'';$('logoFile').value='';previewStartup()}
async function startupStatus(){setStartup(await api('/api/startup'))}
const qActions=['Ở lại menu','Security Key','AutoType','Tài khoản yêu thích','Quản lý Wi-Fi','Quản lý USB/COM','Không dùng'];
const qModes=['User → Enter → Pass','Chỉ username','Chỉ password','Enter + OK Pass','Auto Login (Enter cuối)','Chọn trên TFT'];
let qRevision=0;
function qOptions(select,labels){select.replaceChildren();labels.forEach((label,i)=>{let o=node('option',label);o.value=String(i);select.append(o)})}
async function quickStatus(){
 $('qSave').disabled=true;await refresh();const x=await api('/api/quick');if(x.revision!==revision)throw Error('Danh sách đã đổi, tải lại.');
 if(x.keys.length!==13)throw Error("Cần firmware 3.7.0 (13 phím tắt)");qRevision=x.revision;for(let i=0;i<13;i++){qOptions($('q'+i),qActions);$('q'+i).value=String(x.keys[i])}
 const f=$('qFavorite');f.replaceChildren();let no=node('option','Chưa chọn (mở AutoType)');no.value='16';f.append(no);
 const box=$('qModes');box.replaceChildren();for(const a of items){let o=node('option',a.name+' · '+a.site);o.value=String(a.id);f.append(o);let l=node('label',a.name+' · '+a.site),sel=node('select','');sel.id='qm'+a.id;qOptions(sel,qModes);sel.value=String(x.modes[a.id]);box.append(l,sel)}f.value=String(x.favorite);$('qSave').disabled=false;
}
$('qLoad').onclick=()=>run(async()=>{await quickStatus();status('Đã tải phím tắt.')});
$('quickForm').onsubmit=e=>{e.preventDefault();run(async()=>{if($('qSave').disabled)return;const modes=Array(16).fill(5);for(const a of items)modes[a.id]=Number($('qm'+a.id).value);const d={revision:qRevision,keys:Array.from({length:13},(_,i)=>Number($('q'+i).value)),startup:0,favorite:Number($('qFavorite').value),modes};$('qSave').disabled=true;await api('/api/quick',d);await quickStatus();status('Đã lưu. Thoát quản trị để dùng phím tắt.')})};

for(const k of ['startupTitle','startupSub','bootLogo'])$(k).oninput=previewStartup;
$('startupTheme').onchange=chooseTheme;
for(const k of ['bootAccent','bootBg'])$(k).oninput=()=>{$('startupTheme').value='12';previewStartup()};
$('logoFile').onchange=async()=>{const f=$('logoFile').files[0];if(!f)return;
 if(f.size>5*1024*1024||!['image/png','image/jpeg','image/webp'].includes(f.type)){status('Chọn PNG, JPG hoặc WebP nhỏ hơn 5 MB.');return}
 const url=URL.createObjectURL(f);try{
  const im=new Image();im.src=url;await im.decode();
  const c=document.createElement('canvas');c.width=c.height=24;const ctx=c.getContext('2d');
  const k=Math.min(24/im.naturalWidth,24/im.naturalHeight),w=im.naturalWidth*k,h=im.naturalHeight*k;ctx.drawImage(im,(24-w)/2,(24-h)/2,w,h);
  const p=ctx.getImageData(0,0,24,24).data;let raw='';
  for(let i=0;i<p.length;i+=4){let v=p[i+3]<128?1:((p[i]>>3)<<11)|((p[i+1]>>2)<<5)|(p[i+2]>>3);if(v===1&&p[i+3]>=128)v=0;raw+=String.fromCharCode(v>>8,v&255)}
  logoImage=btoa(raw);$('bootLogo').value='6';previewStartup();status('Đã chuyển ảnh logo. Bấm Lưu khởi động.');
 }catch(e){status('Không đọc được ảnh.')}finally{URL.revokeObjectURL(url)}};
$('startupDefault').onclick=()=>setStartup({title:'PRIVATEKEY S3',subtitle:'Bảo mật cá nhân',theme:0,logo:0,accent:palettes[0][0],bg:palettes[0][1]});
function validBootText(v,max,required){const a=Array.from(v);return (!required||a.length>0)&&a.length<=max&&a.every(c=>{const n=c.codePointAt(0);return (n>=32&&n<=126)||(n>=160&&n<=383)||[0x1a0,0x1a1,0x1af,0x1b0].includes(n)||(n>=0x1ea0&&n<=0x1ef9)})}
$('startupForm').onsubmit=e=>{e.preventDefault();run(async()=>{
 const title=$('startupTitle').value.normalize('NFC'),subtitle=$('startupSub').value.normalize('NFC'),logo=Number($('bootLogo').value);
 if(!validBootText(title,18,true)||!validBootText(subtitle,20,false)){status('Nhập tiếng Việt có dấu hoặc Latin, tối đa 18 / 20 ký tự.');return}
 if(logo===6&&!logoImage){status('Hãy chọn ảnh logo.');return}
 const device=$('dev368').value.trim();
 if(!/^[A-Za-z0-9 _-]{0,15}$/.test(device)){status('Tên thiết bị không hợp lệ');return}
 if(!bar368()){status('Hai màu thanh tiến trình quá gần nhau');return}
 const payload={device,rgb:+$('rgb368').value,seconds:+$('sec368').value,fill:rgb565($('fill368').value),track:rgb565($('track368').value),automatic:+$('auto368').value,title,subtitle,theme:Number($('startupTheme').value),logo,accent:rgb565($('bootAccent').value),bg:rgb565($('bootBg').value),image:logo===6?logoImage:''};
 if(new TextEncoder().encode(JSON.stringify(payload)).length>2048){status('Cấu hình quá dài.');return}
 setStartup(await api('/api/startup',payload));status('Đã lưu. Có hiệu lực lần bật nguồn sau.');
})};
const colors366=['Xanh dương','Xanh lá','Xanh ngọc','Đỏ','Tím','Vàng','Trắng'];
for(const [k,a] of Object.entries({lc:['Tự động','Tắt',...colors366],lf:['Sáng liên tục','Thở','Nhấp nháy','Sáng dần','Tắt dần'],le:['Cùng màu',...colors366]}))a.forEach((v,i)=>$(k).add(new Option(v,String(i))));
let scenes367=null;
function readScene(){
 const i=+$('ls367').value,x=scenes367?.['scene'+i];
 $('lc').options[0].text=i?'Theo bình thường':'Tự động theo cảm biến';
 $('lightSave').disabled=!x;
 if(!x)return;
 $('lc').value=x.led;$('lf').value=x.effect;$('le').value=x.endColor;
 $('lp').value=x.period;$('ln').value=x.cycles;lightUI();
}
$('ls367').onchange=readScene;readScene();
function lightUI(){
 const auto=+$('lc').value<2,fx=+$('lf').value;
 $('lf').disabled=auto;$('le').disabled=auto||fx!==1;
 $('lp').disabled=$('ln').disabled=auto||!fx;
}
$('lc').onchange=$('lf').onchange=lightUI;lightUI();
$('lightSave').onclick=()=>{
 if(!scenes367?.scene0)return;
 if(+$('ls367').value&&!scenes367.scene0.led){status('Hãy lưu Bình thường ở chế độ Tắt hoặc một màu trước.');return}
 if(!$('lp').reportValidity()||!$('ln').reportValidity())return;
 bioOpen('light',{id:+$('lc').value});
};
let bioItems=[],bioOp='',bioId=-1;
async function bioRefresh(){
 const x=await api('/api/fingers');bioItems=x.items;scenes367=x;readScene();
 $('bioCount').textContent=x.items.length+'/'+x.limit;
 const box=$('bioItems');box.replaceChildren();
 for(const e of x.items){
  const d=node('div','','item');
  d.append(node('strong',e.name),node('div','ID '+e.id+(e.id===x.primary?' · VÂN TAY CHÍNH':' · Vân tay phụ'),'sub'));
  const row=node('div','','row');
  row.append(btn('Đổi tên','secondary',()=>bioOpen('rename',e)));
  if(e.id!==x.primary)row.append(btn('Đặt làm chính','secondary',()=>bioOpen('primary',e)));
  d.append(row);box.append(d);
 }
 $('bioAdd').disabled=x.items.length>=x.limit;
}
function bioOpen(op,e){
 if(busy)return;
 bioOp=op;bioId=e?e.id:-1;
 const naming=op==='add'||op==='rename';
 $('bioTitle').textContent=({light:'Lưu đèn ZW111',add:'Thêm vân tay',rename:'Đổi tên vân tay',test:'Quét kiểm tra',primary:'Đổi vân tay chính'})[op];
 $('bioNameWrap').hidden=!naming;$('bioName').required=naming;$('bioName').value=op==='rename'?e.name:'';
 $('bioPin').value='';
 $('bioHelp').textContent='Giữ OK trên TFT để xác nhận, quét vân tay chính hiện tại. '+({light:'Khi chuyển chế độ, hãy cấp lại nguồn sau khi lưu.',add:'Sau đó nhấc tay, đặt/nhấc ngón mới theo TFT nhiều lần rồi quét lại để kiểm tra.',test:'Sau đó nhấc tay và quét ngón cần kiểm tra.',rename:'Tên mới sẽ được lưu sau khi xác thực.',primary:'Sau đó quét ngón '+(e?e.name:'')+' để xác nhận. Vân tay chính cũ sẽ trở thành vân tay phụ.'})[op];
 $('bioEditor').showModal();
}
$('bioRefresh').onclick=()=>run(bioRefresh);
$('bioAdd').onclick=()=>bioOpen('add');$('bioTest').onclick=()=>bioOpen('test');
$('bioCancel').onclick=()=>{$('bioPin').value='';$('bioEditor').close()};
$('bioEditor').addEventListener('close',()=>{$('bioPin').value=''});
$('bioForm').onsubmit=e=>{e.preventDefault();run(async()=>{
 const name=$('bioName').value.trim().normalize('NFC'),pin=$('bioPin').value;
 if(!/^[0-9]{6}$/.test(pin)){status('Nhập PIN 6 số hiện tại.');return}
 if((bioOp==='add'||bioOp==='rename')&&(!name||new TextEncoder().encode(name).length>32)){status('Tên tối đa 32 byte UTF-8.');return}
 const payload={op:bioOp,id:bioId,name,pin};
 if(bioOp==='light')Object.assign(payload,{scene:+$('ls367').value,effect:+$('lf').value,endColor:+$('le').value,period:+$('lp').value,cycles:+$('ln').value});
 $('bioPin').value='';$('bioEditor').close();$('bioResult').textContent='Đang chờ xác thực và quét trên TFT. Không rút USB; UP trên TFT để hủy khi quét.';
 status('Đang xử lý vân tay...');
 try{
  const x=await api('/api/fingers',payload);
  await bioRefresh();await localPinStatus();
  const match=bioItems.find(e=>e.id===x.id);
  const msg=payload.op==='light'?(x.power_cycle?'Đã lưu. Hãy ngắt và cấp lại nguồn ZW111.':'Đã lưu cấu hình đèn.') :bioOp==='test'?(match?'Khớp: '+match.name+' (ID '+match.id+')':'Không khớp vân tay đã đăng ký.'):'Đã lưu thay đổi vân tay.';
  $('bioResult').textContent=msg;status(msg);
 }catch(e){$('bioResult').textContent='Không hoàn tất: '+e.message;throw e}
 finally{payload.pin=''}
})};

let rkpage=0;
async function rkRefresh(){
 const x=await api('/api/passkeys/list',{page:rkpage});rkRevision=x.revision;const b=$('rkItems');b.replaceChildren();
 for(const e of x.items){const d=node('div','','item');d.append(node('strong',e.rp),node('div',e.display||e.name||'Không có tên','sub'),btn('Xóa Passkey','danger',()=>run(async()=>{if(confirm('Xóa Passkey '+e.rp+'? Không thể khôi phục nếu không có bản sao lưu. Kiểm tra cách đăng nhập dự phòng trước.')){await api('/api/passkeys/delete',{slot:e.slot,confirm:true,revision:rkRevision});await rkRefresh();status('Đã xóa Passkey khỏi thiết bị.')}})));b.append(d)}
 if(!x.items.length)b.append(node('p','Trang này không có Passkey.','muted'));
 $('rkPage').textContent=(rkpage+1)+'/16';$('rkPrev').disabled=rkpage===0;$('rkNext').disabled=rkpage===15;
}
$('rkForm').onsubmit=e=>{e.preventDefault();run(async()=>{try{await api('/api/passkeys/unlock',{pin:$('fidoPin').value});$('rkForm').hidden=true;$('rkList').hidden=false;await rkRefresh()}finally{$('fidoPin').value=''}})};
$('rkPrev').onclick=()=>run(async()=>{if(rkpage>0){rkpage--;await rkRefresh()}});
$('rkNext').onclick=()=>run(async()=>{if(rkpage<15){rkpage++;await rkRefresh()}});
const ids={2:['vault'],3:['fingerprints','localPin'],4:['passkeys'],5:['ble'],8:['startup'],9:['lamp'],10:['quick']}
for(const id of ids[which])$(id).hidden=false
const start={2:refresh,3:async()=>{await bioRefresh();await localPinStatus()},5:bleLoad,8:startupStatus,9:bioRefresh,10:quickStatus}
if(start[which])task(start[which])
}
function livePage(){
 if(page>=14)return false
 const header='<div class="row split"><h1>'+labels[page]+'</h1><span class=pill>'+ic(device.locked?'Lock':'ShieldCheck')+safe(linkText())+'</span></div>'
 const link=btn('Kết nối thiết bị','goPage(1)','Cable','primary')
 const connectUI=()=>grid(box('01　Phương thức kết nối',nativeMode?
 device.connected?field('Đường truyền',safe(device.link))+field('Firmware',device.version)+empty('Đã kiểm tra SHA-256 của chứng chỉ khi kết nối.')+btn('Ngắt kết nối','task(closeDevice)','Cable'):
 seg(['USB / COM','Wi-Fi'],tab,'switch4')+(tab?empty('Chọn Quản lý Wi-Fi trên TFT, xác thực vân tay chính và kết nối máy tính với mạng của S3.')+field('Địa chỉ HTTPS','192.168.4.1'):
 empty('Chọn Quản lý USB trên TFT và quét vân tay chính. Dùng cổng CH343, đóng cửa sổ monitor.')+'<div class=row><select id=ports4 class=grow></select>'+ico('RotateCcw','task(readPorts)','Quét lại COM')+'</div>')+
 '<p>Chứng chỉ thiết bị</p><input class=wide type=file accept=".txt" onchange="certFile(this.files[0])"><p class=sub>Chọn dashboard_fingerprint.txt từ đúng gói firmware đã nạp.</p><input class=wide id=fp4 placeholder="SHA-256" autocomplete=off><br><br>'+btn('Xác minh và kết nối','task(connect4)','Cable','primary'):
 empty('Bạn đang xem bản ngoại tuyến. Trên Windows, giải nén toàn bộ ZIP và chạy BUILD_AND_OPEN.bat để kết nối qua COM hoặc Wi-Fi.')),
 box('02　Kho bảo mật',!device.connected?empty('Kết nối thiết bị và xác minh chứng chỉ trước khi nhập Master.'):!device.locked?empty('Kho đã mở trên thiết bị.')+btn('Khóa kho','lock()','Lock')+btn('Quản lý tài khoản','goPage(2)','Vault'):
 '<form onsubmit="event.preventDefault();task(open4)" autocomplete=off><p>'+(device.exists?'Dùng Master hiện tại của kho.':'Thiết bị báo chưa có kho. Chỉ tạo mới nếu đây là thiết bị trống.')+'</p><input class=wide type=password autocomplete=off required maxlength=96 id=master4 placeholder="Master">'+(device.exists?'':'<input type=password class=wide id=again4 required placeholder="Nhập lại Master">')+'<p><button class=primary>'+(device.exists?'Mở kho':'Khởi tạo kho')+'</button></p></form>')+authInfo())
 let body=''
 if(page===0){
 body=grid(box('PrivateKey S3',field('Phiên bản firmware',device.version)+field('Kết nối',safe(linkText()))+field('Kho bảo mật',device.locked?'Đã khóa':'Đã mở')+'<div class="row wrap">'+link+btn('Tùy chỉnh TFT','goPage(7)','PanelsTopLeft')+'</div>','ShieldCheck'),'<div class=stage><small>Mô phỏng giao diện đang chỉnh</small>'+mock()+'</div>')+
 '<div class=stats>'+[2,3,4,5].map((j,k)=>btn(['Tài khoản','Vân tay','Passkey','Thiết bị BLE'][k]+' · '+(device.counts[['/api/list','/api/fingers','','/api/ble'][k]]??'—'),'goPage('+j+')',symbols[j])).join('')+'</div>'+empty('Số liệu cập nhật khi mở từng mục. Dấu — cho biết chưa có dữ liệu.')
 }else if(page===1)body=connectUI()
 else if(page===6)body=grid(box('Dashboard Wi-Fi',empty('Trên TFT, mở Quản lý Wi-Fi và xác thực. Kết nối với mạng hiển thị trên TFT. Chọn Wi-Fi trong Studio và xác minh chứng chỉ trước khi mở kho.')+btn('Kết nối Wi-Fi','tab=1;goPage(1)','Wifi','primary')),box('Quản lý điểm truy cập',empty('Xem và ngắt máy khách bằng nút OK trên TFT. Đổi tên thiết bị ở Màn hình khởi động. Firmware hiện chưa có API tùy chỉnh mật khẩu và giới hạn AP từ Studio.')+btn('Đổi tên thiết bị','goPage(8)','MonitorPlay')))
 else if(page===11)body=grid(box('Cổng nối tiếp',btn('Quét COM','task(readPorts)','Cable')+'<select id=ports4 class=wide></select>'),box('Kiểm tra phiên',field('Firmware',device.version)+btn('Đọc trạng thái','task(checkLink)','ShieldCheck')+empty('Dùng MONITOR.bat của bộ nạp khi cần kiểm tra log UART. Ngắt USB quản trị trước khi mở monitor.')))
 else if(page===12)body=grid(box('Kiểm tra tệp firmware',field('Phiên bản trên thiết bị',device.version)+'<input type=file accept=".bin" onchange="hashBin(this.files[0])"><p id=hash class=sub>Chọn tệp .bin để tính SHA-256 trên máy.</p><input id=expected class=wide placeholder="SHA-256 tham chiếu" oninput="compareHash()"><p id=match></p>'),box('Cập nhật bằng bộ nạp',empty('Ngắt kết nối trước khi dùng FLASH_WINDOWS.bat từ gói firmware tương thích. Studio không ghi flash.')+link))
 else if(page===13)body=grid(box('Giao diện TFT',empty('Tệp PK1 không chứa mật khẩu hoặc Passkey.')+btn('Sao lưu .pktheme','save()','Download')+btn('Nhập mẫu','importTheme()','Import')),box('Dữ liệu thiết bị',empty('Sao lưu flash bằng bộ nạp của firmware. Studio không khôi phục Master đã quên. Giữ an toàn cho các bản sao lưu.')))
 else body=(page===4?'<a href="https://webauthn.io/" target="_blank" rel="noopener noreferrer">Kiểm thử WebAuthn.io ↗</a>':'')+(device.locked?box('Kho đang khóa',empty('Xác thực chủ sở hữu và mở kho để quản lý dữ liệu.')+link):'<div id=manager></div>')
 main.innerHTML=header+body
 if(page===0){bindCanvas();jump(1)}
 if($('ports4')&&nativeMode)readPorts().catch(e=>notify(e.message))
 if($('manager'))manage($('manager').attachShadow({mode:'open'}),page)
 return true
}
function switch4(j){tab=j;goPage(1,true)}
async function checkLink(){if(!device.connected)throw Error('Hãy kết nối trước.');const x=await request('/api/status');notify('Thiết bị trả lời · Firmware '+x.firmware)}
