import React, { useState } from 'react';
import api from '../../services/api';
import { useAuthStore } from '../../store/authStore';
import NumericKeypad from './components/NumericKeypad';
import { ShieldCheck, User, ArrowLeft, Loader2 } from 'lucide-react';

const LoginScreen: React.FC = () => {
    const [step, setStep] = useState<1 | 2>(1);
    const [nik, setNik] = useState('');
    const [pin, setPin] = useState('');
    const [error, setError] = useState<string | null>(null);
    const [isLoading, setIsLoading] = useState(false);

    const setAuth = useAuthStore(state => state.setAuth);

    const handleCheckNik = async () => {
        if (!nik) return;
        setIsLoading(true);
        setError(null);
        try {
            await api.get(`/auth/check-nik/${nik.trim()}`);
            setStep(2);
        } catch (err: any) {
            setError(err.response?.data?.error || 'Employee not found or inactive.');
        } finally {
            setIsLoading(false);
        }
    };

    const handleLogin = async (pinOverride?: string) => {
        const pinToUse = pinOverride || pin;
        if (pinToUse.length !== 6) return;

        setIsLoading(true);
        setError(null);
        try {
            const response = await api.post('/auth/login', { nik: nik.trim(), pin: pinToUse });
            const { value } = response.data;
            setAuth(value, value.token);
        } catch (err: any) {
            setError(err.response?.data?.error || 'Authentication failed.');
            setPin(''); // Clear PIN on error
        } finally {
            setIsLoading(false);
        }
    };

    const handleKeypadInput = (val: string) => {
        if (step === 2 && pin.length < 6) {
            const newPin = pin + val;
            setPin(newPin);
            if (newPin.length === 6) {
                // Pass newPin directly to avoid stalemate closure
                setTimeout(() => handleLogin(newPin), 300);
            }
        }
    };

    return (
        <div className="min-h-screen bg-slate-900 flex flex-col items-center justify-center p-4">
            <div className="w-full max-w-md bg-slate-800/80 backdrop-blur-xl rounded-[2.5rem] p-8 shadow-2xl border border-white/10">
                <div className="flex justify-center mb-8">
                    <div className="bg-brand-primary/20 p-4 rounded-3xl">
                        <ShieldCheck className="text-brand-primary" size={48} />
                    </div>
                </div>

                <h1 className="text-3xl font-bold text-center mb-2">EKiosk Login</h1>
                <p className="text-slate-400 text-center mb-8">Secure Access for Employees</p>

                {error && (
                    <div className="bg-red-500/10 border border-red-500/20 text-red-400 p-4 rounded-2xl mb-6 text-center text-sm">
                        {error}
                    </div>
                )}

                {step === 1 ? (
                    <div className="space-y-6">
                        <div className="relative">
                            <User className="absolute left-4 top-1/2 -translate-y-1/2 text-slate-500" size={20} />
                            <input
                                type="text"
                                placeholder="Enter NIK (Employee ID)"
                                value={nik}
                                onChange={(e) => setNik(e.target.value)}
                                className="w-full h-16 bg-slate-700/50 border border-white/10 rounded-2xl pl-12 pr-4 text-xl focus:border-brand-primary outline-none transition-all"
                            />
                        </div>
                        <button
                            onClick={handleCheckNik}
                            disabled={!nik || isLoading}
                            className="w-full h-16 bg-brand-primary hover:bg-brand-primary/80 disabled:opacity-50 disabled:cursor-not-allowed text-white font-bold text-xl rounded-2xl flex items-center justify-center gap-2 transition-all"
                        >
                            {isLoading ? <Loader2 className="animate-spin" /> : 'Next'}
                        </button>
                    </div>
                ) : (
                    <div className="space-y-6 animate-in fade-in slide-in-from-right-4 duration-300">
                        <div className="flex items-center gap-4 mb-4">
                            <button
                                onClick={() => setStep(1)}
                                className="p-2 hover:bg-white/5 rounded-full text-slate-400"
                            >
                                <ArrowLeft size={20} />
                            </button>
                            <div className="text-slate-300">
                                <span className="text-slate-500 text-sm block">Welcome, NIK</span>
                                <span className="font-bold">{nik}</span>
                            </div>
                        </div>

                        <div className="flex justify-center gap-3 mb-8">
                            {[...Array(6)].map((_, i) => (
                                <div
                                    key={i}
                                    className={`w-4 h-4 rounded-full border-2 transition-all duration-200 ${i < pin.length
                                        ? 'bg-brand-primary border-brand-primary scale-110 shadow-[0_0_10px_rgba(26,86,219,0.5)]'
                                        : 'border-slate-600'
                                        }`}
                                />
                            ))}
                        </div>

                        <NumericKeypad
                            onInput={handleKeypadInput}
                            onDelete={() => setPin(prev => prev.slice(0, -1))}
                            onClear={() => setPin('')}
                            scrambled={false}
                        />

                        <button
                            onClick={() => handleLogin()}
                            disabled={pin.length !== 6 || isLoading}
                            className="w-full h-16 mt-4 bg-brand-primary hover:bg-brand-primary/80 disabled:opacity-30 disabled:cursor-not-allowed text-white font-bold text-xl rounded-2xl flex items-center justify-center gap-2 transition-all shadow-lg active:scale-95"
                        >
                            {isLoading ? <Loader2 className="animate-spin" /> : 'LOGIN'}
                        </button>
                    </div>
                )}
            </div>

            <p className="mt-8 text-slate-500 text-sm">Industrial Self-Service Terminal v1.0</p>
        </div>
    );
};

export default LoginScreen;
