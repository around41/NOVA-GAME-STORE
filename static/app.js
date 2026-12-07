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
  gamesEl.innerHTML = '<p class="muted">Загружаем...</p>';
  try {
    const r = await fetch('/api/games?q=' + encodeURIComponent(q.value));
    if (!r.ok) throw new Error('HTTP ' + r.status);
    const d = await r.json();
    totalEl.textContent = Number(d.total).toLocaleString('ru-RU');
    gamesEl.innerHTML = d.games.length
      ? d.games.map(g => '<article class="game"><h3>' + esc(g.name) +
        '</h3><p>' + esc(g.developer || 'Разработчик не указан') +
        '</p><a target="_blank" rel="noopener" href="' + esc(g.store_url || '#') +
        '">ОФИЦИАЛЬНАЯ СТРАНИЦА ↗</a></article>').join('')
      : '<p class="muted">Каталог пока пуст. Нажми «ОБНОВИТЬ», чтобы импортировать реальные данные SteamSpy.</p>';
  } catch (e) {
    gamesEl.innerHTML = '<p class="muted">Не удалось загрузить каталог. Проверьте подключение к серверу.</p>';
  }
}

async function syncCatalog() {
  const button = document.querySelector('#refresh');
  button.disabled = true;
  button.textContent = 'ИМПОРТ...';
  statusEl.textContent = 'Подключаемся к SteamSpy. Импорт может занять несколько минут...';
  try {
    const r = await fetch('/api/sync', { method: 'POST' });
    const data = await r.json();
    if (!r.ok) throw new Error(data.detail || ('HTTP ' + r.status));
    statusEl.textContent = 'Обработано записей: ' +
      Number(data.processed).toLocaleString('ru-RU') +
      '. Уникальных игр в базе: ' +
      Number(data.unique_games_in_database).toLocaleString('ru-RU') +
      (data.target_reached ? '. Цель 10 000 достигнута!' : '. Цель: 10 000.');
    q.value = '';
    await load();
  } catch (e) {
    statusEl.textContent = 'Импорт не завершён: ' + e.message +
      '. Попробуй позже — SteamSpy может ограничивать запросы.';
  } finally {
    button.disabled = false;
    button.textContent = 'ОБНОВИТЬ';
  }
}

document.querySelector('#search').onclick = load;
document.querySelector('#refresh').onclick = syncCatalog;
q.addEventListener('keydown', e => { if (e.key === 'Enter') load(); });
load();
