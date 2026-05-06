import http from 'k6/http';
import { check } from 'k6';

export const options = {
  vus: 50,
  duration: '30s',
  thresholds: {
    http_req_failed: ['rate<0.01'],
    http_req_duration: ['p(95)<200'], // для простого GET можно держать строже
  },
};

const BASE = __ENV.BASE_URL || 'http://localhost:5000';
const ID = __ENV.REQUEST_ID || '5b034575-7fb5-4b64-ac53-1d84ad118839'; // обязателен

export default function () {
  const r = http.get(`${BASE}/api/hash/status?requestId=${ID}`);
  check(r, { ok: (resp) => resp.status === 200 });
}