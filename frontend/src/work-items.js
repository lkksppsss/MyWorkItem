import { api, feedback, listQuery, listState } from './ui.js';

const pageSize = 10;
const panel = document.querySelector('#work-items-panel');
const sort = document.querySelector('#work-items-sort');
const rows = document.querySelector('#work-items-rows');
const selectionActions = document.querySelector('#selection-actions');
const selectAll = document.querySelector('#select-all-items');
const confirmItems = document.querySelector('#confirm-items');
const status = document.querySelector('#work-items-status');
const retry = document.querySelector('#list-retry-button');
const pagination = document.querySelector('#list-pagination');
const previous = document.querySelector('#previous-page');
const next = document.querySelector('#next-page');
const pageNumber = document.querySelector('#page-number');

const initial = listState();
let oldestFirst = initial.oldestFirst;
let page = initial.page;
let items = [];
let busy = false;
const selectedIds = new Set();

function visibleItems() {
  return items.slice((page - 1) * pageSize, page * pageSize);
}

function pageCount() {
  return Math.max(1, Math.ceil(items.length / pageSize));
}

function updateControls() {
  const pendingCount = visibleItems().filter(item => !item.isConfirmed).length;
  sort.disabled = busy;
  selectAll.disabled = busy || pendingCount === 0;
  selectAll.checked = pendingCount > 0 && selectedIds.size === pendingCount;
  selectAll.indeterminate = selectedIds.size > 0 && selectedIds.size < pendingCount;
  confirmItems.disabled = busy || selectedIds.size === 0;
  previous.disabled = busy || page <= 1;
  next.disabled = busy || page >= pageCount();
  rows.querySelectorAll('input[data-pending], button').forEach(control => { control.disabled = busy; });
}

function setBusy(value) {
  busy = value;
  updateControls();
}

function renderItems() {
  const itemRows = document.createDocumentFragment();
  const detailQuery = listQuery(oldestFirst, page);
  for (const item of visibleItems()) {
    const row = document.createElement('li');
    row.classList.toggle('is-selected', selectedIds.has(item.id));

    const checkbox = document.createElement('input');
    checkbox.type = 'checkbox';
    checkbox.checked = selectedIds.has(item.id);
    checkbox.disabled = item.isConfirmed || busy;
    checkbox.setAttribute('aria-label', `選取 ${item.title}`);
    if (!item.isConfirmed) {
      checkbox.dataset.pending = '';
      checkbox.addEventListener('change', () => {
        if (checkbox.checked) selectedIds.add(item.id);
        else selectedIds.delete(item.id);
        row.classList.toggle('is-selected', checkbox.checked);
        updateControls();
      });
    }

    const caption = document.createElement('div');
    caption.className = 'todo-caption';
    const title = document.createElement('a');
    title.href = `/work-items/${item.id}${detailQuery}`;
    title.textContent = item.title;
    const id = document.createElement('small');
    id.textContent = `#${item.id}`;
    caption.append(title, id);

    const badge = document.createElement('span');
    badge.className = item.isConfirmed ? 'todo-state is-confirmed' : 'todo-state';
    badge.textContent = item.isConfirmed ? '已確認' : '待確認';
    row.append(checkbox, caption, badge);

    if (item.isConfirmed) {
      const revoke = document.createElement('button');
      revoke.type = 'button';
      revoke.textContent = '撤銷';
      revoke.setAttribute('aria-label', `撤銷 ${item.title} 的確認`);
      revoke.addEventListener('click', () => revokeItem(item));
      row.append(revoke);
    }

    itemRows.append(row);
  }

  rows.replaceChildren(itemRows);
  rows.hidden = selectionActions.hidden = items.length === 0;
  pagination.hidden = pageCount() === 1;
  pageNumber.textContent = `第 ${page} 頁，共 ${pageCount()} 頁`;
  history.replaceState(null, '', `/work-items${detailQuery}`);
  updateControls();
}

function sortItems() {
  const direction = oldestFirst ? 1 : -1;
  items.sort((left, right) => {
    if (left.createdAt < right.createdAt) return -direction;
    if (left.createdAt > right.createdAt) return direction;
    return (left.id - right.id) * direction;
  });
}

async function loadItems() {
  retry.hidden = true;
  setBusy(true);
  feedback(status, '正在載入工作項目…');

  try {
    const response = await api('/api/work-items');
    if (!response.ok) throw new Error('List request failed');
    items = await response.json();
    sortItems();
    page = Math.min(page, pageCount());
    const pendingIds = new Set(visibleItems().filter(item => !item.isConfirmed).map(item => item.id));
    for (const id of selectedIds) {
      if (!pendingIds.has(id)) selectedIds.delete(id);
    }
    renderItems();
    feedback(status, items.length ? '' : '目前沒有工作項目。');
  } catch {
    sort.value = String(oldestFirst);
    feedback(status, '無法載入工作項目，請重試。', 'error');
    retry.hidden = false;
  } finally {
    setBusy(false);
  }
}

async function changeConfirmation(path, options, onSuccess, successMessage) {
  setBusy(true);
  retry.hidden = true;
  try {
    const response = await api(path, options);
    if (!response.ok) throw new Error('Confirmation request failed');
    onSuccess();
    renderItems();
    feedback(status, successMessage, 'success');
  } catch {
    feedback(status, '操作失敗，請重試。', 'error');
  } finally {
    setBusy(false);
  }
}

selectAll.addEventListener('change', () => {
  selectedIds.clear();
  if (selectAll.checked) {
    for (const item of visibleItems()) {
      if (!item.isConfirmed) selectedIds.add(item.id);
    }
  }
  renderItems();
});

confirmItems.addEventListener('click', () => {
  const count = selectedIds.size;
  changeConfirmation('/api/work-items/confirmations', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ workItemIds: [...selectedIds] }),
  }, () => {
    for (const item of visibleItems()) {
      if (selectedIds.has(item.id)) item.isConfirmed = true;
    }
    selectedIds.clear();
  }, `已確認 ${count} 個項目。`);
});

function revokeItem(item) {
  if (!window.confirm(`要撤銷「${item.title}」的確認嗎？`)) return;
  changeConfirmation(`/api/work-items/${item.id}/confirmation`, { method: 'DELETE' }, () => {
    item.isConfirmed = false;
  }, '已撤銷確認。');
}

function turnPage(offset) {
  page += offset;
  selectedIds.clear();
  renderItems();
  feedback(status);
}

previous.addEventListener('click', () => turnPage(-1));
next.addEventListener('click', () => turnPage(1));
sort.addEventListener('change', () => {
  oldestFirst = sort.value === 'true';
  page = 1;
  selectedIds.clear();
  sortItems();
  renderItems();
});
retry.addEventListener('click', () => loadItems());
sort.value = String(oldestFirst);
panel.hidden = false;
loadItems();
