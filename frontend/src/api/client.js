import axios from 'axios';
const api=axios.create({baseURL:import.meta.env.VITE_API_URL||'https://localhost:7080/api'});
api.interceptors.request.use(config=>{const token=localStorage.getItem('schoolPortalToken');if(token)config.headers.Authorization=`Bearer ${token}`;return config;});
export default api;
