
# BankApi

A RESTful banking account management API built with ASP.NET Core and C#.

This project demonstrates backend development using ASP.NET Core, Entity Framework Core, SQLite, JWT authentication, role-based authorization, and integration testing.

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- JWT Bearer Authentication
- xUnit
- ASP.NET Core Integration Testing
- Git and GitHub

## Features

- Create bank accounts
- Retrieve all accounts or find an account by owner
- Update account balances
- Delete bank accounts
- Calculate total balance across accounts
- Validate incoming requests
- JWT authentication and Admin-only write operations
- Standardized error handling using ProblemDetails
- Automated integration tests

## API Endpoints

| Method | Endpoint | Description | Access |
|--------|----------|-------------|--------|
| GET | `/api/accounts` | Get all accounts | Authenticated |
| GET | `/api/accounts/{owner}` | Get account by owner | Authenticated |
| GET | `/api/accounts/total-balance` | Calculate total balance | Authenticated |
| POST | `/api/accounts` | Create an account | Admin |
| PUT | `/api/accounts/{owner}` | Update account balance | Admin |
| DELETE | `/api/accounts/{owner}` | Delete account | Admin |

## Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio or another C# editor

### Configuration

The application uses SQLite for its database.

The development JWT signing key is managed with .NET User Secrets and is not included in the repository.

To configure your own development key, initialize User Secrets if necessary and store a Base64-encoded, cryptographically random 32-byte key under `Jwt:Key`.

Never commit JWT signing keys or other credentials.

### Run the API

From the directory containing `BankApi.csproj`:

```powershell
dotnet restore
dotnet ef database update
dotnet run
```

The application uses the address configured in `Properties/launchSettings.json`.

### Development Authentication

A development-only endpoint is available:

`POST /api/devtoken`

It issues a short-lived testing token with the Admin role.

This endpoint is unavailable outside the Development environment.

Production authentication with registered user accounts has not yet been implemented.

## Running Tests

From the repository root:

```powershell
dotnet test .\BankApi.Tests\BankApi.Tests.csproj
```

The integration tests cover account operations, validation, authorization, and exception handling.

## Project Status

Educational backend project under active development.

Planned improvements include real user authentication, additional security features, and further API enhancements.
