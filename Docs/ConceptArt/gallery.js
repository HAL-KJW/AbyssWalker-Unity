const el = id => document.getElementById(id);
const page = el('viewer');
const strip = ['father', 'factory', 'boss', 'oblivion', 'style'].map(id => gallery.find(g => g.id === id));
let slide = 0;
let group = '전체';
let selected;
let position = 0;
let returnFocus;
const make = (tag, text, cls) => {
  const element = document.createElement(tag);
  if (text) element.textContent = text;
  if (cls) element.className = cls;
  return element;
};
const press = (button, yes) => button.setAttribute('aria-pressed', String(yes));
const local = location.protocol === 'file:';
if (!local) document.querySelector('.external').hidden = true;

// 파일로 직접 열 수 있게 통신 없이 목록을 표시한다.
function feature(n) {
  slide = (n + strip.length) % strip.length;
  const item = strip[slide];
  el('heroImage').src = item.views[0][1];
  el('heroImage').dataset.id = item.id;
  el('kicker').textContent = item.group + '  /  ' + item.state;
  el('heading').textContent = item.title;
  el('summary').textContent = item.note;
  el('pageno').textContent = '0' + (slide + 1) + ' / 0' + strip.length;
}
el('prevHero').onclick = () => feature(slide - 1);
el('nextHero').onclick = () => feature(slide + 1);
el('see').onclick = () => selectImage(strip[slide], 0);
function selectImage(item, idx) {
  if (!page.open) returnFocus = document.activeElement;
  const hash = '#' + item.id + (idx ? '/' + (idx + 1) : '');
  if (page.open) {
    history.replaceState(null, '', hash);
    openHash();
  } else location.hash = hash;
}
const groups = ['전체', ...new Set(gallery.map(g => g.group))];
for (const name of groups) {
  const button = make('button', name);
  button.onclick = () => { group = name; showList(); };
  el('groups').append(button);
}
for (const state of new Set(gallery.map(g => g.state))) el('state').add(new Option(state, state));
const normalize = s => s.toLowerCase().replace(/[\s_.-]/g,'');
function showList() {
  const q = normalize(el('find').value);
  const state = el('state').value;
  for (const b of el('groups').children) press(b, b.textContent === group);
  const grid = el('grid');
  grid.replaceChildren();
  let total = 0;
  for (const item of gallery) {
    if ((group !== '전체' && item.group !== group) || (state && item.state !== state)) continue;
    const matched = item.views.findIndex(v => normalize(v.join(' ')).includes(q));
    if (matched < 0 && !normalize([item.group,item.title,item.note,item.state].join(' ')).includes(q)) continue;
    total += item.views.length;
    const button = make('button', '', 'card');
    button.dataset.id = item.id;
    const box = make('span', '', 'thumb ' + item.fit);
    const img = make('img');
    img.alt = '';
    img.loading = 'lazy';
    img.src = item.views[0][1];
    const badge = {'이전 안':'prev', '확정':'confirm', '후보':'candidate'}[item.state] || '';
    box.append(img, make('span', item.state, 'badge ' + badge));
    if (item.views.length > 1) box.append(make('span', item.views.length + '장', 'number'));
    button.append(box, make('strong', item.title), make('small', item.group + '  /  ' + item.views[0][0]));
    button.onclick = () => selectImage(item, Math.max(0,matched));
    grid.append(button);
  }
  el('count').textContent = grid.childElementCount + '개 항목  ·  ' + total + '장';
  el('empty').hidden = !!total;
  el('reset').hidden = !q && !state && group === '전체';
}
el('find').oninput = showList;
el('state').onchange = showList;
el('reset').onclick = () => {
  el('find').value = el('state').value = '';
  group = '전체';
  showList();
};
function magnify(large) {
  const img = el('art');
  img.classList.toggle('large', large);
  el('zoom').textContent = large ? '맞춤' : '100%';
  el('zoom').setAttribute('aria-pressed', String(large));
  const port = img.parentElement;
  port.scrollLeft = (port.scrollWidth - port.clientWidth) / 2;
  port.scrollTop = (port.scrollHeight - port.clientHeight) / 2;
}
el('art').onclick = el('zoom').onclick = () => magnify(!el('art').classList.contains('large'));
function openHash() {
  const [key,index] = location.hash.slice(1).split('/');
  const data = gallery.find(g => g.id === key);
  if (!data) { if (page.open) page.close(); return; }
  const changed = selected !== data || !page.open;
  selected = data;
  position = Math.max(0, Math.min(data.views.length - 1, (parseInt(index, 10) || 1) - 1));
  if (changed) {
    el('name').textContent = data.title;
    el('tag').textContent = data.state;
    el('collection').textContent = data.group;
    el('description').textContent = data.note;
    el('faces').replaceChildren();
    data.views.forEach(([title],i) => {
      const b = make('button',title);
      b.onclick = () => selectImage(data,i);
      el('faces').append(b);
    });
    el('related').replaceChildren();
    for (const [title,url] of data.links) {
      if (!local && url.startsWith('file:')) continue;
      const link = make('a',title);
      link.href = url;
      link.target = '_blank';
      link.rel = 'noopener';
      link.append(document.querySelector('nav svg').cloneNode(true));
      el('related').append(link);
    }
    page.querySelector('aside').scrollTop = 0;
  }
  if (!page.open) page.showModal();
  const [label, image] = data.views[position];
  el('art').src = image;
  el('art').alt = data.title + ' · ' + label;
  el('original').href = image;
  el('position').textContent = label + '   ' + (position+1) + ' / ' + data.views.length;
  el('previous').hidden = el('next').hidden = data.views.length === 1;
  Array.from(el('faces').children).forEach((b,i) => press(b,i === position));
  magnify(false);
}
function advance(n) {
  selectImage(selected, (position + n + selected.views.length) % selected.views.length);
}
el('next').onclick = () => advance(1);
el('previous').onclick = () => advance(-1);
el('close').onclick = () => page.close();
page.addEventListener('close', () => {
  if (location.hash) history.replaceState(null,'',location.href.split('#')[0]);
  el('art').removeAttribute('src');
  returnFocus?.focus({preventScroll:true});
  returnFocus = null;
});
page.onclick = e => { if (e.target === page) page.close(); };
document.addEventListener('keydown', e => {
  if (page.open && ['ArrowLeft','ArrowRight'].includes(e.key)) {
    e.preventDefault();
    advance(e.key === 'ArrowRight' ? 1 : -1);
  }
});
window.addEventListener('hashchange',openHash);
feature(0);
showList();
openHash();
