# User Management API

A comprehensive User Management API built with ASP.NET Core Web API for TechHive Solutions. This project demonstrates professional back-end development skills with proper middleware implementation, error handling, authentication, and logging.

## 🚀 Quick Start

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd UserManagementApi
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build
   ```

4. **Run the application:**
   ```bash
   dotnet run --project UserManagementAPI
   ```

5. **Open Swagger UI:**
   - Check console output for the actual URL (e.g., `http://localhost:5064`)
   - Navigate to that URL in your browser
   - The Swagger UI will load automatically

## 📋 Features

- **RESTful API** endpoints for user management
- **Token-based authentication** system
- **CRUD operations** (Create, Read, Update, Delete)
- **Comprehensive middleware** pipeline (error handling, authentication, logging)
- **Input validation** and error handling
- **Swagger/OpenAPI** documentation
- **Structured logging** with Serilog
- **In-memory data storage** with demo data

## 🛠️ Prerequisites

- **.NET 9.0 SDK** or later
- **Visual Studio 2022** (optional) OR **Visual Studio Code**
- **Git** (for cloning the repository)

## 📚 Documentation

For detailed documentation, API endpoints, and usage examples, see:
**[UserManagementAPI/README.md](UserManagementAPI/README.md)**

## 🔐 Quick Authentication

1. **Get a token:**
   ```bash
   curl -X POST http://localhost:[PORT]/api/auth/token \
     -H "Content-Type: application/json" \
     -d '{"username": "demo", "password": "demo123"}'
   ```

2. **Use the token:**
   ```bash
   curl -X GET http://localhost:[PORT]/api/users \
     -H "Authorization: Bearer YOUR_TOKEN_HERE"
   ```

**Note:** Any username/password combination works for this demo API.

## 📁 Project Structure

```
UserManagementApi/
├── .gitignore                      # Git ignore rules
├── README.md                       # This file
├── UserManagementAPI.sln           # Visual Studio Solution
└── UserManagementAPI/              # Main project
    ├── UserManagementAPI.csproj    # Project file
    ├── README.md                   # Detailed documentation
    ├── Program.cs                  # Application entry point
    ├── Controllers/                # API endpoints
    ├── Models/                     # Data models
    ├── Services/                   # Business logic
    ├── Data/                       # Data access
    ├── Middleware/                 # Custom middleware
    └── Properties/                 # Configuration
```

## 🧪 Available Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/token` | Generate authentication token |
| GET | `/api/users` | Get all users |
| GET | `/api/users/{id}` | Get user by ID |
| POST | `/api/users` | Create new user |
| PUT | `/api/users/{id}` | Update existing user |
| DELETE | `/api/users/{id}` | Delete user |

## 💡 Demo Data

The API includes 8 pre-populated users from these departments:
- IT Department
- HR Department  
- Finance Department
- Marketing Department
- Operations Department

## 🔧 Development

1. **Open in Visual Studio:**
   ```bash
   start UserManagementAPI.sln
   ```

2. **Open in VS Code:**
   ```bash
   code .
   ```

3. **Run with specific port:**
   ```bash
   dotnet run --project UserManagementAPI --urls=http://localhost:5001
   ```

## 📝 License

This project is for demonstration purposes.

---

**For complete API documentation, examples, and troubleshooting, see [UserManagementAPI/README.md](UserManagementAPI/README.md)**
