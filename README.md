# JeevanSetu Phase 1 - Development Guide

## Project Overview

JeevanSetu Phase 1 is the Citizen Identity Platform - the foundational module for India's Emergency Response Network. It handles secure citizen registration, authentication, and identity management.

## Prerequisites

- .NET 8 SDK (https://dotnet.microsoft.com/download)
- SQL Server (2019 or later) or LocalDB
- Visual Studio 2022 or VS Code with C# extension
- Git

## Setup Instructions

### 1. Clone and Restore Dependencies

```bash
cd JeevanSetu
dotnet restore
```

### 2. Configure Database Connection

Edit `src/JeevanSetu.Api/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=JeevanSetu;Trusted_Connection=True;"
  }
}
```

For SQL Server:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=JeevanSetu;User Id=sa;Password=YOUR_PASSWORD;"
  }
}
```

### 3. Apply Database Migrations

```bash
cd src/JeevanSetu.Api
dotnet ef database update --project ../JeevanSetu.Persistence
```

### 4. Run the Application

```bash
dotnet run --project src/JeevanSetu.Api
```

Server will start at: `https://localhost:5001`
Swagger UI: `https://localhost:5001/swagger`

## Project Structure

```
JeevanSetu/
├── src/
│   ├── JeevanSetu.Api/           # Web API entry point
│   ├── JeevanSetu.Application/   # Use cases & CQRS
│   ├── JeevanSetu.Domain/        # Business logic & entities
│   ├── JeevanSetu.Infrastructure/# Services & utilities
│   ├── JeevanSetu.Persistence/   # Data access layer
│   └── JeevanSetu.Shared/        # Shared models
├── tests/
│   ├── JeevanSetu.UnitTests/     # Unit tests
│   └── JeevanSetu.IntegrationTests/ # Integration tests
├── ARCHITECTURE.md               # Architecture documentation
└── README.md                     # This file
```

## Building & Testing

### Build Solution

```bash
dotnet build
```

### Run All Tests

```bash
dotnet test
```

### Run Specific Test Project

```bash
dotnet test tests/JeevanSetu.UnitTests
dotnet test tests/JeevanSetu.IntegrationTests
```

### Run with Coverage

```bash
dotnet test /p:CollectCoverage=true
```

## API Endpoints

### Authentication

#### Register User
```bash
POST /api/v1/auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass123!",
  "jeevanId": "JEVN-12345"
}
```

#### Login
```bash
POST /api/v1/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "SecurePass123!"
}

Response:
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "userId": "user-id"
  }
}
```

### Citizens

#### Register Citizen
```bash
POST /api/v1/citizens
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "dateOfBirth": "1990-01-01T00:00:00Z",
  "gender": "Male",
  "aadhaarNumber": "123456789012",
  "governmentIdNumber": "ABCD1234E",
  "mobileNumber": "9999999999",
  "emailAddress": "john@example.com"
}

Response:
{
  "success": true,
  "data": {
    "jeevanId": "JEVN-550e8400-e29b-41d4-a716-446655440000"
  },
  "message": "Citizen registered successfully."
}
```

#### Get Citizen (requires authentication)
```bash
GET /api/v1/citizens/{jeevanId}
Authorization: Bearer {token}

Response:
{
  "success": true,
  "data": {
    "jeevanId": "JEVN-550e8400-e29b-41d4-a716-446655440000",
    "firstName": "John",
    "lastName": "Doe",
    "dateOfBirth": "1990-01-01T00:00:00Z",
    "gender": "Male",
    "mobileNumber": "9999999999",
    "emailAddress": "john@example.com",
    "isActive": true
  },
  "message": "Citizen retrieved successfully."
}
```

## Development Workflow

### 1. Adding a New Feature

**Step 1**: Create domain entity/value object in `Domain` layer
```csharp
// src/JeevanSetu.Domain/Entities/YourEntity.cs
public sealed class YourEntity : BaseEntity { }
```

**Step 2**: Create application command/query in `Application` layer
```csharp
// src/JeevanSetu.Application/Features/YourFeature/Commands/YourCommand.cs
public sealed class YourCommand : IRequest<Result<YourResponse>> { }

// src/JeevanSetu.Application/Features/YourFeature/Commands/YourCommandHandler.cs
public sealed class YourCommandHandler : IRequestHandler<YourCommand, Result<YourResponse>> { }

// src/JeevanSetu.Application/Features/YourFeature/Commands/YourCommandValidator.cs
public sealed class YourCommandValidator : AbstractValidator<YourCommand> { }
```

