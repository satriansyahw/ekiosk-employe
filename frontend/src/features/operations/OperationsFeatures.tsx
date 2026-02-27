import React, { useState } from 'react';
import { UtensilsCrossed, CheckCircle2, Loader2, MessageSquare, Send } from 'lucide-react';
import api from '../../services/api';

export const MealVoucher: React.FC = () => {
    const [isClaiming, setIsClaiming] = useState(false);
    const [isClaimed, setIsClaimed] = useState(false);
    const [error, setError] = useState<string | null>(null);

    const handleClaim = async () => {
        setIsClaiming(true);
        setError(null);
        try {
            await api.post('/operations/meal-voucher/claim');
            setIsClaimed(true);
        } catch (err: any) {
            setError(err.response?.data?.error || 'Failed to claim voucher.');
        } finally {
            setIsClaiming(false);
        }
    };

    return (
        <div className="bg-slate-800/50 p-8 rounded-[2.5rem] border border-white/5 flex flex-col items-center">
            <div className="bg-emerald-500/20 p-6 rounded-full mb-6">
                <UtensilsCrossed className="text-emerald-400" size={48} />
            </div>

            <h3 className="text-2xl font-bold mb-2">Meal Voucher</h3>
            <p className="text-slate-400 text-center mb-8 max-w-[250px]">
                Claim your cafeteria credit for {new Date().toLocaleDateString('en-US', { day: 'numeric', month: 'long' })}
            </p>

            {error && (
                <div className="w-full bg-red-500/10 border border-red-500/20 text-red-400 p-4 rounded-xl mb-6 text-center text-sm">
                    {error}
                </div>
            )}

            {isClaimed ? (
                <div className="w-full py-4 bg-emerald-500/10 text-emerald-400 font-bold rounded-2xl flex items-center justify-center gap-2 border border-emerald-500/20">
                    <CheckCircle2 size={24} />
                    Successfully Claimed!
                </div>
            ) : (
                <button
                    onClick={handleClaim}
                    disabled={isClaiming}
                    className="w-full h-20 bg-emerald-500 hover:bg-emerald-600 disabled:opacity-50 text-white font-black text-2xl rounded-2xl transition-all shadow-[0_10px_30px_rgba(16,185,129,0.3)] active:scale-95 flex items-center justify-center gap-3"
                >
                    {isClaiming ? <Loader2 className="animate-spin" /> : 'CLAIM NOW'}
                </button>
            )}

            <p className="mt-4 text-xs text-slate-500 italic">Valid until 2:00 PM today</p>
        </div>
    );
};

export const SuggestionsForm: React.FC = () => {
    const [content, setContent] = useState('');
    const [isAnonymous, setIsAnonymous] = useState(false);
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [isSuccess, setIsSuccess] = useState(false);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setIsSubmitting(true);
        try {
            await api.post('/operations/suggestions', { title: 'Suggestion', content, isAnonymous });
            setIsSuccess(true);
            setContent('');
        } catch (err) {
            console.error('Failed to submit suggestion', err);
        } finally {
            setIsSubmitting(false);
        }
    };

    if (isSuccess) {
        return (
            <div className="flex flex-col items-center justify-center p-8 text-center bg-white/5 rounded-3xl border border-white/5 animate-in zoom-in-95">
                <div className="bg-brand-primary/20 p-4 rounded-full mb-4">
                    <CheckCircle2 size={32} className="text-brand-primary" />
                </div>
                <div className="font-bold text-lg mb-1">Feedback Received</div>
                <p className="text-slate-400 text-sm">Thank you for your input!</p>
                <button onClick={() => setIsSuccess(false)} className="mt-4 text-brand-primary font-bold">New Suggestion</button>
            </div>
        );
    }

    return (
        <form onSubmit={handleSubmit} className="space-y-4">
            <div className="flex items-center gap-3 mb-2">
                <MessageSquare className="text-brand-primary" size={20} />
                <h3 className="text-lg font-bold">Workplace Suggestions</h3>
            </div>

            <textarea
                placeholder="Share your ideas with us..."
                value={content}
                onChange={(e) => setContent(e.target.value)}
                required
                className="w-full bg-white/5 border border-white/10 rounded-2xl p-6 text-lg focus:border-brand-primary outline-none transition-all placeholder:text-slate-600 h-32"
            />

            <div className="flex items-center gap-10">
                <label className="flex items-center gap-3 cursor-pointer select-none">
                    <input
                        type="checkbox"
                        checked={isAnonymous}
                        onChange={(e) => setIsAnonymous(e.target.checked)}
                        className="w-6 h-6 rounded-lg bg-white/5 border-white/10"
                    />
                    <span className="text-slate-300">Submit Anonymously</span>
                </label>

                <button
                    type="submit"
                    disabled={!content || isSubmitting}
                    className="flex-1 h-14 bg-brand-primary rounded-2xl font-bold flex items-center justify-center gap-2 hover:opacity-90 disabled:opacity-50 transition-all shadow-lg"
                >
                    {isSubmitting ? <Loader2 className="animate-spin text-white" /> : <><Send size={20} /> Send</>}
                </button>
            </div>
        </form>
    );
};
