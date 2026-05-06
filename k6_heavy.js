import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  scenarios: {
    heavy: {
      executor: 'constant-vus',
      vus: 3,              // немного, чтобы не утонуть в очереди
      duration: '2m',
    },
  },
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<800'], // можно ослабить для тяжёлых прогонов
  },
};

const BASE = __ENV.BASE_URL || 'http://localhost:5000';

export default function () {
  // maxLength повышаем, чтобы воркеры реально работали
  const payload = JSON.stringify({ hash: __ENV.HASH || '098f6bcd4621d373cade4e832627b4f6', maxLength: Number(__ENV.MAXLEN || 5) });

  const r1 = http.post(`${BASE}/api/hash/crack`, payload, { headers: { 'Content-Type': 'application/json' } });
  check(r1, { created: (r) => r.status === 200 });

  const id = r1.json('requestId');
  if (!id) return;

  // редкий поллинг, чтобы не забивать менеджер
  for (let i = 0; i < 60; i++) {
    const r2 = http.get(`${BASE}/api/hash/status?requestId=${id}`);
    check(r2, { 'status ok': (r) => r.status === 200 });

    const st = r2.json('status');
    if (st === 'READY' || st === 'ERROR') break;

    sleep(1); // 1 раз в секунду
  }
}