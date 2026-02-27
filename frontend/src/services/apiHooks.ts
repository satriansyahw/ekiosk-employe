import { useQuery } from '@tanstack/react-query';
import api from './api';

// ESS Hooks
export const useProfile = () => {
    return useQuery({
        queryKey: ['profile'],
        queryFn: async () => {
            const { data } = await api.get('/ess/profile');
            return data.data;
        },
    });
};

export const usePayslips = () => {
    return useQuery({
        queryKey: ['payslips'],
        queryFn: async () => {
            const { data } = await api.get('/ess/payslips');
            return data.data;
        },
    });
};

export const useLeaveBalance = () => {
    return useQuery({
        queryKey: ['leave-balance'],
        queryFn: async () => {
            const { data } = await api.get('/ess/leave-balance');
            return data.data;
        },
    });
};

// Health Check Hook
export const useHeartbeat = () => {
    return useQuery({
        queryKey: ['heartbeat'],
        queryFn: async () => {
            const { data } = await api.get('/session/heartbeat');
            return data;
        },
        refetchInterval: 30000, // Check every 30s
    });
};
