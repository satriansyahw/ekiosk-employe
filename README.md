# EKiosk - Secure Employee e-Kiosk System

EKiosk is a secure, industrial-grade Self-Service Kiosk system designed for employees who do not have regular PC access. It provides a bridge between frontline workers and HR/Safety departments through a secure and easy-to-use interface.

## 🚀 System Overview

- **Secure Authentication**: NIK-based login with 6-digit PIN and scrambled keypad.
- **Data Integrity**: Per-user salting and Bcrypt hashing.
- **Session Management**: 60-second inactivity timeout and force logout.
- **Kiosk Optimized**: Large touch targets and high-contrast UI (Ready for gloves/dusty hands).

## 🛠 Tech Stack

### Backend
- **Framework**: .NET 10.0
- **Architecture**: Clean Architecture (Domain, Application, Infrastructure, API)
- **Database**: PostgreSQL 16
- **Observability**: Serilog (Structured Logging), Prometheus Metrics, Health Checks.

### Infrastructure
- **Containerization**: Docker & Docker Compose
- **Database**: PostgreSQL 16 (Alpine)

## 📁 Project Structure

```bash
├── backend
│   ├── EKiosk.API            # Web API Entry Point & Middlewares
│   ├── EKiosk.Application    # Use Cases, Interfaces & DTOs
│   ├── EKiosk.Domain         # Entities & Domain Logic
│   └── EKiosk.Infrastructure # Data Persistence & External Services
├── db                        # Database Schemas & Seeds
└── frontend                  # (In Progress/Coming Soon)
```

## ⚙️ Setup & Installation

### Prerequisites
- .NET 10.0 SDK
- Docker & Docker Compose

### Quick Start
1. Clone the repository.
2. Copy `.env.example` to `.env` and configure your database credentials.
3. Start the infrastructure:
   ```bash
   docker compose up -d
   ```
4. Run the backend:
   ```bash
   cd backend/EKiosk.API
   dotnet run
   ```

## 📊 Documentation
Detailed documentation can be found in the `docs/` directory:
- [Architecture Overview](docs/ARCHITECTURE.md)
- [Observability (Logging & Metrics)](docs/OBSERVABILITY.md)
- [API Documentation](docs/API.md)

## 📜 License
Public repository; no secrets. For internal use only.
