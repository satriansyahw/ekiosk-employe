---
description: 
---

# 🚀 e-Kiosk Frontend Development Workflow

**Project Context:** React (Vite) + TypeScript + Tailwind CSS.
**Target Device:** Industrial Touch Screen Kiosk.

---

## 🏗️ Phase 1: Foundation & Project Structure
- [ ] Initialize project: `npm create vite@latest . -- --template react-ts`
- [ ] Install Core Dependencies: `axios`, `zustand`, `lucide-react`, `@tanstack/react-query`.
- [ ] Setup Folder Structure (Feature-Based):
    ```text
    src/
    ├── components/shared   # Buttons, Inputs, Modals (Touch-optimized)
    ├── features/           # Auth, Payslip, HSE, Vouchers
    ├── hooks/              # useAuth, useInactivityTimer
    ├── services/           # Axios Interceptors, API endpoints
    └── store/              # Global state (Zustand)
    ```

---

## 🔐 Phase 2: Security & Authentication (NIK + PIN)
- [ ] **Virtual Numeric Keypad**: 
    - Build a touch-friendly 0-9 keypad.
    - Implement `Scrambled Mode` (logic to randomize button positions).
- [ ] **Login Flow Logic**:
    - Step 1: Input NIK -> Check validity via `/v1/auth/check-nik`.
    - Step 2: Input PIN (6-digit masked) -> Call `/v1/auth/login`.
- [ ] **Token Management**: Store JWT in memory/state (avoid localStorage for high security).

---

## 📟 Phase 3: Core Kiosk Components
- [ ] **Global Inactivity Timer**:
    - Implement a 60-second countdown hook.
    - Reset timer on `touchstart` or `click`.
    - Auto-logout and redirect to 'Idle Screen' on timeout.
- [ ] **UI Constraint**:
    - Min touch target size: 44x44px.
    - Disable text selection & right-click (CSS: `user-select: none`).
    - High contrast colors for industrial visibility.

---

## 📊 Phase 4: Feature Modules (Based on SQL Schema)
- [ ] **ESS (Employee Self-Service)**:
    - `PayslipList`: Display monthly records from `payslips` table.
    - `PDFViewer`: Integrated viewer for payslip files.
    - `LeaveRequest`: Form for `leave_requests` table.
- [ ] **HSE (Health & Safety)**:
    - `HazardReport`: Form with image upload capability.
- [ ] **Operations**:
    - `MealVoucher`: One-tap claim for `meal_vouchers`.

---

## 🌐 Phase 5: API Integration & Resilience
- [ ] **Axios Base Service**: 
    - Set `baseURL` from `.env`.
    - Implement response interceptor for 401 Unauthorized (auto-logout).
- [ ] **Query Handling**: Use React Query for caching sensitive data like payslips to reduce server load.

---

## 🧪 Phase 6: Lockdown & Deployment
- [ ] **Production Optimization**:
    - PWA configuration (optional for offline capability).
    - Environment variables check (API URLs).
- [ ] **Kiosk Hardening**:
    - Ensure all navigation is internal (no external links).
    - Full-screen mode implementation.