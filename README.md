# 🚀 Production-Ready User Management API

A **modern, secure, and scalable** User Management API built with **ASP.NET Core 9.0**, featuring JWT authentication, Entity Framework Core, comprehensive audit logging, and production-ready best practices.

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

## ✨ Features

### 🔐 Security & Authentication
- **JWT Authentication** with refresh tokens
- **BCrypt password hashing** for secure credential storage
- **Role-based authorization** (Admin, Manager, User)
- **Rate limiting** to prevent abuse (5 login attempts/min, 60 requests/min)
- **Security headers** (X-Frame-Options, X-Content-Type-Options, etc.)
- **CORS configuration** with origin restrictions

### 💾 Data & Persistence
- **Entity Framework Core** with SQLite database
- **Repository pattern** for data access
- **Soft deletes** for data retention
- **Audit logging** for all CRUD operations
- **Database migrations** with automatic initialization

### 📊 API Features
- **API versioning** (v1.0) with URL segment routing
- **Pagination, filtering, and sorting** for user lists
- **DTOs** for clean data transfer
- **Comprehensive validation** with FluentValidation
- **Response compression** (Gzip/Brotli)
- **Response caching** for improved performance

### 📝 Monitoring & Logging
- **Health checks** with database status
- **Structured logging** with Serilog
- **Request/response logging** with timing
- **Audit trail** with IP address and user agent tracking
- **Rolling file logs** with 30-day retention

### 🐳 DevOps & Deployment
- **Docker support** with multi-stage builds
- **Docker Compose** for easy deployment
- **GitHub Actions** CI/CD pipeline
- **Security scanning** with Trivy
- **Non-root container** user for security

## 🚀 Quick Start

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker](https://www.docker.com/get-started) (optional)

### Run Locally

```bash
# Clone the repository
git clone <repository-url>
cd UserManagementApi

# Restore dependencies
dotnet restore

# Run database migrations
cd UserManagementAPI
dotnet ef database update

# Run the application
dotnet run

# API will be available at http://localhost:5062
# Swagger UI at http://localhost:5062
```

### Run with Docker

```bash
# Build and run with Docker Compose
docker-compose up -d

# API will be available at http://localhost:8080
# Swagger UI at http://localhost:8080
```

### Run with Docker (manual)

```bash
# Build the image
docker build -t usermanagement-api .

# Run the container
docker run -d -p 8080:8080 --name usermanagement usermanagement-api
```

## 🔑 Authentication Flow

### 1. Login (Get JWT Token)
```bash
curl -X POST http://localhost:8080/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@system.com",
    "password": "Admin123!"
  }'
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "CfDJ8...",
  "expiresAt": "2024-11-09T13:00:00Z",
  "username": "System Administrator",
  "email": "admin@system.com",
  "role": "Admin"
}
```

### 2. Use Token in Requests
```bash
curl -X GET http://localhost:8080/api/v1/users \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### 3. Refresh Token
```bash
curl -X POST http://localhost:8080/api/v1/auth/refresh \
  -H "Content-Type: application/json" \
  -d '{
    "refreshToken": "YOUR_REFRESH_TOKEN_HERE"
  }'
```

## 📚 API Endpoints

### Authentication Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/v1/auth/login` | Authenticate and get JWT token | No |
| POST | `/api/v1/auth/refresh` | Refresh expired JWT token | No |
| POST | `/api/v1/auth/revoke` | Revoke refresh token (logout) | Yes |
| GET | `/api/v1/auth/validate` | Validate current JWT token | Yes |

### User Management Endpoints

| Method | Endpoint | Description | Auth Required | Roles |
|--------|----------|-------------|---------------|-------|
| GET | `/api/v1/users` | Get paginated users list | Yes | All |
| GET | `/api/v1/users/{id}` | Get user by ID | Yes | All |
| POST | `/api/v1/users` | Create new user | Yes | Admin, Manager |
| PUT | `/api/v1/users/{id}` | Update user | Yes | Admin, Manager |
| PATCH | `/api/v1/users/{id}/change-password` | Change password | Yes | All |
| DELETE | `/api/v1/users/{id}` | Delete user (soft delete) | Yes | Admin |

### Health Check Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/health` | Basic health check |
| GET | `/api/v1/health` | Simple status |
| GET | `/api/v1/health/detailed` | Detailed health with dependencies |
| GET | `/api/v1/health/live` | Liveness probe (K8s) |
| GET | `/api/v1/health/ready` | Readiness probe (K8s) |

## 🔍 Query Parameters

### GET /api/v1/users
- `pageNumber` (default: 1) - Page number
- `pageSize` (default: 10, max: 100) - Items per page
- `searchTerm` - Search in name, email, department, job title
- `sortBy` - Sort field (firstName, lastName, email, department, createdDate)
- `sortDescending` (default: false) - Sort direction

