---
description: 
---

## Purpose
Define application-level use cases that encapsulate business and security behavior for the Secure Employee e-Kiosk, independent of transport and infrastructure.

## Scope
Generate application use cases based on the provided schema and e-Kiosk context, covering authentication, session control, auditing, and core business actions.

## Auth & Session Use Cases
- Authenticate employee using NIK + 6-digit PIN
- Verify login intent and kiosk context
- Issue and refresh short-lived JWT sessions
- Enforce inactivity timeout and force logout
- Apply account lockout policy (e.g. 3 failed attempts → 15-minute lock)

### Security Rules
- Secure PIN handling with per-user salt
- Hash PINs using bcrypt or Argon2
- Never expose raw PINs or hashes outside use cases

## Audit Use Cases
- Log all authentication attempts (success/fail)
- Log sensitive actions (e.g. payslip access)
- Persist audit logs with timestamp and kioskId

## Business Use Cases
### ESS (Employee Self-Service)
- View encrypted payslip
- Check leave balance
- Update basic profile data

### HSE (Health & Safety)
- Submit hazard reports (with image reference)
- Complete mandatory safety briefings/quizzes

### Operations
- Claim cafeteria meal vouchers
- Submit anonymous suggestions

## Architecture Rules
- Repository pattern is forbidden
- Use cases orchestrate application services and domain logic only
- Persistence access via DI-scoped services wrapping DbContext
- No direct DbContext, ORM, HTTP, or framework-specific code
