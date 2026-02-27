import React, { useState } from 'react';
import { FileText, Calendar, ChevronRight } from 'lucide-react';
import Modal from '../../components/shared/Modal';

export const PayslipList: React.FC = () => {
    const [selectedPayslip, setSelectedPayslip] = useState<string | null>(null);

    // Mock data for initial implementation
    const payslips = [
        { id: '1', period: 'October 2026', date: '2026-10-25' },
        { id: '2', period: 'September 2026', date: '2026-09-25' },
        { id: '3', period: 'August 2026', date: '2026-08-25' },
    ];

    return (
        <div className="space-y-4">
            {payslips.map(slip => (
                <button
                    key={slip.id}
                    onClick={() => setSelectedPayslip(slip.period)}
                    className="w-full flex items-center justify-between p-6 bg-white/5 hover:bg-white/10 rounded-2xl border border-white/5 transition-all active:scale-[0.98]"
                >
                    <div className="flex items-center gap-4">
                        <div className="p-3 bg-brand-primary/20 rounded-xl">
                            <FileText className="text-brand-primary" size={24} />
                        </div>
                        <div className="text-left">
                            <div className="font-bold text-lg">{slip.period}</div>
                            <div className="text-slate-400 text-sm">Issued on {slip.date}</div>
                        </div>
                    </div>
                    <ChevronRight className="text-slate-500" />
                </button>
            ))}

            <Modal
                isOpen={!!selectedPayslip}
                onClose={() => setSelectedPayslip(null)}
                title={`Payslip - ${selectedPayslip}`}
            >
                <div className="bg-slate-900/50 p-8 rounded-2xl border border-white/5 aspect-[1/1.4] flex flex-col items-center justify-center text-slate-500 italic">
                    <FileText size={64} className="mb-4 opacity-20" />
                    PDF Viewer Placeholder
                    <p className="text-sm not-italic mt-2 opacity-50">Secure document preview would render here</p>
                </div>
                <button className="w-full h-16 bg-brand-primary mt-6 rounded-2xl font-bold text-lg">
                    Print Payslip
                </button>
            </Modal>
        </div>
    );
};

export const LeaveBalance: React.FC = () => {
    return (
        <div className="bg-white/5 p-8 rounded-[2rem] border border-white/5">
            <div className="flex items-center gap-4 mb-6">
                <div className="p-3 bg-brand-secondary/20 rounded-xl">
                    <Calendar className="text-brand-secondary" size={24} />
                </div>
                <h3 className="text-xl font-bold">Leave Entitlement</h3>
            </div>

            <div className="grid grid-cols-2 gap-4">
                <div className="p-6 bg-slate-900/50 rounded-2xl border border-white/5 flex flex-col items-center">
                    <span className="text-slate-400 text-sm mb-1">Annual Leave</span>
                    <span className="text-4xl font-black text-brand-secondary">12</span>
                    <span className="text-slate-500 text-xs mt-1">Days remaining</span>
                </div>
                <div className="p-6 bg-slate-900/50 rounded-2xl border border-white/5 flex flex-col items-center">
                    <span className="text-slate-400 text-sm mb-1">Sick Leave</span>
                    <span className="text-4xl font-black text-emerald-400">08</span>
                    <span className="text-slate-500 text-xs mt-1">Days remaining</span>
                </div>
            </div>
        </div>
    );
};
