# Architecture Overview

The EKiosk system follows **Clean Architecture** principles to ensure separation of concerns, testability, and long-term maintainability.

## Layers

### 1. Domain Layer (`EKiosk.Domain`)
Contains core entities, value objects, and domain exceptions. It has no dependencies on other layers.

### 2. Application Layer (`EKiosk.Application`)
Contains business logic through **Use Cases**, Interfaces for infrastructure services, and DTOs. It depends only on the Domain layer.

### 3. Infrastructure Layer (`EKiosk.Infrastructure`)
Implements interfaces defined in the Application layer. It handles:
- **Persistence**: Entity Framework Core with PostgreSQL.
- **Security**: Identity services using Bcrypt.
- **External Services**: Email, SMS, or other third-party integrations.

### 4. API Layer (`EKiosk.API`)
The entry point of the application. It handles:
- HTTP Requests & Routing.
- Middleware (Logging, Correction ID, Exception Handling).
- API Versioning & Swagger Documentation.
- Health Checks & Metrics Exposure.

## Data Flow
1. Request enters `EKiosk.API`.
2. Controller calls a Use Case in `EKiosk.Application`.
3. Use Case performs logic, using interfaces implemented in `EKiosk.Infrastructure`.
4. Response is returned back to the UI.

## Security Controls
- **PIN Hashing**: Uses `BCrypt.Net-Next` with per-user salts.
- **Session Timeout**: Enforced at the UI and monitored via API activity.
- **Audit Logging**: Every sensitive action is logged with User ID and Timestamp.
