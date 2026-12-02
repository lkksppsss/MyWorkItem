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

retry.addEventListener('click', checkConnection);
checkConnection();
