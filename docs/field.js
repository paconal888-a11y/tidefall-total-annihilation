'use strict';
(() => {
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
    const file='media/'+btn.dataset.shot+'.png';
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
