import React, { useState } from 'react';
import { AlertTriangle, MapPin, Camera, Loader2, CheckCircle2 } from 'lucide-react';
import api from '../../services/api';

export const HazardReport: React.FC = () => {
    const [location, setLocation] = useState('');
    const [description, setDescription] = useState('');
    const [isSubmitting, setIsSubmitting] = useState(false);
    const [isSuccess, setIsSuccess] = useState(false);

    const handleSubmit = async (e: React.FormEvent) => {
        e.preventDefault();
        setIsSubmitting(true);
        try {
            await api.post('/hse/hazard-report', { location, description });
            setIsSuccess(true);
            setLocation('');
            setDescription('');
        } catch (err) {
            console.error('Failed to submit hazard report', err);
        } finally {
            setIsSubmitting(false);
        }
    };

    if (isSuccess) {
        return (
            <div className="flex flex-col items-center justify-center p-12 text-center animate-in zoom-in-95 duration-300">
                <div className="bg-emerald-500/20 p-6 rounded-full mb-6">
                    <CheckCircle2 size={64} className="text-emerald-400" />
                </div>
                <h3 className="text-2xl font-bold mb-2">Report Submitted!</h3>
                <p className="text-slate-400 max-w-xs">Thank you for keeping our workplace safe. The HSE team has been notified.</p>
                <button
                    onClick={() => setIsSuccess(false)}
                    className="mt-8 h-14 px-8 bg-white/10 hover:bg-white/20 rounded-xl font-bold transition-all"
                >
                    Submit Another Report
                </button>
            </div>
        );
    }

    return (
        <form onSubmit={handleSubmit} className="space-y-6">
            <div className="bg-amber-500/10 border border-amber-500/20 p-6 rounded-2xl flex items-start gap-4">
                <AlertTriangle className="text-amber-500 shrink-0" size={24} />
                <p className="text-amber-200/80 text-sm leading-relaxed">
                    <strong>Immediate Danger?</strong> If this is a life-threatening emergency, please notify nearby supervisors immediately.
                </p>
            </div>

            <div className="space-y-4">
                <div className="relative">
                    <MapPin className="absolute left-4 top-1/2 -translate-y-1/2 text-slate-500" size={20} />
                    <input
                        type="text"
                        placeholder="Work Area / Location"
                        value={location}
                        onChange={(e) => setLocation(e.target.value)}
                        required
                        className="w-full h-16 bg-white/5 border border-white/10 rounded-2xl pl-12 pr-4 text-lg focus:border-brand-accent outline-none transition-all placeholder:text-slate-600"
                    />
                </div>

                <textarea
                    placeholder="Describe the hazard in detail..."
                    value={description}
                    onChange={(e) => setDescription(e.target.value)}
                    required
                    rows={4}
                    className="w-full bg-white/5 border border-white/10 rounded-2xl p-6 text-lg focus:border-brand-accent outline-none transition-all placeholder:text-slate-600 resize-none"
                />

                <button
                    type="button"
                    className="w-full h-16 border-2 border-dashed border-white/10 hover:border-white/20 rounded-2xl flex items-center justify-center gap-3 text-slate-400 transition-all font-medium"
                >
                    <Camera size={24} />
                    Attach Photo (Optional)
                </button>
            </div>

            <button
                type="submit"
                disabled={isSubmitting}
                className="w-full h-16 bg-brand-accent hover:opacity-90 disabled:opacity-50 text-white font-bold text-xl rounded-2xl flex items-center justify-center gap-2 transition-all shadow-lg"
            >
                {isSubmitting ? <Loader2 className="animate-spin" /> : 'Submit Safety Report'}
            </button>
        </form>
    );
};
