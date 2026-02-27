---
description: 
---

"Initialize a .NET 10 Web API using a 4-project Clean Architecture structure. Follow these rules:

Modular Infrastructure: Move all wiring to extension methods (e.g., AddPersistence) and keep Program.cs minimal.
Authentication: Wire built-in JWT and API Key middleware only.
API Versioning: Configure URL-segment versioning (e.g., /v1/). Ensure it is integrated with Swagger using ApiExplorer so that Swagger UI correctly displays the versioned endpoints.
Fix .NET 10 OpenAPI Conflict: Remove the default Microsoft.AspNetCore.OpenApi package and use Swashbuckle.AspNetCore with fully qualified names to avoid namespace errors.
Reliability & Middlewares: Include Sliding Window Rate Limiting, CORS, Health Checks (with EF Core context check), Serilog, and Polly retry policies for the DB context."