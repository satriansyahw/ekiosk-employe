---
description: 
---

Generate versioned API controllers based on the Secure Employee e-Kiosk context and defined application use cases.

Rules:
- Use BaseController as the common parent
- Controllers must be thin; delegate all logic to application use cases/services
- Use TResult / Result<T> as the unified response type
- Input validation is fully handled by FluentValidation pipeline
- Controllers must not perform validation logic or use ModelState
- Apply API versioning via attributes (e.g. v1)
- Map application results to proper HTTP responses
- No business logic, persistence, or infrastructure code in controllers
- No direct DbContext or framework-specific access

Scope:
- AuthController (login, refresh, force logout)
- SessionController (verify intent, heartbeat)
- ESSController (payslip, leave balance, profile update)
- HSEController (hazard report submission, safety briefing)
- OperationsController (meal voucher, suggestions)

Output:
- API controllers only
- Attribute-based routing
- Consistent TResult-based responses
