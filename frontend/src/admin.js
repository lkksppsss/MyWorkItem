import { api, feedback } from './ui.js';

const adminPath = '/admin/work-items';
const adminApi = `/api${adminPath}`;

export async function showAdminList() {
  const panel = document.querySelector('#admin-panel');
  const list = document.querySelector('#admin-items');
  const status = document.querySelector('#admin-status');
  panel.hidden = false;
  feedback(status, '正在載入工作項目…');

  try {
    const response = await api('/api/work-items');
    if (!response.ok) throw new Error('List request failed');
    const items = await response.json();
    for (const item of items) {
      const row = document.createElement('li');
      const caption = document.createElement('div');
      caption.className = 'todo-caption';
      const title = document.createElement('span');
      title.textContent = item.title;
      const id = document.createElement('small');
      id.textContent = `#${item.id}`;
      caption.append(title, id);

      const edit = document.createElement('a');
      edit.className = 'button';
      edit.href = `${adminPath}/${item.id}/edit`;
      edit.textContent = '編輯';
      edit.setAttribute('aria-label', `編輯 ${item.title}`);

      const remove = document.createElement('button');
      remove.type = 'button';
      remove.className = 'danger';
      remove.textContent = '刪除';
      remove.setAttribute('aria-label', `刪除 ${item.title}`);
      remove.addEventListener('click', async () => {
        if (!window.confirm(`確定要刪除「${item.title}」嗎？`)) return;
        remove.disabled = true;
        try {
          const result = await api(`${adminApi}/${item.id}`, { method: 'DELETE' });
          if (!result.ok) throw new Error('Delete failed');
          row.remove();
          feedback(status, list.childElementCount ? '刪除成功。' : '刪除成功。目前沒有工作項目。', 'success');
        } catch {
          feedback(status, '刪除失敗，請重試。', 'error');
          remove.disabled = false;
        }
      });

      row.append(caption, edit, remove);
      list.append(row);
    }

    const action = new URLSearchParams(window.location.search).get('saved');
    if (action === 'created' || action === 'updated') {
      feedback(status, action === 'created' ? '新增成功。' : '更新成功。', 'success');
      history.replaceState(null, '', adminPath);
    } else {
      feedback(status, items.length ? '' : '目前沒有工作項目。');
    }
  } catch {
    feedback(status, '無法載入管理列表，請重新整理後再試。', 'error');
  }
}

export async function showEditor(id) {
  const panel = document.querySelector('#editor-panel');
  const heading = document.querySelector('#editor-heading');
  const form = document.querySelector('#editor-form');
  const title = document.querySelector('#editor-title');
  const description = document.querySelector('#editor-description');
  const titleError = document.querySelector('#editor-title-error');
  const status = document.querySelector('#editor-status');
  const submit = form.querySelector('button');
  panel.hidden = false;

  if (id) {
    heading.textContent = '編輯工作項目';
    feedback(status, '正在載入工作項目…');
    try {
      const response = await api(`/api/work-items/${id}`);
      if (response.status === 404) {
        feedback(status, '找不到這個工作項目。', 'error');
        return;
      }
      if (!response.ok) throw new Error('Editor lookup failed');
      const item = await response.json();
      title.value = item.title;
      description.value = item.description ?? '';
      feedback(status);
    } catch {
      feedback(status, '無法載入工作項目，請重新整理後再試。', 'error');
      return;
    }
  }

  title.addEventListener('input', () => {
    feedback(titleError);
    title.removeAttribute('aria-invalid');
  });
  form.addEventListener('submit', async event => {
    event.preventDefault();
    const titleValue = title.value.trim();
    if (titleValue.length === 0 || titleValue.length > 200) {
      feedback(titleError, titleValue ? '標題最多 200 字。' : '請輸入標題。', 'error');
      title.setAttribute('aria-invalid', 'true');
      title.focus();
      return;
    }

    submit.disabled = true;
    feedback(status, '正在儲存…');
    try {
      const response = await api(id ? `${adminApi}/${id}` : adminApi, {
        method: id ? 'PUT' : 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title: titleValue, description: description.value.trim() || null }),
      });
      if (!response.ok) throw new Error('Save failed');
      window.location.assign(`${adminPath}?saved=${id ? 'updated' : 'created'}`);
    } catch {
      feedback(status, '儲存失敗，輸入內容已保留。', 'error');
    } finally {
      submit.disabled = false;
    }
  });
  form.hidden = false;
}
