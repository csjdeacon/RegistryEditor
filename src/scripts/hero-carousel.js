const carousel = document.querySelector('.showcase');
const tabs = [...carousel.querySelectorAll('[role="tab"]')];
const panels = carousel.querySelector('.showcase-panels');
let active = 0;

function select(index, focus = false) {
  active = (index + tabs.length) % tabs.length;
  for (const [i, tab] of tabs.entries()) {
    const selected = i === active;
    tab.setAttribute('aria-selected', String(selected));
    tab.tabIndex = selected ? 0 : -1;
    const panel = document.getElementById(tab.getAttribute('aria-controls'));
    panel.inert = !selected;
    if (!selected) panel.querySelector('details[open]')?.removeAttribute('open');
  }
  if (focus) tabs[active].focus({ preventScroll: true });
}

tabs.forEach((tab, index) => {
  tab.addEventListener('click', () => select(index));
  tab.addEventListener('keydown', (event) => {
    if (event.altKey || event.ctrlKey || event.metaKey) return;
    const next = { ArrowLeft: index - 1, ArrowRight: index + 1, Home: 0, End: tabs.length - 1 }[event.key];
    if (typeof next !== 'number') return;
    event.preventDefault();
    select(next, true);
  });
});

let start;
panels.addEventListener('touchstart', (event) => {
  start = event.touches.length === 1 ? event.touches[0] : null;
}, { passive: true });
panels.addEventListener('touchend', (event) => {
  if (!start) return;
  const dx = event.changedTouches[0].clientX - start.clientX;
  const dy = event.changedTouches[0].clientY - start.clientY;
  start = null;
  if (Math.abs(dx) > 48 && Math.abs(dx) > Math.abs(dy) * 1.5) {
    select(active + (dx < 0 ? 1 : -1));
  }
}, { passive: true });

carousel.querySelector('[role="tablist"]').hidden = false;
