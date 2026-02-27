# Observability

EKiosk is designed to be highly observable to ensure rapid troubleshooting in production kiosk environments.

## 1. Structured Logging
We use **Serilog** for structured logging. Logs are enriched with:
- **CorrelationId**: To trace a single request across the stack.
- **ProcessId** & **ThreadId**: To identify concurrent execution issues.
- **Environment** & **MachineName**: To identify the source kiosk/server.

### Log Sinks
- **Console**: Formatted for readability during development.
- **File**: Stored in `logs/ekiosk-yyyyMMdd.log` for persistent storage.

## 2. Request Correlation
Every request is assigned a `X-Correlation-ID`. If a header is not provided by the client, the backend generates one. This ID is included in every log entry and returned in the HTTP response headers.

## 3. Metrics
Metrics are exposed via **Prometheus** at the `/metrics` endpoint.

### Key Metrics
- `http_requests_received_total`: Track overall API traffic.
- `ekiosk_auth_attempts_total`: Success/Fail authentication counts.
- `ekiosk_auth_failures_total`: Specifically track failed PIN entries for security monitoring.

## 4. Health Checks
The API exposes multiple health check endpoints:
- `/health`: Simple liveness check.
- `/health/ready`: Readiness check (verifies DB connectivity).
- `/health/details`: Detailed JSON report of all components.

### Usage
Prometheus or other monitoring tools should scrape `/metrics` and `/health` regularly.
