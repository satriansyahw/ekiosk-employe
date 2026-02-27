import { useEffect, useCallback, useRef } from 'react';
import { useAuthStore } from '../store/authStore';

export const useInactivityTimer = (timeoutMs: number = 60000) => {
    const logout = useAuthStore((state) => state.logout);
    const isAuthenticated = useAuthStore((state) => state.isAuthenticated);
    const timerRef = useRef<any>(null);

    const resetTimer = useCallback(() => {
        if (timerRef.current) {
            clearTimeout(timerRef.current);
        }
        if (isAuthenticated) {
            timerRef.current = setTimeout(() => {
                console.log('Inactivity timeout reached. Logging out...');
                logout();
            }, timeoutMs);
        }
    }, [isAuthenticated, logout, timeoutMs]);

    useEffect(() => {
        if (!isAuthenticated) return;

        const events = ['mousedown', 'mousemove', 'keypress', 'scroll', 'touchstart'];

        events.forEach(event => {
            window.addEventListener(event, resetTimer);
        });

        resetTimer();

        return () => {
            if (timerRef.current) {
                clearTimeout(timerRef.current);
            }
            events.forEach(event => {
                window.removeEventListener(event, resetTimer);
            });
        };
    }, [isAuthenticated, resetTimer]);
};
