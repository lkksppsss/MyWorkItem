export function feedback(element, message = '', tone = '') {
  element.textContent = message;
  element.dataset.tone = tone;
  element.hidden = !message;
}

export async function api(path, options) {
  const response = await fetch(path, options);
  if (response.status === 401) window.location.reload();
  return response;
}

export function listQuery(oldestFirst, page) {
  const query = new URLSearchParams();
  if (oldestFirst) query.set('oldestFirst', 'true');
  if (page > 1) query.set('page', page);
  return query.size ? `?${query}` : '';
}

export function listState() {
  const query = new URLSearchParams(window.location.search);
  const page = Number(query.get('page'));
  return {
    oldestFirst: query.get('oldestFirst') === 'true',
    page: Number.isSafeInteger(page) && page > 0 ? page : 1,
  };
}
