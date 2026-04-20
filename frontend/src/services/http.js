import axios from 'axios';
import router from '@/router';
import { clearSession } from '@/modules/auth/session';

const baseURL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5080';

const http = axios.create({
  baseURL,
  headers: { 'Content-Type': 'application/json' }
});

http.interceptors.response.use(
  (res) => res,
  (err) => {
    if (err.response?.status === 401) {
      clearSession();
      router.push({ name: 'login' });
    }
    return Promise.reject(err);
  }
);

export default http;
