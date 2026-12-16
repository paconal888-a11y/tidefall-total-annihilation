'use strict';
const $ = selector => document.querySelector(selector);
const all = selector => Array.from(document.querySelectorAll(selector));
const ko = document.documentElement.lang === 'ko';
const tr = (k, e) => ko ? k : e;
function showGroup(controls, panels, active) {
  controls.forEach((control, i) => {
    control.setAttribute('aria-pressed', String(i === active));
    panels[i].hidden = i !== active;
  });
}
const shotButtons = all('.frames button');
$('.frames').hidden = false;
shotButtons.forEach(button => button.addEventListener('click', () => {
  const path = button.querySelector('img').getAttribute('src');
  $('#stage').src = path;
  $('#stage').alt = button.getAttribute('aria-label');
  $('.caption').href = path;
  $('.caption span').textContent = button.dataset.title;
  shotButtons.forEach(b => b.setAttribute('aria-pressed', String(b === button)));
}));
const factions = all('.switch button');
const ships = all('.vessel');
$('.switch').hidden = false;
factions.forEach((button, i) => button.addEventListener('click', () => showGroup(factions, ships, i)));
const links = all('.choices a');
const maps = all('.maps figure');
const pins = $('#pins');
pins.hidden = false;
pins.addEventListener('click', () => {
  pins.setAttribute('aria-pressed', String(!$('.maps').classList.toggle('no-pins')));
});
function chart(index) {
  links.forEach((link, i) => {
    if (i === index) link.setAttribute('aria-current', 'true');
    else link.removeAttribute('aria-current');
    maps[i].hidden = i !== index;
  });
}
links.forEach((link, i) => link.addEventListener('click', event => {
  if (event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
  event.preventDefault();
  chart(i);
  history.replaceState(null, '', link.hash);
  if (matchMedia('(max-width:740px)').matches) maps[i].scrollIntoView({block:'nearest'});
}));
function restore() {
  const hash = location.hash;
  const id = hash.slice(1);
  const ship = ships.findIndex(panel => panel.id === id);
  const map = links.findIndex(link => link.hash === hash);
  if (ship >= 0 || !ships.some(item => item.hidden)) showGroup(factions, ships, Math.max(0,ship));
  if (map >= 0 || !maps.some(item => item.hidden)) chart(Math.max(0,map));
  if (ship >= 0 || map >= 0) document.getElementById(id).scrollIntoView({behavior:'instant',block:'center'});
}
restore();
window.addEventListener('hashchange',restore);
const lang = $('#language');
const other = lang.href;
lang.addEventListener('click', () => {lang.href = other + location.hash;});

const share = $('#share');
const original = share.querySelector('span').textContent;
share.hidden = false;
let timer;
share.addEventListener('click', async () => {
  const address = $('link[rel="canonical"]').href + (location.hash === '#top' ? '' : location.hash);
  try {
    await navigator.clipboard.writeText(address);
    share.querySelector('span').textContent = tr('복사 완료','Copied');
    clearTimeout(timer);
    timer = setTimeout(() => {share.querySelector('span').textContent = original;}, 1700);
  } catch {
    window.prompt(tr('공유할 주소를 복사하세요.','Copy this link to share Tidefall.'),address);
  }
});

const archives = [
  {name:'Tidefall Preview 5',bytes:100434556,sha:'adc8d31f429f7fa62674204c5b331512230d615ed2f7987d910786e93d3b3490'},
  {name:'TA Reborn 1.1.4',bytes:302446211,sha:'e8139872c293f350af3db12f54fa2bd97b60490132706b9c64627b66ff936d76'}
];
const file = $('#archive');
const message = $('output');
if (window.crypto && window.crypto.subtle) $('#verify').hidden = false;
file.addEventListener('change',async () => {
  const zip = file.files[0];
  message.classList.remove('good');
  message.textContent = '';
  if (!zip) return;
  const known = archives.find(item => zip.size === item.bytes);
  if (!known) {
    message.textContent = tr('두 배포 파일과 크기가 다릅니다. 위 링크에서 받은 ZIP인지 확인하세요.','Size mismatch. Choose an original ZIP from one of the two links above.');
    return;
  }
  file.disabled = true;
  message.textContent = tr('파일 검사 중…','Checking file…');
  try {
    const digest = await crypto.subtle.digest('SHA-256', await zip.arrayBuffer());
    const hex = Array.from(new Uint8Array(digest), b => b.toString(16).padStart(2,'0')).join('');
    const ok = hex === known.sha;
    message.classList.toggle('good',ok);
    message.textContent = (ok ? known.name + tr(' 배포본과 일치합니다.',' matches the release.') : tr('일치하지 않습니다. 실행하지 말고 위 링크에서 다시 받으세요.','Mismatch. Do not run this file. Download it again from the links above.')) + ' SHA-256 ' + hex;
  } catch {
    message.textContent = tr('브라우저에서 확인하지 못했습니다. PowerShell의 Get-FileHash로 검사해 주세요.','Could not read this file. Try Get-FileHash in PowerShell.');
  } finally {
    file.disabled = false;
  }
});
