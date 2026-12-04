import { api, feedback, listQuery, listState } from './ui.js';

export async function showDetail(id) {
  const panel = document.querySelector('#detail-panel');
  const status = document.querySelector('#detail-status');
  const { oldestFirst, page } = listState();
  document.querySelector('#detail-back').href = `/work-items${listQuery(oldestFirst, page)}`;
  panel.hidden = false;
  feedback(status, '正在載入詳情…');

  try {
    const response = await api(`/api/work-items/${id}`);
    if (response.status === 404) {
      feedback(status, '找不到這個工作項目。', 'error');
      return;
    }
    if (!response.ok) throw new Error('Detail request failed');
    const item = await response.json();
    const values = {
      id: `#${item.id}`,
      title: item.title,
      description: item.description || '無描述',
      state: item.isConfirmed ? '已確認' : '待確認',
      created: formatTaipeiTime(item.createdAt),
      updated: formatTaipeiTime(item.updatedAt),
    };
    for (const [field, value] of Object.entries(values)) {
      document.querySelector(`#detail-${field}`).textContent = value;
    }
    feedback(status);
    document.querySelector('#detail-fields').hidden = false;
  } catch {
    feedback(status, '無法載入詳情，請重新整理後再試。', 'error');
  }
}

function formatTaipeiTime(value) {
  return value.slice(0, 19).replace('T', ' ').replaceAll('-', '/');
}
