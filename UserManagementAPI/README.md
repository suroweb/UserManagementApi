# User Management API

A comprehensive User Management API built with ASP.NET Core Web API for TechHive Solutions. This project demonstrates professional back-end development skills with proper middleware implementation, error handling, authentication, and logging.

## Table of Contents
- [Project Description](#project-description)
- [Prerequisites](#prerequisites)
- [Setup Instructions](#setup-instructions)
- [Running the Project](#running-the-project)
- [API Documentation](#api-documentation)
- [Authentication Guide](#authentication-guide)
- [Testing Instructions](#testing-instructions)
- [Project Structure](#project-structure)
- [Troubleshooting](#troubleshooting)
- [Verification](#verification)

## Project Description

This User Management API provides a complete CRUD (Create, Read, Update, Delete) system for managing users within an organization. It features:
- RESTful API endpoints for user management
- Token-based authentication system
- Comprehensive middleware pipeline (error handling, authentication, logging)
- In-memory data storage with mockup data
- Input validation and error handling
- Structured logging with Serilog
- Swagger/OpenAPI documentation

## Prerequisites

Before running this project, ensure you have the following installed:

- **.NET 8.0 SDK** or later
  - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
  - Verify installation: `dotnet --version`
- **Visual Studio 2022** (optional but recommended) OR **Visual Studio Code**
  - VS Code with C# extension
- **Postman** (for API testing)
  - Download from: https://www.postman.com/downloads/
- **Git** (for cloning the repository)

## Setup Instructions

1. **Clone the Repository**
   ```bash
   git clone <repository-url>
   cd UserManagementAPI
   ```

2. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

3. **Build the Project**
   ```bash
   dotnet build
   ```

4. **Verify the Build**
   Check that the build completes without errors. You should see:
   ```
   Build succeeded.
   0 Warning(s)
   0 Error(s)
   ```

## Running the Project

### Using Command Line
```bash
dotnet run
```

The API will start and be available at:
- **HTTP**: `http://localhost:[PORT]` (Port automatically assigned by .NET)
- **Swagger UI**: Opens automatically in development mode

**Note**: .NET automatically selects an available port (typically 5000-5999). Check the console output to see the exact URL.

Example console output:
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5064
```

### Using Visual Studio
1. Open `UserManagementAPI.sln` in Visual Studio
2. Press `F5` or click the "Run" button
3. The browser will open automatically with Swagger UI

### Using Visual Studio Code
1. Open the project folder in VS Code
2. Press `F5` to start debugging
3. Or use the integrated terminal: `dotnet run`

## API Documentation

### Base URL
```
http://localhost:[PORT]
```
**Note**: Replace `[PORT]` with the actual port shown in your console when starting the API.

### Available Endpoints

#### Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/token` | Generate authentication token |

#### User Management
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/users` | Get all users |
| GET | `/api/users/{id}` | Get user by ID |
| POST | `/api/users` | Create new user |
| PUT | `/api/users/{id}` | Update existing user |
| DELETE | `/api/users/{id}` | Delete user |

### User Model
```json
{
  "id": 0,
  "firstName": "string",
  "lastName": "string",
  "email": "user@example.com",
  "department": "string",
  "createdDate": "2024-01-01T00:00:00Z",
  "isActive": true
}
```

## Authentication Guide

### Getting a Token

1. **Request a Token**
   ```bash
   curl -X POST http://localhost:[PORT]/api/auth/token \
     -H "Content-Type: application/json" \
     -d '{
       "username": "demo",
       "password": "demo123"
     }'
   ```

   **Note**: Any username/password combination works for this demo API.

2. **Response**
   ```json
   {
     "token": "demo-token-xxxx-xxxx-xxxx",
     "expiresAt": "2024-01-02T00:00:00Z",
     "username": "demo"
   }
   ```

### Using the Token

Include the token in your API requests using one of these methods:

**Method 1: Authorization Header (Recommended)**
```bash
curl -X GET http://localhost:[PORT]/api/users \
  -H "Authorization: Bearer demo-token-xxxx-xxxx-xxxx"
```

**Method 2: X-Auth-Token Header**
```bash
curl -X GET http://localhost:[PORT]/api/users \
  -H "X-Auth-Token: demo-token-xxxx-xxxx-xxxx"
```

## Testing Instructions

### Using Postman

1. **Import Collection**
   - Open Postman
   - Create a new collection named "User Management API"

2. **Set Up Authentication**
   - Create a POST request to `http://localhost:[PORT]/api/auth/token`
   - Set Body to raw JSON:
     ```json
     {
       "username": "testuser",
       "password": "testpass"
     }
     ```
   - Send request and copy the token from response

3. **Configure Collection Authorization**
   - Go to collection settings
   - Under Authorization tab, select "Bearer Token"
   - Paste your token

4. **Test CRUD Operations**

   **a. Get All Users**
   - GET `http://localhost:[PORT]/api/users`
   - Expected: List of all users

   **b. Get User by ID**
   - GET `http://localhost:[PORT]/api/users/1`
   - Expected: Single user details

   **c. Create New User**
   - POST `http://localhost:[PORT]/api/users`
   - Body:
     ```json
     {
       "firstName": "New",
       "lastName": "User",
       "email": "newuser@techhive.com",
       "department": "IT Department",
       "isActive": true
     }
     ```
   - Expected: Created user with assigned ID

   **d. Update User**
   - PUT `http://localhost:[PORT]/api/users/1`
   - Body:
     ```json
     {
       "firstName": "Updated",
       "lastName": "Name",
       "email": "updated@techhive.com",
       "department": "HR Department",
       "isActive": true
     }
     ```
   - Expected: Updated user details

   **e. Delete User**
   - DELETE `http://localhost:[PORT]/api/users/1`
   - Expected: 204 No Content

### Testing Error Scenarios

1. **No Authentication Token**
   - Remove Authorization header
   - Expected: 401 Unauthorized

2. **Invalid User ID**
   - GET `http://localhost:[PORT]/api/users/999`
   - Expected: 404 Not Found

3. **Duplicate Email**
   - Try creating two users with same email
   - Expected: 409 Conflict

4. **Invalid Data**
   - POST user without required fields
   - Expected: 400 Bad Request with validation errors

### Using Swagger UI

The Swagger UI provides an interactive interface to test all API endpoints without external tools like Postman.

#### **Step 1: Open Swagger UI**
1. Ensure the API is running: `dotnet run`
2. Check the console output for the actual URL (e.g., `http://localhost:5064`)
3. Navigate to that URL in your browser
4. The Swagger UI will load automatically in development mode

#### **Step 2: Generate Authentication Token**
1. **Locate the Auth Endpoint**: Find `/api/auth/token` in the endpoint list (usually at the top)
2. **Expand the Endpoint**: Click on the `/api/auth/token` endpoint to expand it
3. **Try it Out**: Click the **"Try it out"** button on the right
4. **Enter Credentials**: In the request body field, enter:
   ```json
   {
     "username": "demo",
     "password": "demo123"
   }
   ```
   **Note**: Any username/password combination works for this demo API
5. **Execute**: Click the **"Execute"** button
6. **Copy Token**: From the response, copy only the token value (e.g., `"demo-token-xxxx-xxxx-xxxx"`)

#### **Step 3: Authorize Swagger UI**
1. **Find Authorize Button**: Look for the **"Authorize"** button (🔒 lock icon) at the top right of the page
2. **Click Authorize**: This opens the authorization dialog
3. **Enter Token**: 
   - Paste **only the token value** (without "Bearer" prefix)
   - Example: `demo-token-xxxx-xxxx-xxxx`
4. **Authorize**: Click **"Authorize"** button in the dialog
5. **Close Dialog**: Click **"Close"** to return to the main interface

#### **Step 4: Test API Endpoints**
Now all protected endpoints will show a 🔒 icon indicating they're authenticated:

1. **Get All Users**:
   - Expand `GET /api/users`
   - Click "Try it out" → "Execute"
   - Should return list of 8 pre-populated users

2. **Get User by ID**:
   - Expand `GET /api/users/{id}`
   - Enter ID (e.g., `1`) in the parameter field
   - Click "Execute"

3. **Create New User**:
   - Expand `POST /api/users`
   - Click "Try it out"
   - Use this example data:
     ```json
     {
       "firstName": "Max",
       "lastName": "Mustermann",
       "email": "max.mustermann@techhive.com",
       "department": "Research & Development",
       "isActive": true
     }
     ```
   - Click "Execute"

4. **Update User**:
   - Expand `PUT /api/users/{id}`
   - Enter existing user ID
   - Modify user data and execute

5. **Delete User**:
   - Expand `DELETE /api/users/{id}`
   - Enter user ID to delete
   - Click "Execute" (should return 204 No Content)

#### **Available Departments**
Based on the pre-populated data, these departments are currently in use:
- **IT Department** (2 users: John Smith, Lisa Anderson)
- **HR Department** (2 users: Sarah Johnson, Jennifer Martinez)  
- **Finance Department** (2 users: Michael Davis, James Taylor)
- **Marketing Department** (1 user: Emily Wilson)
- **Operations Department** (1 user: David Brown)

**Creating New Departments**: You can create users with any department name - the system accepts free text for the department field. For example:
- "Research & Development"
- "Customer Support" 
- "Quality Assurance"
- "Legal Department"

#### **Swagger UI Features**
- **Real-time Testing**: All requests are sent to the actual API
- **Response Viewing**: See actual HTTP responses with status codes
- **Schema Information**: View request/response models and validation rules
- **Error Handling**: See detailed error messages for failed requests
- **Authentication Status**: 🔒 icons show which endpoints require authentication

#### **Troubleshooting Swagger UI**
- **401 Unauthorized**: Token expired or not set - generate a new token
- **Token Not Working**: Ensure you copied only the token value without "Bearer"
- **Swagger Not Loading**: Check that the API is running on the correct port
- **CORS Issues**: Use the browser's developer tools to check for CORS errors

## Project Structure

```
UserManagementAPI/
├── Controllers/
│   ├── AuthController.cs       # Authentication endpoints
│   └── UsersController.cs      # User CRUD endpoints
├── Data/
│   └── InMemoryUserStore.cs    # In-memory data storage
├── Middleware/
│   ├── ErrorHandlingMiddleware.cs    # Global error handling
│   ├── AuthenticationMiddleware.cs   # Token validation
│   └── LoggingMiddleware.cs         # Request/response logging
├── Models/
│   ├── User.cs                 # User entity model
│   └── AuthToken.cs           # Authentication models
├── Services/
│   ├── IUserService.cs        # User service interface
│   ├── UserService.cs         # User business logic
│   ├── IAuthService.cs        # Auth service interface
│   └── AuthService.cs         # Authentication logic
├── logs/
│   └── ApiLog.txt             # Application logs
├── Program.cs                  # Application entry point
├── appsettings.json           # Configuration
└── README.md                  # This file
```

## Troubleshooting

### Common Issues and Solutions

1. **Port Already in Use**
   - .NET automatically selects an available port
   - If you need a specific port, use: `dotnet run --urls=http://localhost:5001`
   - Check console output for the actual assigned port

2. **Package Restore Failures**
   - Error: "Unable to resolve package"
   - Solution: 
     ```bash
     dotnet nuget locals all --clear
     dotnet restore
     ```

3. **Build Errors**
   - Ensure .NET 8.0 SDK is installed
   - Run `dotnet --list-sdks` to verify

4. **Authentication Not Working**
   - Ensure you're including the token in requests
   - Check token hasn't expired (24-hour validity)
   - Verify correct header format: `Authorization: Bearer <token>`

5. **Logs Not Being Created**
   - Check write permissions for the application directory
   - Logs directory is created automatically on startup

## Verification

To verify the project is working correctly:

1. **Check API Health**
   - Start the API with `dotnet run`
   - Note the URL from console output (e.g., `http://localhost:5064`)
   - Navigate to that URL - Swagger UI should load successfully

2. **Verify Authentication**
   - Get a token from `/api/auth/token`
   - Token should be returned with expiration date

3. **Test User Operations**
   - Get all users should return 8 pre-populated users
   - Create, update, and delete operations should work

4. **Check Logging**
   - Look for `logs/ApiLog.txt` file
   - Should contain startup message and request logs

5. **Verify Middleware Order**
   - Make request with invalid token
   - Should get proper 401 error response
   - Error should be logged

## Sample Requests

### Get Token
```bash
curl -X POST http://localhost:[PORT]/api/auth/token \
  -H "Content-Type: application/json" \
  -d '{"username": "demo", "password": "demo123"}'
```

### Get All Users
```bash
curl -X GET http://localhost:[PORT]/api/users \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Create User
```bash
curl -X POST http://localhost:[PORT]/api/users \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "firstName": "Jane",
    "lastName": "Doe",
    "email": "jane.doe@techhive.com",
    "department": "Finance Department",
    "isActive": true
  }'
```

## Notes

- This is a demo API with simplified authentication
- Tokens expire after 24 hours
- All data is stored in memory and will be lost on restart
- Logs are written to `logs/ApiLog.txt` with daily rotation
- The API includes 8 pre-populated users from various departments