const gamesEl = document.querySelector('#games');
const totalEl = document.querySelector('#total');
const q = document.querySelector('#q');
const statusEl = document.querySelector('#status');

function esc(s) {
  return String(s ?? '').replace(/[&<>"']/g, c => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
  }[c]));
}

async function load() {
  gamesEl.innerHTML = '<p class="muted">Загружаем каталог...</p>';
  try {
    const r = await fetch('/api/games?q=' + encodeURIComponent(q.value));
    if (!r.ok) throw new Error('HTTP ' + r.status);
    const d = await r.json();
    totalEl.textContent = Number(d.total).toLocaleString('ru-RU');
    gamesEl.innerHTML = d.games.length
      ? d.games.map(g => '<article class="game"><h3>' + esc(g.name) +
        '</h3><p>' + esc(g.developer || 'Разработчик не указан') +
        '</p><a target="_blank" rel="noopener" href="' + esc(g.store_url || '#') +
        '">КАРТОЧКА ИГРЫ ↗</a></article>').join('')
      : '<p class="muted">Каталог пока пуст. Нажми «ЗАГРУЗИТЬ ИГРЫ», чтобы добавить реальные записи.</p>';
  } catch (e) {
    gamesEl.innerHTML = '<p class="muted">Не удалось загрузить каталог. Проверь подключение.</p>';
  }
}

async function syncCatalog() {
  const button = document.querySelector('#refresh');
  button.disabled = true;
  button.textContent = 'ЗАГРУЗКА...';
  statusEl.textContent = 'Получаем открытые сведения об играх. Одна загрузка добавляет до 5 000 записей и может занять несколько минут...';
  try {
    const r = await fetch('/api/sync', { method: 'POST' });
    const data = await r.json();
    if (!r.ok) throw new Error(data.detail || ('HTTP ' + r.status));
    statusEl.textContent = 'Новых записей в этом цикле: ' +
      Number(data.processed).toLocaleString('ru-RU') +
      '. Всего уникальных игр: ' +
      Number(data.unique_games_in_database).toLocaleString('ru-RU') +
      '. Цель: 50 000.' +
      (data.target_reached ? ' Цель достигнута!' : ' Нажми «ЗАГРУЗИТЬ ИГРЫ» ещё раз для следующей партии.');
    q.value = '';
    await load();
  } catch (e) {
    statusEl.textContent = 'Загрузка не завершена: ' + e.message +
      '. Попробуй ещё раз позже.';
  } finally {
    button.disabled = false;
    button.textContent = 'ЗАГРУЗИТЬ ИГРЫ';
  }
}

document.querySelector('#search').onclick = load;
document.querySelector('#refresh').onclick = syncCatalog;
q.addEventListener('keydown', e => { if (e.key === 'Enter') load(); });
load();
