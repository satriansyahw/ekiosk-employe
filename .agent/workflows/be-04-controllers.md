---
description: 
---

Generate versioned API controllers strictly from the previously defined Secure Employee e-Kiosk use cases.

Rules:
- Create endpoints only for existing use cases; do not invent endpoints, fields, or flows
- Use BaseController and TResult for all responses
- Controllers are thin and delegate all logic to application services
- Input validation is handled exclusively by the FluentValidation pipeline
- Apply API versioning via attributes (e.g. v1)
- No business logic, persistence, or DbContext access in controllers
