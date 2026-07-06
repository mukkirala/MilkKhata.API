# 🥛 MilkKhata API

> **ASP.NET Core 8 Web API** — Backend for the MilkKhata dairy management mobile app

---

## 🏗 Architecture

```
MilkKhata.API/
├── Controllers/          # HTTP endpoints (Auth, Customers, Transactions,
│                         #   Collections, Deliveries, Staff, Attendance,
│                         #   Salaries, Reports)
├── Services/
│   ├── Interfaces/       # IAuthService, ICustomerService, ...
│   └── Implementations/  # AuthService, CustomerService, ...
├── Data/
│   ├── AppDbContext.cs   # EF Core DbContext
│   ├── Interfaces/       # IRepository<T>, IUnitOfWork, ...
│   └── Repositories/     # Concrete repositories + UnitOfWork
├── Models/
│   └── Entities/         # User, Customer, Transaction, MilkCollection, ...
├── DTOs/                 # Request/Response DTOs (record types)
├── Middleware/           # ExceptionHandling, RequestLogging
├── Extensions/           # ServiceExtensions (DI registration)
├── Configuration/        # JwtSettings, AppSettings
└── Migrations/           # EF Core migrations
```

---

## 🚀 Quick Start

### Prerequisites
- .NET 8 SDK
- PostgreSQL 14+
- Docker (optional)

### 1. Clone and configure

```bash
cd MilkKhata.API

# Edit connection string and JWT key
nano appsettings.Development.json
```

### 2. Run migrations and start

```bash
# Restore packages
dotnet restore

# Apply migrations
dotnet ef database update

# Run the API
dotnet run
```

API starts at: `http://localhost:5000`
Swagger UI at: `http://localhost:5000` (root)

### 3. Docker (recommended)

```bash
# Start everything (API + PostgreSQL)
docker-compose up -d

# With pgAdmin
docker-compose --profile dev up -d

# View logs
docker-compose logs -f api
```

---

## 🔐 Authentication

All endpoints except `/api/auth/*` require a **Bearer JWT token**.

```
Authorization: Bearer eyJhbGci...
```

### Flow:
1. `POST /api/auth/register` → sends OTP
2. `POST /api/auth/verify-otp` → returns JWT token
3. Use token in `Authorization` header for all requests

---

## 📡 API Reference

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new account |
| POST | `/api/auth/verify-otp` | Verify OTP, get token |
| POST | `/api/auth/login` | Login, get token |
| POST | `/api/auth/forgot-password` | Send password reset OTP |
| POST | `/api/auth/reset-password` | Reset password |
| GET | `/api/auth/profile` | Get current user |
| PUT | `/api/auth/profile` | Update profile |

### Customers
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/customers` | List all (paginated, search) |
| GET | `/api/customers/{id}` | Get single customer |
| POST | `/api/customers` | Create customer |
| PUT | `/api/customers/{id}` | Update customer |
| DELETE | `/api/customers/{id}` | Delete customer |
| GET | `/api/customers/{id}/transactions` | Get customer ledger |

### Transactions
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/transactions` | Add transaction (milk/payment) |
| PUT | `/api/transactions/{id}` | Update transaction |
| DELETE | `/api/transactions/{id}` | Delete (reverses balance) |

### Collections
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/collections/daily/{date}` | Daily collection summary |
| GET | `/api/collections` | History (paginated) |
| POST | `/api/collections` | Add single entry |
| POST | `/api/collections/bulk` | Add multiple entries |
| PUT | `/api/collections/{id}` | Update entry |
| DELETE | `/api/collections/{id}` | Delete entry |
| GET | `/api/collections/monthly-summary` | Monthly breakdown |

### Deliveries
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/deliveries/daily/{date}` | Daily delivery summary |
| GET | `/api/deliveries` | History (paginated) |
| POST | `/api/deliveries` | Add delivery |
| PUT | `/api/deliveries/{id}` | Update delivery |
| DELETE | `/api/deliveries/{id}` | Delete delivery |

### Staff
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/staff` | List all staff |
| GET | `/api/staff/{id}` | Get staff member |
| POST | `/api/staff` | Add staff member |
| PUT | `/api/staff/{id}` | Update staff |
| DELETE | `/api/staff/{id}` | Remove staff (soft) |

### Attendance
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/attendance/staff/{staffId}?month=&year=` | Monthly attendance |
| GET | `/api/attendance/date/{date}` | All staff for a date |
| POST | `/api/attendance` | Mark attendance |
| POST | `/api/attendance/bulk` | Bulk mark attendance |
| GET | `/api/attendance/staff/{staffId}/monthly-report` | Monthly summary |

### Salaries
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/salaries?month=&year=` | Monthly salary records |
| GET | `/api/salaries/staff/{staffId}` | Staff salary history |
| POST | `/api/salaries/generate` | Auto-generate salaries |
| PATCH | `/api/salaries/{id}/pay` | Mark salary paid |
| POST | `/api/salaries/advance` | Give advance payment |
| GET | `/api/salaries/advance/staff/{staffId}` | Advance history |

### Reports
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/reports/dashboard` | Dashboard KPIs + trends |
| GET | `/api/reports/daily/{date}` | Single day report |
| GET | `/api/reports/weekly?from=&to=` | Weekly breakdown |
| GET | `/api/reports/monthly?month=&year=` | Full monthly report |
| GET | `/api/reports/customer/{id}?from=&to=` | Customer report |

---

## 📋 Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string | - |
| `Jwt__Key` | JWT signing secret (min 32 chars) | - |
| `Jwt__Issuer` | JWT issuer | `MilkKhataAPI` |
| `Jwt__Audience` | JWT audience | `MilkKhataApp` |
| `Jwt__ExpiresInMinutes` | Token expiry | `1440` (24h) |
| `App__EnableSwagger` | Show Swagger UI | `true` |
| `App__AllowedOrigins` | CORS origins (comma-separated) | `*` |

---

## 🛠 Development Commands

```bash
# Add new migration
dotnet ef migrations add <MigrationName>

# Apply migrations
dotnet ef database update

# Rollback migration
dotnet ef database update <PreviousMigration>

# Remove last migration (if not applied)
dotnet ef migrations remove

# Generate SQL script
dotnet ef script
```

---

## 🔒 Security Notes

1. **Change the JWT key** before deploying — use a 64+ character random string
2. **Change database password** in production
3. **Disable Swagger** in production or protect it behind auth
4. **Set CORS origins** to your specific domain, not `*`
5. **Use HTTPS** always in production (Kestrel or reverse proxy)
6. **Implement SMS OTP** — replace mock OTP with Twilio/MSG91 in `AuthService`

---

## 📦 NuGet Packages

| Package | Purpose |
|---------|---------|
| `Npgsql.EntityFrameworkCore.PostgreSQL` | PostgreSQL driver |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | JWT auth |
| `BCrypt.Net-Next` | Password hashing |
| `Swashbuckle.AspNetCore` | Swagger/OpenAPI |
| `Serilog.AspNetCore` | Structured logging |
| `FluentValidation.AspNetCore` | Request validation |

---

*Built with ❤️ for Indian dairy businesses — MilkKhata v1.0*
