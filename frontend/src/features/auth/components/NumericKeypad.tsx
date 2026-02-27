import React, { useState, useEffect } from 'react';
import { Delete, X } from 'lucide-react';

interface NumericKeypadProps {
    onInput: (value: string) => void;
    onDelete: () => void;
    onClear: () => void;
    scrambled?: boolean;
}

const NumericKeypad: React.FC<NumericKeypadProps> = ({
    onInput,
    onDelete,
    onClear,
    scrambled = true
}) => {
    const [keys, setKeys] = useState<number[]>([1, 2, 3, 4, 5, 6, 7, 8, 9, 0]);

    useEffect(() => {
        if (scrambled) {
            setKeys(prev => [...prev].sort(() => Math.random() - 0.5));
        }
    }, [scrambled]);

    const handleKeyPress = (key: number) => {
        onInput(key.toString());
    };

    return (
        <div className="grid grid-cols-3 gap-4 p-6 bg-slate-800/50 backdrop-blur-md rounded-3xl border border-white/10 shadow-2xl max-w-sm mx-auto">
            {keys.slice(0, 9).map((key) => (
                <button
                    key={key}
                    onClick={() => handleKeyPress(key)}
                    className="h-20 w-20 flex items-center justify-center text-3xl font-bold bg-white/5 hover:bg-brand-primary active:scale-95 transition-all rounded-2xl border border-white/5 shadow-lg touch-manipulation"
                >
                    {key}
                </button>
            ))}

            {/* Bottom Row */}
            <button
                onClick={onClear}
                className="h-20 w-20 flex items-center justify-center text-xl font-medium bg-red-500/10 hover:bg-red-500/20 text-red-400 rounded-2xl border border-red-500/20 active:scale-95 transition-all"
            >
                <X size={28} />
            </button>

            <button
                onClick={() => handleKeyPress(keys[9])}
                className="h-20 w-20 flex items-center justify-center text-3xl font-bold bg-white/5 hover:bg-brand-primary active:scale-95 transition-all rounded-2xl border border-white/5 shadow-lg touch-manipulation"
            >
                {keys[9]}
            </button>

            <button
                onClick={onDelete}
                className="h-20 w-20 flex items-center justify-center text-xl font-medium bg-amber-500/10 hover:bg-amber-500/20 text-amber-400 rounded-2xl border border-amber-500/20 active:scale-95 transition-all"
            >
                <Delete size={28} />
            </button>
        </div>
    );
};

export default NumericKeypad;
