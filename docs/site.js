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
const views = all('.picker button');
const pages = all('.sample');
$('.picker').hidden = false;
showGroup(views, pages, 0);
views.forEach((button, i) => button.addEventListener('click', () => {
  showGroup(views, pages, i);
  history.replaceState(null, '', '#' + pages[i].id);
}));
const video = $('.reel video');
let pendingChapter = null;
function seekChapter(){
  if (pendingChapter === null || video.readyState < 1) return;
  const seconds = pendingChapter;
  if (seconds && (!video.seekable.length || video.seekable.end(video.seekable.length-1) < seconds)) return;
  pendingChapter = null;
  video.currentTime = seconds;
}
['loadedmetadata','canplay','progress','timeupdate'].forEach(type=>video.addEventListener(type,seekChapter));
video.addEventListener('error',()=>{pendingChapter=null;});
video.addEventListener('seeking',()=>{pendingChapter=null;});
$('.cuebar').hidden = false;
all('.cuebar button').forEach(cue => cue.addEventListener('click', () => {
  const bounds = video.getBoundingClientRect();
  if (bounds.top < 0 || bounds.bottom > window.innerHeight) {
    video.scrollIntoView({block:'center'});
  }
  pendingChapter = Number(cue.dataset.time);
  seekChapter();
  video.play().catch(() => video.focus());
}));
const pack = $('#pack');
const naval = $('#watch video');
pack.addEventListener('toggle', () => {
  if (pack.open && !naval.hasAttribute('poster')) naval.poster = naval.dataset.poster;
  if (!pack.open) {
    naval.pause();
    if (pack.contains(document.getElementById(location.hash.slice(1)))) {
      history.replaceState(null, '', '#extras');
    }
  }
});
video.addEventListener('play', () => naval.pause());
naval.addEventListener('play', () => video.pause());
const factions = all('.switch button');
const ships = all('.vessel');
$('.switch').hidden = false;
factions.forEach((button, i) => button.addEventListener('click', () => {
  showGroup(factions, ships, i);
  history.replaceState(null, '', '#' + ships[i].id);
}));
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
  const el = document.getElementById(id);
  const bonus = el && el !== pack && pack.contains(el);
  if (bonus) pack.open = true;
  const view = pages.indexOf(el);
  if (view >= 0) showGroup(views, pages, view);
  const ship = ships.findIndex(panel => panel.id === id);
  const map = links.findIndex(link => link.hash === hash);
  if (ship >= 0 || !ships.some(item => item.hidden)) showGroup(factions, ships, Math.max(0,ship));
  if (map >= 0 || !maps.some(item => item.hidden)) chart(Math.max(0,map));
  if (view >= 0 || bonus) {
    requestAnimationFrame(() => {
      const target = view >= 0 ? $('.examples') : el;
      target.scrollIntoView({behavior:'instant',block:map >= 0 || ship >= 0 ? 'center' : 'start'});
    });
  }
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

// 공유할 때 전장 이름과 접속 조건만 담고 현재 URL의 검색어나 해시는 넘기지 않는다.
const invites = $('#invite');
if (invites) {
  const page = $('link[rel="canonical"]').href;
  const title = 'Tidefall 3.1 · Total Annihilation';
  const texts = {
    game: tr(
      '타이드폴 3.1에서 전차와 건십, 함대의 공격 시점을 맞춰 보세요. 원작 유닛만으로 새 규칙을 즐기거나 추가 전장 16곳과 기함을 선택할 수 있습니다. Windows x64, 토탈 어나이얼레이션과 두 확장팩, 공식 TA Reborn 자료가 필요합니다.',
      'Try Tidefall 3.1. Coordinate tanks, gunships and ships in 3D. Use the original roster or add 16 maps and two flagships. Requires Windows x64, Total Annihilation with both expansions and official TA Reborn files.'),
    lan: tr(
      '타이드폴 3.1에서 한 팀으로 컴퓨터 둘을 상대해 볼까요? 같은 네트워크의 Windows x64 PC 두 대와 각자 가진 토탈 어나이얼레이션과 확장팩이 필요합니다. LAN은 실험 단계이며 실제 두 PC에서의 경기는 아직 미검증입니다.',
      'Want to team up against two AIs in Tidefall 3.1? We need two Windows x64 PCs on the same network, each with Total Annihilation and its expansions. LAN co-op is experimental and unverified across two physical PCs.')
  };
  invites.hidden = false;
  const status = invites.querySelector('p');
  const hint = status.textContent;
  status.setAttribute('role', 'status');
  invites.querySelectorAll('[data-invite]').forEach(button => {
    button.addEventListener('click', async () => {
      status.textContent = hint;
      const kind = button.dataset.invite;
      const text = texts[kind];
      const url = page + (kind === 'lan' ? '#playtest' : '#gameplay');
      if (typeof navigator.share === 'function') {
        try {
          await navigator.share({title, text, url});
          return;
        } catch (error) {
          if (error.name === 'AbortError') return;
        }
      }
      const message = text + '\n' + url;
      try {
        await navigator.clipboard.writeText(message);
        status.textContent = kind === 'lan'
          ? tr('협동전 초대 문구와 링크를 복사했어요.', 'LAN invitation and link copied.')
          : tr('타이드폴 소개와 링크를 복사했어요.', 'Tidefall message and link copied.');
      } catch {
        window.prompt(tr('아래 내용을 복사해 주세요.', 'Copy the message below.'), message);
      }
    });
  });
}

const archives = [
  {name:'Tidefall 3.1',bytes:170526119,sha:'8c66cda1279bf5884f14d36046047baf6a99534f732778dde5fa3e9f65e34e2a'},
  {name:'Tidefall 3.0',bytes:169473344,sha:'2d85f9912a9735877ea700feac555ffb4199e8ff3118ec28030add94bdc5f978'},
  {name:'TA Reborn 1.1.6',bytes:317084209,sha:'8673f2ab8b2748e7554e1211cfe3c8b106073af99245b85d78f903087589bc95'}
];
const file = $('#archive');
const message = $('output');
if (window.crypto && window.crypto.subtle && archives[0].bytes > 0 && /^[0-9a-f]{64}$/.test(archives[0].sha)) $('#verify').hidden = false;
file.addEventListener('change',async () => {
  const zip = file.files[0];
  message.classList.remove('good');
  message.textContent = '';
  if (!zip) return;
  const candidates = archives.filter(item => zip.size === item.bytes);
  if (!candidates.length) {
    message.textContent = tr('지원하는 ZIP과 크기가 다릅니다. 위 링크에서 받은 ZIP인지 확인하세요.','Size mismatch. Choose an original ZIP from one of the two links above.');
    return;
  }
  file.disabled = true;
  message.textContent = tr('파일 검사 중…','Checking file…');
  try {
    const digest = await crypto.subtle.digest('SHA-256', await zip.arrayBuffer());
    const hex = Array.from(new Uint8Array(digest), b => b.toString(16).padStart(2,'0')).join('');
    const known = candidates.find(item => item.sha === hex);
    const ok = Boolean(known);
    message.classList.toggle('good',ok);
    message.textContent = (ok ? known.name + tr(' 배포본과 일치합니다.',' matches the release.') : tr('일치하지 않습니다. 실행하지 말고 위 링크에서 다시 받으세요.','Mismatch. Do not run this file. Download it again from the links above.')) + ' SHA-256 ' + hex;
  } catch {
    message.textContent = tr('브라우저에서 확인하지 못했습니다. PowerShell의 Get-FileHash로 검사해 주세요.','Could not read this file. Try Get-FileHash in PowerShell.');
  } finally {
    file.disabled = false;
  }
});