**Step 3**: Register in DI and add controller endpoint
```csharp
// Extensions already wired in Program.cs
// Just create the controller endpoint
```

### 2. Writing Tests

**Unit Test**:
```csharp
// tests/JeevanSetu.UnitTests/Features/YourFeatureTests.cs
[Fact]
public void YourTest_ValidInput_ShouldSucceed()
{
    // Arrange
    // Act
    // Assert
}
```

**Integration Test**:
```csharp
// tests/JeevanSetu.IntegrationTests/Controllers/YourControllerTests.cs
[Fact]
public async Task YourEndpoint_ValidRequest_ShouldReturnOk()
{
    // Uses TestWebApplicationFactory with in-memory database
}
```

### 3. Database Migrations

Create migration:
```bash
dotnet ef migrations add MigrationName --project src/JeevanSetu.Persistence
```

Apply migration:
```bash
dotnet ef database update --project src/JeevanSetu.Persistence
```

### 4. Code Style & Conventions

- **Naming**: PascalCase for classes, camelCase for variables
- **Records**: Use for immutable request/response models
- **Sealed Classes**: Use `sealed` for entities and handlers
- **Nullability**: Use `#nullable enable` and handle null properly
- **Constants**: Use `const` in enums and static classes
- **Comments**: Focus on "why", not "what"

## Logging

Logs are output to console via Serilog. To view structured logs:

```bash
dotnet run --project src/JeevanSetu.Api
```

Look for logs with:
- `CreatedOn`: Timestamp
- `SourceContext`: Which service
- `CorrelationId`: Trace across requests
- `UserId`: Who performed the action

## Troubleshooting

### Database Connection Error
```
Error: "Could not connect to server"
```
**Solution**: 
- Verify SQL Server is running
- Check connection string in appsettings.json
- Use `sqlcmd -L` to list available servers

### Migration Error
```
Error: "The entity type 'X' requires a primary key"
```
**Solution**: Ensure entity inherits from `BaseEntity` or configure key with Fluent API

### JWT Token Invalid
```
Error: "Invalid token"
```
**Solution**: 
- Verify token hasn't expired
- Check JWT secret key matches between generation and validation
- Ensure Authorization header format is "Bearer {token}"

## Contributing

### Code Review Checklist
- [ ] Tests pass locally
- [ ] Code follows naming conventions
- [ ] No hardcoded secrets
- [ ] No N+1 queries
- [ ] Async/await used properly
- [ ] Validation applied to all inputs
- [ ] Error messages are user-friendly

### Pull Request Template
```markdown
## Description
What changes does this PR make?

## Type of Change
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change

## Testing
How was this tested?

## Screenshots
If applicable, add screenshots.
```

## Performance Considerations

- **Async**: All database operations use async/await
- **Projections**: Queries use `.AsNoTracking()` for read-only operations
- **Indexing**: JeevanId has unique index for fast lookups
- **Validation**: Done at boundary (controller/command validator)
- **Caching**: Ready for Redis integration in future phases

## Security Best Practices

- **PII**: Aadhaar and Government IDs are hashed, never stored in plaintext
- **Passwords**: Minimum 12 characters, complexity enforced
- **JWT**: Signed with HS256, includes expiration
- **CORS**: Configure in appsettings for frontend domains
- **HTTPS**: Always use in production

## Useful Commands

```bash
# Build
dotnet build

# Test
dotnet test

# Run
dotnet run --project src/JeevanSetu.Api

# Create migration
dotnet ef migrations add YourMigrationName --project src/JeevanSetu.Persistence

# List migrations
dotnet ef migrations list --project src/JeevanSetu.Persistence

# Clean
dotnet clean

# Format code
dotnet format

# Restore packages
dotnet restore
```

## Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [MediatR](https://github.com/jbogard/MediatR)
- [FluentValidation](https://docs.fluentvalidation.net)
- [Clean Architecture](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)

## Support

For issues or questions:
1. Check ARCHITECTURE.md for design decisions
2. Search existing issues/PRs
3. Create a new issue with detailed description
4. Include error logs and steps to reproduce

## License

This project is part of JeevanSetu - India's Emergency Response Network.
