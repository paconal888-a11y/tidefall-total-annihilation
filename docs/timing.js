// 첫 시험에서 기록한 시뮬레이션 틱으로만 사격 여부를 판단한다.
(() => {
  const root = document.getElementById('timing');
  if (!root) return;
  const slider = root.querySelector('#tf-position');
  const clock = root.querySelector('#tf-clock');
  const groups = Array.from(root.querySelectorAll('.tf-salvo'));
  const ko = document.documentElement.lang === 'ko';
  const seconds = ko ? '초' : ' s';
  function update() {
    const tick = Number(slider.value);
    const time = (tick / 30).toFixed(2) + seconds;
    const labels = groups.map(group => {
      const list = Array.from(group.querySelectorAll('[data-shot]'));
      const count = list.filter(row => {
        const started = tick >= Number(row.dataset.shot);
        row.classList.toggle('is-fired', started);
        return started;
      }).length;
      const label = count + ' / ' + list.length + (ko ? ' 사격 시작' : ' fired');
      group.querySelector('.tf-count').textContent = label;
      return group.querySelector('h4').firstChild.textContent + ' ' + label;
    });
    clock.textContent = time;
    root.style.setProperty('--progress', (100 * tick / Number(slider.max)) + '%');
    slider.setAttribute('aria-valuetext', [time, ...labels].join(', '));
  }
  slider.addEventListener('input', update);
  slider.addEventListener('change', update);
  window.addEventListener('pageshow', update);
  update();
  root.classList.add('tf-ready');
  root.querySelector('#timing-help').hidden = false;
  root.querySelector('.tf-control').hidden = false;
})();
