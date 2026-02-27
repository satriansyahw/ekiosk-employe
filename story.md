## Detailed Project Context: Secure Employee e-Kiosk
1. System Identity & Purpose
A secure, industrial-grade Self-Service Kiosk for employees who don't have regular PC access. It bridges the gap between frontline workers and HR/Safety departments.

2. Authentication & Security Architecture (High Priority)

Identity: Uses Employee ID (NIK) as the primary identifier.

Validation: Authenticates via a 6-digit PIN.

Data Integrity: Implements Per-User Salting and Bcrypt/Argon2 Hashing. The system must handle high-entropy salt generation during PIN creation/resets.

Session Management: Short-lived sessions with a 60-second inactivity auto-timeout and a "Force Logout" button on every screen.

Physical Security: UI features a Scrambled Numeric Keypad to prevent shoulder surfing and pattern recognition.

3. Database & Backend Specs

Stack: Relational DB (PostgreSQL/MySQL).

Audit Trail: Every login attempt (success/fail) and sensitive data access (e.g., viewing a payslip) must be logged in an audit_logs table with timestamps and Kiosk IDs.

State Management: The backend must handle "Account Lockout" logic (e.g., 3 failed attempts = 15-minute lock).

4. Key Functional Modules

ESS (Employee Self-Service): Encrypted PDF payslip rendering, real-time leave balance checks, and basic profile edits.

HSE (Health & Safety): Digital "Hazard Report" forms with image upload capability and mandatory daily safety briefings/quizzes.

Operations: Cafeteria meal voucher claims and an anonymous digital suggestion box.

5. UX/UI Requirements

Environment: High-traffic, often used with gloves or dusty hands. Requires large touch targets, high contrast, and no keyboard/mouse dependency.

Flow: Minimal clicks to reach the "End Goal" (e.g., Print Payslip should take < 4 taps after login).
=============================
## BE:
Production SaaS backend API; API-first, secure, Clean Architecture, service-based.
Resilient, observable, public-Git safe.
## FE:
Frontend consuming backend API; user-centric, state-driven.
Clean UI, secure API interaction via contracts.

## General:
We are building a production-grade SaaS system.
The platform is API-first, security-focused, and safe for public Git usage.
Architecture emphasizes clear separation of concerns and long-term maintainability.