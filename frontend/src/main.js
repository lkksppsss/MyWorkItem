import { feedback } from './ui.js';

const status = document.querySelector('#connection-status');
const retry = document.querySelector('#retry-button');

async function checkConnection() {
  retry.hidden = true;
  status.textContent = '正在檢查 API 與資料庫連線…';

  try {
    const response = await fetch('/api/health');
    if (!response.ok) throw new Error('Health check failed');

    const result = await response.json();
    if (result.database !== 'connected') throw new Error('Database is unavailable');

    status.textContent = '前端、API 與資料庫連線正常。';
  } catch {
    status.textContent = '連線失敗。請確認 API 與資料庫已啟動，再重試。';
    retry.hidden = false;
  }
}

const path = window.location.pathname.replace(/\/$/, '') || '/';
const detail = path.match(/^\/work-items\/([0-9]+)$/);
const editor = path.match(/^\/admin\/work-items\/([0-9]+)\/edit$/);
const isAdminPage = ['/admin/work-items', '/admin/work-items/new'].includes(path) || Boolean(editor);

if (path === '/work-items' || detail || isAdminPage) {
  initializeApp();
} else {
  document.querySelector('#connection-panel').hidden = false;
  retry.addEventListener('click', checkConnection);
  checkConnection();
}

async function initializeApp() {
  const sessionStatus = document.querySelector('#session-status');
  const loginPanel = document.querySelector('#login-panel');
  const loginForm = document.querySelector('#login-form');
  const loginStatus = document.querySelector('#login-status');
  const logout = document.querySelector('#logout-button');

  loginForm.addEventListener('submit', async event => {
    event.preventDefault();
    const submit = loginForm.querySelector('button');
    submit.disabled = true;
    feedback(loginStatus, '正在登入…');
    try {
      const response = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(Object.fromEntries(new FormData(loginForm))),
      });
      if (response.status === 401) {
        feedback(loginStatus, '帳號或密碼錯誤。', 'error');
        return;
      }
      if (!response.ok) throw new Error('Login failed');
      window.location.reload();
    } catch {
      feedback(loginStatus, '登入失敗，請重試。', 'error');
    } finally {
      submit.disabled = false;
    }
  });

  logout.addEventListener('click', async () => {
    logout.disabled = true;
    try {
      const response = await fetch('/api/auth/logout', { method: 'POST' });
      if (!response.ok && response.status !== 401) throw new Error('Logout failed');
      window.location.assign('/work-items');
    } catch {
      feedback(sessionStatus, '登出失敗，請重試。', 'error');
      logout.disabled = false;
    }
  });

  feedback(sessionStatus, '正在檢查登入狀態…');
  try {
    const response = await fetch('/api/auth/session');
    if (response.status === 401) {
      feedback(sessionStatus);
      loginPanel.hidden = false;
      return;
    }
    if (!response.ok) throw new Error('Session lookup failed');

    const session = await response.json();
    feedback(sessionStatus);
    document.querySelector('#account-name').textContent = session.loginName;
    document.querySelector('#account-nav').hidden = false;
    document.querySelector('#admin-nav').hidden = !session.canManage;
    document.querySelector(isAdminPage ? '#admin-nav' : '#work-items-nav')
      .setAttribute('aria-current', 'page');
    document.querySelector('#app').hidden = false;

    if (isAdminPage && !session.canManage) {
      document.querySelector('#restricted-panel').hidden = false;
    } else if (isAdminPage) {
      const { showAdminList, showEditor } = await import('./admin.js');
      if (path === '/admin/work-items') showAdminList();
      else showEditor(editor?.[1]);
    } else if (detail) {
      const { showDetail } = await import('./detail.js');
      showDetail(detail[1]);
    } else {
      await import('./work-items.js');
    }
  } catch {
    feedback(sessionStatus, '無法載入頁面，請重新整理後再試。', 'error');
  }
}
