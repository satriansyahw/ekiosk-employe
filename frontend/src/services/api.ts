import axios from 'axios';
import { useAuthStore } from '../store/authStore';

const api = axios.create({
    baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5001/api/v1',
    headers: {
        'Content-Type': 'application/json',
    },
});

// Request Interceptor for Correlation ID and Auth Token
api.interceptors.request.use((config) => {
    const token = useAuthStore.getState().token;
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }

    // Kiosk Identifier from Env
    const kioskId = import.meta.env.VITE_KIOSK_ID || 'KIOSK-DEV-01';
    config.headers['X-Kiosk-Id'] = kioskId;

    return config;
});

// Response Interceptor for Auto-Logout on 401
api.interceptors.response.use(
    (response) => response,
    (error) => {
        if (error.response?.status === 401) {
            useAuthStore.getState().logout();
            window.location.href = '/';
        }
        return Promise.reject(error);
    }
);

export default api;
