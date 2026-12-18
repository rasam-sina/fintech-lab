const el = id => document.getElementById(id);
let request = 0;

async function query(path, body, render) {
  const id = ++request;
  try {
    const response = await fetch(path, body === null ? {} : {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(body)
    });
    const data = await response.json().catch(() => null);
    if (id !== request) return;
    if (!response.ok) throw new Error(data?.error ?? 'Check the input values.');
    el('error').textContent = '';
    render(data);
  } catch (error) {
    if (id === request) el('error').textContent = error.message;
  }
}

let specs;
const menu = el('lessons');
const number = new Intl.NumberFormat('en-US');

function recalculate() {
  const values = Object.fromEntries([...el('inputs').querySelectorAll('input')]
    .map(field => [field.name, field.valueAsNumber]));
  el('status').textContent = 'Previous result';
  query('/lessons/' + menu.value, values, data => {
    for (const key of ['assets', 'liabilities', 'equity'])
      el(key).textContent = number.format(data[key]);
    el('status').textContent = data.balanced ? '✓ Balanced' : 'Review';
    el('note').textContent = data.note;
    const max = Math.max(data.assets, data.liabilities, 1);
    el('cash').style.width = data.assets / max * 100 + '%';
    el('claims').style.width = data.liabilities / max * 100 + '%';
    el('owned').style.width = Math.max(0, data.equity) / max * 100 + '%';
  });
}

function load() {
  const spec = specs[menu.selectedIndex];
  document.querySelector('h1').textContent = spec.title;
  document.querySelector('.intro').textContent = spec.question;
  el('inputs').replaceChildren(...spec.fields.map(field => {
    const label = document.createElement('label');
    label.className = 'row line';
    label.textContent = field.label;
    const input = document.createElement('input');
    Object.assign(input, { name: field.id, value: field.initial, type: 'number', min: 0, max: 1000000 });
    input.oninput = recalculate;
    label.append(input);
    return label;
  }));
  recalculate();
}
query('/lessons', null, data => {
  specs = data;
  for (const spec of specs) menu.add(new Option(spec.slug.split('-')[0] + '  /  ' + spec.title, spec.slug));
  menu.onchange = el('reset').onclick = load;
  load();
});
