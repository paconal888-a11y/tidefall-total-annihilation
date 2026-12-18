'use strict';
(() => {
  const strikeControls=all('.strike-switch button');
  const stages=strikeControls.map(btn=>document.getElementById(btn.getAttribute('aria-controls')));
  const showStage=i=>showGroup(strikeControls, stages, i);
  strikeControls.forEach((btn,i)=>btn.addEventListener('click',()=>showStage(i)));
  showStage(location.hash==='#strike-contact' ? 1 : 0);
  $('.strike-switch').hidden=false;
  const subjects = all('.scenarios button');
  const cases = all('.case');
  const builds = cases.map(el=>Array.from(el.querySelectorAll('.editions button')));
  const takes = cases.map(el=>Array.from(el.querySelectorAll('.raw')));
  let edition = 1;
  function selectCase(id){
    showGroup(subjects, cases, id);
    selectVersion(edition);
  }
  function selectVersion(i){
    edition = i;
    cases.forEach((panel,j)=>showGroup(builds[j], takes[j], i));
  }
  subjects.forEach((button,i)=>button.addEventListener('click',()=>selectCase(i)));
  builds.forEach(buttons=>buttons.forEach((button,i)=>button.addEventListener('click',()=>selectVersion(i))));
  selectCase(0);
  all('.editions,.scenarios').forEach(el=>el.hidden=false);
  const feature = $('.vista');
  const shots = all('#scene-buttons button');
  $('#scene-buttons').hidden=false;
  let pick=0;
  shots.forEach((btn,i)=>btn.addEventListener('click',()=>{
    pick=i;
    const file='media/'+btn.dataset.shot+'.jpg';
    const next = new Image();
    next.onload = () => {
      if(pick!==i)return;
      shots.forEach((opt,j)=>opt.setAttribute('aria-pressed',String(j===i)));
      feature.src=file;
      feature.alt=btn.getAttribute('aria-label')+' · '+btn.dataset.name;
      $('#where').textContent=btn.dataset.name;
      $('.fullshot').href=file;
    };
    next.src=file;
  }));
  const trailer=$('.reel video');
  const seekInfo=document.createElement('p');
  seekInfo.className='fine';
  seekInfo.setAttribute('aria-live','polite');
  seekInfo.hidden=true;
  $('.cuebar').after(seekInfo);
  function checkRange(){
    if(trailer.seekable.length && trailer.seekable.end(trailer.seekable.length-1)===0 && trailer.readyState>=3){
      seekInfo.textContent=tr('이 연결에서는 영상을 다 받은 뒤 구간을 이동할 수 있습니다.','On this connection, chapter seeking is available once the file has loaded.');
      seekInfo.hidden=false;
    }else seekInfo.hidden=true;
  }
  ['canplay','progress'].forEach(e=>trailer.addEventListener(e,checkRange));
  const chapters=all('.cuebar button');
  trailer.addEventListener('timeupdate',()=>{
    const now=trailer.currentTime;
    chapters.forEach((b,i)=>{
      if(now>=+b.dataset.time && now<Number(chapters[i+1]?.dataset.time ?? trailer.duration))b.setAttribute('aria-current','true');
      else b.removeAttribute('aria-current');
    });
  });
  $('.watch-link').addEventListener('click',e=>{
    if(e.ctrlKey||e.shiftKey||e.metaKey||e.altKey)return;
    trailer.play().catch(()=>trailer.focus());
  });
  function reveal(){
    if(location.hash==='#lab')$('#lab details').open=true;
    if(location.hash==='#manual')$('#manual').open=true;
    if(location.hash==='#test-group'||location.hash==='#test-factory'){
      selectCase(location.hash==='#test-group'?1:0);
      requestAnimationFrame(()=>$('#compare').scrollIntoView());
    }
  }
  window.addEventListener('hashchange',reveal);
  reveal();
})();

(() => {
  const dlg = document.getElementById('photo');
  if (!dlg || typeof dlg.showModal !== 'function') return;
  const links = [...document.querySelectorAll('.open-shot')];
  const frame = document.getElementById('photo-content');
  const caption = document.getElementById('caption');
  const full = document.getElementById('original');
  let index = 0;
  const display = i => {
    index = (i + links.length) % links.length;
    const a = links[index];
    frame.alt = a.getAttribute('aria-label');
    full.href = a.href;
    frame.src = a.href;
    caption.textContent = frame.alt;
    document.getElementById('photo-map').textContent = (index + 1) + ' / ' + links.length + '    ' + a.dataset.map;
  };
  links.forEach((a, i) => a.addEventListener('click', e => {
    if (e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;
    e.preventDefault();
    display(i);
    dlg.showModal();
  }));
  dlg.querySelector('#photo-next').onclick = () => display(index + 1);
  dlg.querySelector('#photo-prev').onclick = () => display(index - 1);
  dlg.querySelector('#photo-close').onclick = () => dlg.close();
  dlg.addEventListener('keydown', e => {
    if (e.altKey || e.metaKey || e.ctrlKey) return;
    if (e.key === 'ArrowLeft' || e.key === 'ArrowRight') {
      e.preventDefault();
      display(index + (e.key === 'ArrowLeft' ? -1 : 1));
    }
  });
  dlg.addEventListener('click', e => {
    if (e.target === dlg) {
      const box = dlg.getBoundingClientRect();
      if (e.clientX < box.left || e.clientX > box.right || e.clientY < box.top || e.clientY > box.bottom) dlg.close();
    }
  });
  let start;
  frame.addEventListener('touchstart', e => {start = e.touches.length === 1 ? e.touches[0] : null;}, {passive:true});
  frame.addEventListener('touchend', e => {
    if (!start || e.touches.length || !e.changedTouches.length) return;
    const dx = e.changedTouches[0].clientX - start.clientX;
    const dy = e.changedTouches[0].clientY - start.clientY;
    start = null;
    if (Math.abs(dx) > Math.max(Math.abs(dy)*1.5, 52)) display(index + (dx < 0 ? 1 : -1));
  }, {passive:true});
})();
