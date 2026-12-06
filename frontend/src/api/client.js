import axios from 'axios';
import { API_URL } from './baseUrl';

export const TOKEN_KEY = 'schoolPortalToken';
export const USER_KEY = 'schoolPortalUser';

const api = axios.create({ baseURL: API_URL });

/** Request interceptor: sends the JWT in the Authorization header of every API call. */
export function attachToken(config) {
  const token = localStorage.getItem(TOKEN_KEY);

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
}

/** Response interceptor: an expired or invalid token (401) ends the session. A wrong password at login is not a session error. */
export function handleResponseError(error) {
  const url = error?.config?.url ?? '';

  if (error?.response?.status === 401 && !url.toLowerCase().includes('/auth/')) {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    window.dispatchEvent(new Event('auth:unauthorized'));
  }

  return Promise.reject(error);
}

api.interceptors.request.use(attachToken);
api.interceptors.response.use((response) => response, handleResponseError);

export default api;
