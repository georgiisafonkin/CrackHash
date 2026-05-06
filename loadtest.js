import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  vus: 20,           // виртуальные пользователи
  duration: '30s',   // длительность
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<500'],
  },
};

const BASE = __ENV.BASE_URL || 'http://localhost:5000';

export default function () {
  // 1) стартуем задачу
  const payload = JSON.stringify({ hash: '098f6bcd4621d373cade4e832627b4f6', maxLength: 3 });
  const r1 = http.post(`${BASE}/api/hash/crack`, payload, { headers: { 'Content-Type': 'application/json' } });
  check(r1, { 'created': (r) => r.status === 200 });

  const id = r1.json('requestId');
  if (!id) return;

  // 2) опрашиваем статус
  for (let i = 0; i < 10; i++) {
    const r2 = http.get(`${BASE}/api/hash/status?requestId=${id}`);
    check(r2, { 'status ok': (r) => r.status === 200 });
    const st = r2.json('status');
    if (st === 'READY' || st === 'ERROR') break;
    sleep(0.2);
  }
}