**Example:**
```bash
GET /api/v1/users?pageNumber=1&pageSize=20&searchTerm=john&sortBy=lastName&sortDescending=false
```

## 🏗️ Project Structure

```
UserManagementApi/
├── .github/
│   └── workflows/
│       └── ci-cd.yml              # GitHub Actions CI/CD
├── UserManagementAPI/
│   ├── Controllers/               # API Controllers
│   │   ├── AuthController.cs     # Authentication endpoints
│   │   ├── UsersController.cs    # User CRUD endpoints
│   │   └── HealthController.cs   # Health check endpoints
│   ├── Models/                    # Domain models
│   │   ├── User.cs               # User entity
│   │   ├── AuditLog.cs           # Audit log entity
│   │   ├── AuthToken.cs          # JWT token models
│   │   └── DTOs/                 # Data Transfer Objects
│   ├── Services/                  # Business logic
│   │   ├── UserService.cs        # User business logic
│   │   └── AuthService.cs        # JWT auth logic
│   ├── Data/                      # Data access
│   │   ├── ApplicationDbContext.cs  # EF Core context
│   │   └── Repositories/         # Repository pattern
│   ├── Middleware/                # Custom middleware
│   │   ├── ErrorHandlingMiddleware.cs
│   │   └── LoggingMiddleware.cs
│   ├── Program.cs                 # Application entry point
│   └── appsettings.json          # Configuration
├── Dockerfile                     # Docker image definition
├── docker-compose.yml            # Docker Compose config
└── README.md                     # This file
```

## ⚙️ Configuration

### Environment Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment (Development/Production) | Production |
| `ConnectionStrings__DefaultConnection` | Database connection string | Data Source=usermanagement.db |
| `JwtSettings__Secret` | JWT signing secret (32+ chars) | *(must be set)* |
| `JwtSettings__Issuer` | JWT issuer | UserManagementAPI |
| `JwtSettings__Audience` | JWT audience | UserManagementAPIClients |
| `JwtSettings__ExpirationMinutes` | Token expiration time | 60 |

### appsettings.json

```json
{
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyHere",
    "ExpirationMinutes": 60,
    "RefreshTokenExpirationDays": 7
  },
  "IpRateLimiting": {
    "GeneralRules": [
      {
        "Endpoint": "*",
        "Period": "1m",
        "Limit": 60
      }
    ]
  }
}
```

## 🔒 Default Credentials

**Admin User:**
- Email: `admin@system.com`
- Password: `Admin123!`
- Role: Admin

**Password Requirements:**
- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one number
- At least one special character (@$!%*?&)

## 🧪 Testing

```bash
# Run tests (when test project exists)
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 📊 Monitoring

### Health Checks
- `GET /health` - Overall application health
- `GET /api/v1/health/detailed` - Detailed health with database status

### Logs
- Console output with structured logging
- File logs in `./logs/` directory (30-day retention)
- Request/response logging with timing

## 🐳 Docker Deployment

### Production Deployment

```bash
# Set JWT secret
export JWT_SECRET="YourProductionSecretKey"

# Run with Docker Compose
docker-compose up -d

# Check logs
docker-compose logs -f api

# Stop
docker-compose down
```

### Kubernetes Deployment

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: usermanagement-api
spec:
  replicas: 3
  selector:
    matchLabels:
      app: usermanagement-api
  template:
    metadata:
      labels:
        app: usermanagement-api
    spec:
      containers:
      - name: api
        image: usermanagement-api:latest
        ports:
        - containerPort: 8080
        env:
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        livenessProbe:
          httpGet:
            path: /api/v1/health/live
            port: 8080
          initialDelaySeconds: 10
          periodSeconds: 30
        readinessProbe:
          httpGet:
            path: /api/v1/health/ready
            port: 8080
          initialDelaySeconds: 5
          periodSeconds: 10
```

## 🛡️ Security Best Practices

✅ **Implemented:**
- JWT with refresh tokens
- Password hashing with BCrypt (work factor: 12)
- Rate limiting (5 login attempts/min)
- HTTPS enforcement (production)
- Security headers (X-Frame-Options, CSP, etc.)
- Input validation and sanitization
- SQL injection prevention (EF Core parameterization)
- CORS with origin restrictions
- Non-root Docker user
- Secrets via environment variables

## 📈 Performance Optimizations

- Response compression (Gzip/Brotli)
- Response caching
- Database query optimization with indexes
- Connection pooling
- Async/await throughout
- Pagination for large datasets

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

Built with modern .NET best practices and production-ready patterns.

---

**Made with ❤️ using ASP.NET Core 9.0**
