import axios from 'axios';
import { loadAuth, clearAuth } from '../auth/authStorage';

// One axios instance for the whole app. Every feature file in src/api uses it.
// The API address comes from VITE_API_URL (see .env.example), with a local default.
const client = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5155',
});

// Before every request: attach the login token, if we have one.
client.interceptors.request.use((config) => {
  const auth = loadAuth();
  if (auth) {
    config.headers.Authorization = `Bearer ${auth.token}`;
  }
  return config;
});

// After every response: if the token is no longer accepted (expired or invalid),
// log out and go to the login page. Login itself is excluded so its error can be shown.
client.interceptors.response.use(
  (response) => response,
  (error) => {
    const isLoginCall = error.config?.url?.startsWith('/api/auth/');
    if (error.response?.status === 401 && !isLoginCall) {
      clearAuth();
      window.location.href = '/login';
    }
    return Promise.reject(error);
  },
);

// Turns any API error into a sentence we can show the user.
// The API always sends errors as { "message": "..." }.
export function getErrorMessage(error) {
  return error.response?.data?.message ?? 'Could not reach the server. Please try again.';
}

export default client;
