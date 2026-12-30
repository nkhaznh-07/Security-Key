const $=x=>document.getElementById(x),baseHome=home.slice(),mapID='01523467'
const rgb=x=>x.slice(1).match(/../g).map(a=>parseInt(a,16))
function light(x){let [r,g,b]=rgb(x);return Math.floor((3*r+6*g+b)/10)}
function lum(x){return rgb(x).reduce((a,n,k)=>a+[.2126,.7152,.0722][k]*(n<=10?n/3294.6:((n/255+.055)/1.055)**2.4),0)}
function ratio(a,b){let x=lum(a)+.05,y=lum(b)+.05;return Math.max(x/y,y/x)}
function parse(s){
if(!/^[A-X][01][01][0-3][0-7]{8}[0-9a-fA-F]{18}$/.test(s)||new Set(s.slice(4,12)).size!=8)throw Error('Sai cấu trúc PK1 hoặc thứ tự menu bị trùng.')
let bg='#'+s.slice(12,18),fg='#'+s.slice(18,24),ac='#'+s.slice(24)
if(Math.abs(light(bg)-light(fg))<115)throw Error('Firmware yêu cầu chênh lệch độ sáng tối thiểu 115.')
return {v:s.charCodeAt(0)-65,bar:+s[1],icons:+s[2],speed:+s[3],seq:s.slice(4,12),bg,fg,ac,mut:light(bg)>150?'#454957':'#a8afbf',surf:light(bg)>150?'#dce2ed':'#1b1e28',hi:ratio(ac,bg)>=3?ac:'#ff7898',size:0,font:'I',bold:false}}
let D=parse(codes[8]),past=[],future=[],saved='',page=7,dirty=false
function order(){return [...D.seq].map(x=>mapID.indexOf(x))}
function encode(){let s=String.fromCharCode(65+D.v)+(+D.bar)+(+D.icons)+D.speed+D.seq+(D.bg+D.fg+D.ac).replaceAll('#','').toUpperCase();parse(s);return 'PK1:'+s}
function download(name,data){let a=document.createElement('a');a.href=URL.createObjectURL(new Blob([data]));a.download=name;a.click();setTimeout(()=>URL.revokeObjectURL(a.href),3000)}
function save(){try{download(num(D.v)+'_PrivateKey.pktheme',encode());saved=encode();notify('Đã xuất PK1. Các tùy chọn mô phỏng không được xuất.');statusLine()}catch(e){notify(e.message)}}
function importTheme(){let a=document.createElement('input');a.type='file';a.accept='.pktheme';a.onchange=async()=>{try{let f=a.files[0];if(f.size>100)throw Error('Tệp vượt quá 100 byte.');let s=(await f.text()).trim();if(!s.startsWith('PK1:'))throw Error('Không nhận diện được tệp PK1.');let d=parse(s.slice(4));change(d);goPage(7)}catch(e){notify(e.message)}};a.click()}
function change(data,refresh=true){past.push({...D});if(past.length>120)past.shift();future=[];Object.assign(D,data);if(page==7){if(refresh)editor();else{draw();check();statusLine()}}}
function undo(a,b){if(a.length){b.push(D);D=a.pop();editor()}}
function pick(k){change({...parse(codes[k]),seq:D.seq})}
