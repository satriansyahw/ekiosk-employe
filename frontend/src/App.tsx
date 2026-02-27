import { useState } from 'react'
import LoginScreen from './features/auth/LoginScreen'
import { useAuthStore } from './store/authStore'
import { useInactivityTimer } from './hooks/useInactivityTimer'
import { PayslipList, LeaveBalance } from './features/ess/ESSFeatures'
import { HazardReport } from './features/hse/HSEFeatures'
import { MealVoucher, SuggestionsForm } from './features/operations/OperationsFeatures'
import { LogOut, Maximize, ShieldAlert, Cpu, UtensilsCrossed } from 'lucide-react'

function App() {
  const { isAuthenticated, user, logout } = useAuthStore()
  const [activeTab, setActiveTab] = useState<'ESS' | 'HSE' | 'OPS'>('ESS')

  // Phase 3: Global Inactivity Timer (60s)
  useInactivityTimer(60000)

  // Phase 6: Fullscreen Hardening
  const toggleFullscreen = () => {
    if (!document.fullscreenElement) {
      document.documentElement.requestFullscreen().catch(e => {
        console.error(`Error attempting to enable full-screen mode: ${e.message}`);
      });
    } else if (document.exitFullscreen) {
      document.exitFullscreen();
    }
  }

  if (!isAuthenticated) {
    return <LoginScreen />
  }

  return (
    <div className="min-h-screen bg-kiosk-bg text-white flex flex-col overflow-hidden">
      {/* Header */}
      <header className="h-24 bg-slate-900/50 backdrop-blur-md border-b border-white/5 flex items-center justify-between px-10 shrink-0">
        <div className="flex items-center gap-4">
          <div className="bg-brand-primary p-2 rounded-xl">
            <Cpu className="text-white" size={24} />
          </div>
          <div>
            <h1 className="text-xl font-black tracking-tight">EKiosk <span className="text-brand-primary">Terminal</span></h1>
            <p className="text-xs text-slate-500 font-mono uppercase tracking-widest">{import.meta.env.VITE_KIOSK_ID || 'KIOSK-DEV-01'}</p>
          </div>
        </div>

        <div className="flex items-center gap-6">
          <div className="text-right">
            <div className="font-bold">{user?.fullName}</div>
            <div className="text-xs text-slate-400">{user?.dept}</div>
          </div>
          <div className="h-10 w-px bg-white/10" />
          <button
            onClick={toggleFullscreen}
            className="p-3 hover:bg-white/5 rounded-xl transition-all text-slate-400"
            title="Toggle Fullscreen"
          >
            <Maximize size={24} />
          </button>
          <button
            onClick={logout}
            className="flex items-center gap-2 bg-red-500/10 text-red-400 px-6 h-14 rounded-2xl border border-red-500/20 hover:bg-red-500/20 transition-all font-bold"
          >
            <LogOut size={20} />
            LOGOUT
          </button>
        </div>
      </header>

      <div className="flex flex-1 overflow-hidden">
        {/* Sidebar Navigation */}
        <nav className="w-80 bg-slate-900/30 border-r border-white/5 p-8 space-y-4 shrink-0">
          <button
            onClick={() => setActiveTab('ESS')}
            className={`w-full h-20 px-6 rounded-2xl flex items-center gap-4 transition-all ${activeTab === 'ESS' ? 'bg-brand-primary text-white shadow-lg' : 'hover:bg-white/5 text-slate-400'
              }`}
          >
            <Cpu size={24} />
            <span className="font-bold text-lg">Self-Service</span>
          </button>
          <button
            onClick={() => setActiveTab('HSE')}
            className={`w-full h-20 px-6 rounded-2xl flex items-center gap-4 transition-all ${activeTab === 'HSE' ? 'bg-brand-accent text-white shadow-lg' : 'hover:bg-white/5 text-slate-400'
              }`}
          >
            <ShieldAlert size={24} />
            <span className="font-bold text-lg">Safety Portal</span>
          </button>
          <button
            onClick={() => setActiveTab('OPS')}
            className={`w-full h-20 px-6 rounded-2xl flex items-center gap-4 transition-all ${activeTab === 'OPS' ? 'bg-brand-secondary text-white shadow-lg' : 'hover:bg-white/5 text-slate-400'
              }`}
          >
            <UtensilsCrossed size={24} />
            <span className="font-bold text-lg">Operations</span>
          </button>
        </nav>

        {/* Main Content Area */}
        <main className="flex-1 p-10 overflow-y-auto bg-slate-900/10">
          {activeTab === 'ESS' && (
            <div className="max-w-4xl space-y-8 animate-in slide-in-from-bottom-4 duration-300">
              <h2 className="text-3xl font-black">Employee Self-Service</h2>
              <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
                <div className="space-y-6">
                  <h3 className="text-slate-500 font-bold uppercase tracking-wider text-sm">Recent Payslips</h3>
                  <PayslipList />
                </div>
                <div className="space-y-6">
                  <h3 className="text-slate-500 font-bold uppercase tracking-wider text-sm">Attendance & Leave</h3>
                  <LeaveBalance />
                </div>
              </div>
            </div>
          )}

          {activeTab === 'HSE' && (
            <div className="max-w-2xl space-y-8 animate-in slide-in-from-bottom-4 duration-300">
              <h2 className="text-3xl font-black">Safety Reporting</h2>
              <HazardReport />
            </div>
          )}

          {activeTab === 'OPS' && (
            <div className="max-w-4xl space-y-8 animate-in slide-in-from-bottom-4 duration-300">
              <h2 className="text-3xl font-black">Facility & Feedback</h2>
              <div className="grid grid-cols-1 lg:grid-cols-2 gap-8 items-start">
                <MealVoucher />
                <SuggestionsForm />
              </div>
            </div>
          )}
        </main>
      </div>

      {/* Footer Info */}
      <footer className="h-10 px-10 bg-slate-950/50 flex items-center justify-between text-[10px] text-slate-600 font-mono tracking-widest uppercase border-t border-white/5">
        <span>&copy; 2026 EKiosk Industrial Systems</span>
        <div className="flex gap-6">
          <span>System Status: <span className="text-emerald-500">Online</span></span>
          <span>Security: <span className="text-emerald-500">Encrypted</span></span>
        </div>
      </footer>
    </div>
  )
}

export default App
