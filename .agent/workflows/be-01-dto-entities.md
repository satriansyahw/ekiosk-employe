---
description: 
---

Based on the Secure Employee e-Kiosk context and the provided SQL schema:
- Derive domain entities and relationships strictly from the schema (auth, session, audit, business data only)
- Do NOT introduce security abstractions, token models, or helper entities not present in the schema
- Generate request/response DTOs aligned exactly to defined use cases
- Generate FluentValidation validators enforcing security, integrity, and domain rules defined in the context
- Do NOT add fields, rules, workflows, or domain concepts beyond the schema and explicitly stated security behaviors
