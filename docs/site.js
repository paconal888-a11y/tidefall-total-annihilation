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
    $('.reel').scrollIntoView({block:'center'});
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
  const title = 'Tidefall Beta 1.3 · Total Annihilation';
  const texts = {
    beta: tr(
      '타이드폴 베타 1.3에서 전차와 건십, 구축함의 첫 사격을 5초 안에 맞춰 보세요. TA Reborn 기반 무료 3D 팬 모드로, Windows 64비트와 토탈 어나이얼레이션 원작 및 확장팩이 필요합니다.',
      'Can you get your tanks, gunships and destroyer to open fire within five seconds of each other? Try the joint strike drill in Tidefall Beta 1.3, a free 3D fan mod built on TA Reborn. Requires Windows x64 and your own Total Annihilation plus expansions.'),
    lan: tr(
      '타이드폴 베타 1.3에서 한 팀으로 컴퓨터 둘을 상대해 볼래요? 같은 네트워크에 연결된 Windows 64비트 PC 두 대와 각자 토탈 어나이얼레이션 원작 및 확장팩이 필요해요. LAN 협동전은 아직 시험 중이에요.',
      'Want to team up against two AIs in Tidefall Beta 1.3? LAN co-op is experimental. We’ll need two Windows x64 PCs on the same network, each with Total Annihilation and its expansions.')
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
      const url = page + (kind === 'lan' ? '#playtest' : '#joint-strike');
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
          : tr('베타 소개와 링크를 복사했어요.', 'Beta message and link copied.');
      } catch {
        window.prompt(tr('아래 내용을 복사해 주세요.', 'Copy the message below.'), message);
      }
    });
  });
}

const archives = [
  {name:'Tidefall Beta 1.3',bytes:124641632,sha:'dfeade5d44c150b4e6d7f86bb82488942c6c07d90127b3823429b4ea0b188675'},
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
