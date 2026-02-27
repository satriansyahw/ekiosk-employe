# API Documentation

The EKiosk backend provides a RESTful API for the kiosk frontend. All endpoints (except health and metrics) are versioned under `/api/v1`.

## Base URL
`http://<kiosk-server>:5001/api/v1`

## Required Headers
- `X-Kiosk-Id`: Unique identifier for the kiosk machine.
- `Authorization`: `Bearer <JWT_TOKEN>` (for protected endpoints).

---

## 🔐 Authentication (`/auth`)

### Login
`POST /login`
- **Body**: `{ "nik": "string", "pin": "string" }`
- **Description**: Authenticates user and returns JWT token.

### Logout
`POST /logout` (Protected)
- **Description**: Invalidates the current session.

### Refresh Token
`POST /refresh`
- **Body**: `{ "refreshToken": "string" }`
- **Description**: Obtains a new JWT token using a refresh token.

---

## 👤 Employee Self-Service (`/ess`) - Protected

### Get Profile
`GET /profile`
- **Description**: Returns basic profile information of the logged-in employee.

### Update Profile
`PUT /profile`
- **Body**: `{ "phoneNumber": "string", "email": "string" }`
- **Description**: Updates contact details.

### Get Payslips
`GET /payslips`
- **Description**: Returns a list of digital payslips.

### Get Leave Balance
`GET /leave-balance`
- **Description**: Returns remaining leave days.

---

## ⚠️ Health & Safety (`/hse`) - Protected

### Submit Hazard Report
`POST /hazard-report`
- **Body**: `{ "location": "string", "description": "string", "imagePath": "string?" }`
- **Description**: Reports a safety hazard in the workplace.

### Submit Safety Briefing
`POST /safety-briefing`
- **Body**: `{ "briefingId": "int", "acknowledged": "bool" }`
- **Description**: Logs acknowledgment of a mandatory safety briefing.

---

## 🍴 Operations (`/operations`) - Protected

### Claim Meal Voucher
`POST /meal-voucher/claim`
- **Description**: Claims the daily cafeteria meal voucher. Limited to once per day.

### Submit Suggestion
`POST /suggestions`
- **Body**: `{ "title": "string", "content": "string", "isAnonymous": "bool" }`
- **Description**: Submits feedback or suggestions to management.

---

## 💓 Session & Health

### Verify Session
`GET /session/verify` (Protected)
- **Description**: Checks if the JWT token is still valid.

### Heartbeat
`GET /session/heartbeat`
- **Description**: Public endpoint for the kiosk to check if the API is reachable.

---

## 🛡 Observability (System)

### Health Checks
- `GET /health`: Liveness.
- `GET /health/ready`: Readiness (DB Check).
- `GET /health/details`: Detailed JSON Status.

### Metrics
- `GET /metrics`: Prometheus-formatted performance metrics.
