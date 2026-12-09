# Task 06 – Authentication and Authorization API

## Overview

This project implements a secure RESTful Authentication and Authorization API using ASP.NET Core Web API and ASP.NET Core Identity.

The application provides user registration, email/password authentication, JWT-based authentication, Google OAuth login, and role-based and claims-based authorization.

## Technologies Used

- C#
- .NET 9
- ASP.NET Core Web API
- ASP.NET Core Identity
- Entity Framework Core
- SQLite
- JWT Bearer Authentication
- Google OAuth 2.0
- Swagger / OpenAPI
- Visual Studio 2022

## Project Structure

```text
Task-06-Authentication-Authorization/
│
├── AuthenticationAuthorizationApi/
│   ├── Controllers/
│   │   ├── AdminController.cs
│   │   ├── AuthController.cs
│   │   └── WeatherForecastController.cs
│   │
│   ├── Data/
│   │   └── ApplicationDbContext.cs
│   │
│   ├── DTOs/
│   │   ├── LoginDto.cs
│   │   └── RegisterDto.cs
│   │
│   ├── Migrations/
│   ├── Models/
│   │   └── ApplicationUser.cs
│   │
│   ├── Services/
│   │   └── JwtService.cs
│   │
│   ├── Properties/
│   ├── Program.cs
│   ├── appsettings.json
│   └── AuthenticationAuthorizationApi.csproj
│
├── .gitignore
└── Task06AuthenticationAuthorization.sln
```

## Implemented Features

### 1. User Registration

- Register users with full name, email, and password.
- Validate duplicate email addresses.
- Store users using ASP.NET Core Identity.
- Assign the default User role.
- Assign the `reports.read` permission claim.

### 2. User Login

- Authenticate users using email and password.
- Validate credentials.
- Generate JWT access tokens.
- Return user information and assigned roles.

### 3. JWT Authentication

- Generate signed JWT access tokens.
- Validate token issuer and audience.
- Validate token lifetime and signing key.
- Support Bearer token authentication.

### 4. Google OAuth Authentication

- Authenticate users through Google.
- Create application accounts for new Google users.
- Link Google accounts to existing application accounts.
- Assign the default User role.
- Generate application JWT tokens after successful Google authentication.

### 5. Role-Based Authorization

Two application roles are implemented:

- Admin
- User

Administrative endpoints are protected using role-based authorization.

### 6. Claims-Based Authorization

The application uses the following permission claim:

`permission: reports.read`

The `CanViewReports` authorization policy checks this permission.

### 7. Database Management

- SQLite database.
- Entity Framework Core.
- ASP.NET Core Identity database tables.
- Entity Framework Core migrations.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a new user |
| POST | `/api/Auth/login` | Login using email and password |
| GET | `/api/Auth/google-login` | Start Google authentication |
| GET | `/api/Auth/google-callback` | Handle Google authentication callback |
| GET | `/api/Admin/profile` | Access authenticated user profile |
| GET | `/api/Admin/dashboard` | Admin-only dashboard |
| GET | `/api/Admin/reports` | Access reports with required permission |
| GET | `/WeatherForecast` | Weather forecast sample endpoint |

## Authorization Rules

| Endpoint | Required Access |
|---|---|
| `/api/Admin/profile` | Authenticated user |
| `/api/Admin/dashboard` | Admin role |
| `/api/Admin/reports` | `reports.read` permission |

## Installation and Execution

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022
- SQLite
- Google Cloud account for Google OAuth configuration

### 1. Clone the repository

```bash
git clone YOUR_REPOSITORY_URL
```

### 2. Navigate to the project

```bash
cd Task-06-Authentication-Authorization/AuthenticationAuthorizationApi
```

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Configure secrets

Use .NET User Secrets to configure:

- JWT signing key
- JWT issuer and audience
- Administrator email and password
- Google OAuth Client ID
- Google OAuth Client Secret

Never commit actual secrets to GitHub.

### 5. Apply database migrations

```bash
dotnet ef database update
```

### 6. Run the application

```bash
dotnet run
```

### 7. Open Swagger

Use the local Swagger URL printed in the terminal.

## Testing Results

The following tests were performed during development:

- Successful user registration.
- Duplicate email registration rejection.
- Successful email/password login.
- Invalid password rejection.
- JWT generation and validation.
- Successful Google authentication.
- Google user account creation and linking.
- Authenticated profile access.
- Admin-only endpoint protection.
- Claims-based report authorization.
- Unauthorized access rejection.
- Successful administrator access.

## Security Considerations

- JWT signing keys are stored using .NET User Secrets during development.
- Google OAuth credentials are stored outside source control.
- Database files are excluded from Git.
- Development configuration files are excluded from Git.
- Role-based and claims-based authorization are applied to protected endpoints.

## Future Improvements

- Microsoft OAuth integration.
- Email verification.
- Password reset functionality.
- Refresh token implementation.
- Rate limiting and additional security hardening.
- Automated unit and integration tests.

## Author

Developed as part of the DotNet Development Internship – Task 06.
