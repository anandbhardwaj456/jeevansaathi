# JeevanSetu Phase 1 - Citizen Identity Platform
## Architecture Documentation

### Overview
JeevanSetu Phase 1 is the foundational Citizen Identity Platform for India's Emergency Response Network. It provides secure citizen registration, authentication, and identity management capabilities that will serve as the backbone for all future modules (Emergency Dispatch, Ambulance Network, Hospital Network, etc.).

### Project Structure

```
src/
├── JeevanSetu.Api/              # ASP.NET Core Web API entry point
├── JeevanSetu.Application/      # Application logic and use cases (CQRS via MediatR)
├── JeevanSetu.Domain/           # Domain entities and business rules
├── JeevanSetu.Infrastructure/   # Cross-cutting concerns (services, crypto, etc.)
├── JeevanSetu.Persistence/      # Entity Framework Core DbContext and configurations
└── JeevanSetu.Shared/           # Shared models and utilities

tests/
├── JeevanSetu.UnitTests/        # Unit tests
└── JeevanSetu.IntegrationTests/ # Integration tests
```

### Architectural Layers

#### 1. Domain Layer (JeevanSetu.Domain)
**Responsibility**: Pure business logic and rules.

**Contents**:
- **Entities**: `Citizen`, `CitizenAddress`, `EmergencyContact`
  - Rich domain models with behavioral methods
  - Domain events for integration events
- **Value Objects**: Used for encapsulation
- **Enums**: `Gender`, `AddressType`
- **Events**: `DomainEvent`, `CitizenRegistered`
- **Common**: `BaseEntity` with audit fields (CreatedOn, UpdatedOn, CreatedBy, UpdatedBy, IsActive, RowVersion)

**Key Patterns**:
- Domain-driven design with rich entities
- Domain events for future async processing
- Soft delete with IsActive flag
- Optimistic concurrency with RowVersion

#### 2. Application Layer (JeevanSetu.Application)
**Responsibility**: Application orchestration and use cases.

**Contents**:
- **Features**: Organized by bounded context (Citizens)
  - Commands: `RegisterCitizen`
  - Queries: `GetCitizenById`
  - Handlers: Command/Query handlers
  - Validators: FluentValidation rules
- **Common**: Interfaces (`IApplicationDbContext`, `IJeevanIdGenerator`, `ISensitiveDataProtector`)

**Key Patterns**:
- CQRS (Command Query Responsibility Segregation) via MediatR
- FluentValidation for input validation
- Dependency Injection for loose coupling
- Result<T> pattern for error handling

#### 3. Infrastructure Layer (JeevanSetu.Infrastructure)
**Responsibility**: External dependencies and services.

**Contents**:
- **Services**:
  - `JeevanIdGenerator`: Generates permanent Jeevan IDs (JEVN-GUID format)
  - `SensitiveDataProtector`: PBKDF2 hashing for Aadhaar and Government IDs

**Key Patterns**:
- Interface-based services for testability
- Encryption/hashing for PII (Personally Identifiable Information)
- PBKDF2 with HMACSHA256 for password hashing

#### 4. Persistence Layer (JeevanSetu.Persistence)
**Responsibility**: Data access and database configuration.

**Contents**:
- **ApplicationDbContext**: EF Core DbContext
- **ApplicationUser**: Extended IdentityUser with JeevanId
- **Entity Configurations**: Fluent API configurations

**Key Patterns**:
- Entity Framework Core with SQL Server
- Soft deletion with IsActive
- Audit fields auto-updated on SaveChangesAsync
- Unique constraints (JeevanId)
- Foreign key constraints with Restrict delete behavior

#### 5. API Layer (JeevanSetu.Api)
**Responsibility**: HTTP endpoints and entry point.

**Contents**:
- **Controllers**:
  - `CitizenController`: Citizen registration and retrieval
  - `AuthenticationController`: JWT authentication and user registration
- **Middleware**: Exception handling
- **Extensions**: Dependency injection setup
- **appsettings.json**: Configuration

**Key Patterns**:
- RESTful endpoints
- JWT authentication with Bearer tokens
- Global exception handling middleware
- Consistent API response format (ApiResponse<T>)

### Security Architecture

#### PII Protection
- Aadhaar and Government IDs are **never stored in plaintext**
- Only PBKDF2 hashes (with salt) are persisted
- Compare hashes for duplicate detection
- Sensitive data is never exposed in API responses

#### Authentication
- **JWT Bearer Tokens** for stateless authentication
- 12-character minimum password with complexity requirements
- Identity framework for user management
- Claims-based authorization

#### Authorization
- Role-based access control (RBAC) ready
- Policy-based authorization extensible
- Protected endpoints require [Authorize] attribute

### Data Model

#### Citizens Table
```sql
CREATE TABLE Citizens (
    Id GUID PRIMARY KEY,
    JeevanId VARCHAR(50) UNIQUE NOT NULL,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    DateOfBirth DATETIME NOT NULL,
    Gender INT NOT NULL,
    AadhaarHash VARCHAR(128) NOT NULL,
    GovernmentIdHash VARCHAR(128) NOT NULL,
    MobileNumber VARCHAR(20) NOT NULL,
    EmailAddress VARCHAR(256) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedOn DATETIME DEFAULT GETUTCDATE(),
    UpdatedOn DATETIME DEFAULT GETUTCDATE(),
    CreatedBy VARCHAR(100),
    UpdatedBy VARCHAR(100),
    RowVersion ROWVERSION
)
```

#### CitizenAddresses Table
```sql
CREATE TABLE CitizenAddresses (
    Id GUID PRIMARY KEY,
    CitizenId GUID FOREIGN KEY REFERENCES Citizens(Id) ON DELETE RESTRICT,
    AddressLine1 VARCHAR(250) NOT NULL,
    AddressLine2 VARCHAR(250),
    City VARCHAR(100) NOT NULL,
    State VARCHAR(100) NOT NULL,
    PostalCode VARCHAR(20) NOT NULL,
    Country VARCHAR(100) NOT NULL,
    AddressType INT NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedOn DATETIME DEFAULT GETUTCDATE(),
    UpdatedOn DATETIME DEFAULT GETUTCDATE(),
    CreatedBy VARCHAR(100),
    UpdatedBy VARCHAR(100),
    RowVersion ROWVERSION
)
```

#### EmergencyContacts Table
```sql
CREATE TABLE EmergencyContacts (
    Id GUID PRIMARY KEY,
    CitizenId GUID FOREIGN KEY REFERENCES Citizens(Id) ON DELETE RESTRICT,
    Name VARCHAR(150) NOT NULL,
    Relationship VARCHAR(100) NOT NULL,
    PhoneNumber VARCHAR(20) NOT NULL,
    EmailAddress VARCHAR(256),
    IsActive BIT DEFAULT 1,
    CreatedOn DATETIME DEFAULT GETUTCDATE(),
    UpdatedOn DATETIME DEFAULT GETUTCDATE(),
    CreatedBy VARCHAR(100),
    UpdatedBy VARCHAR(100),
    RowVersion ROWVERSION
)
```

### API Endpoints

#### Authentication
- `POST /api/v1/auth/register` - Register new user
- `POST /api/v1/auth/login` - Generate JWT token

#### Citizens
- `POST /api/v1/citizens` - Register new citizen
- `GET /api/v1/citizens/{jeevanId}` - Retrieve citizen (requires auth)

### Domain Events
- **CitizenRegistered**: Fired when a new citizen is registered
  - Contains: JeevanId, MobileNumber, EmailAddress
  - Future use: Trigger SMS/Email notifications, logging, audit trails

### Future Scalability Considerations

#### Event-Driven Architecture Ready
- Domain events are already part of the system
- Event handlers can be added without modifying core logic
- Future modules can subscribe to citizen events

#### Microservices Ready
- Domain boundaries are clearly defined
- Each bounded context can be extracted to a microservice
- Shared kernel is minimal (only domain events)

#### Multi-tenancy Ready
- Audit fields support tenant tracking
- CreatedBy and UpdatedBy can store tenant IDs

#### Performance Optimization
- Projection queries (AsNoTracking) for read-heavy scenarios
- Index on JeevanId (unique) for fast lookups
- Soft delete allows efficient archive queries

### Testing Strategy

#### Unit Tests
- Domain entity behavior (CitizenTests)
- Validation rules (RegisterCitizenCommandValidatorTests)
- No database dependencies

#### Integration Tests
- Full API endpoint testing
- In-memory database for isolation
- End-to-end request/response validation

### Dependencies

**Core Frameworks**:
- ASP.NET Core 8
- Entity Framework Core 8
- MediatR 12
- FluentValidation 11.6

**Security**:
- Microsoft Identity
- JWT Bearer Authentication
- Data Protection API

**Logging & Monitoring**:
- Serilog for structured logging
- Request/Response logging middleware

### Configuration

**appsettings.json**:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=JeevanSetu;..."
  },
  "Jwt": {
    "Key": "SuperSecretSigningKey",
    "Issuer": "JeevanSetu",
    "Audience": "JeevanSetuClients",
    "ExpiresInMinutes": 60
  }
}
```

### Deployment Considerations

1. **Environment Variables**: Store secrets (JWT Key, DB connection strings) in environment variables, not appsettings
2. **Database Migrations**: Use EF Core migrations for schema changes
3. **Health Checks**: Add health check endpoints for orchestration platforms
4. **Logging**: Structured logging with correlation IDs for distributed tracing
5. **HTTPS**: Always use HTTPS in production
6. **Rate Limiting**: Add rate limiting for registration and login endpoints

### Next Steps (Phase 2+)

1. **Emergency Dispatch Module**: Consume citizen data for emergency routing
2. **Ambulance Network**: Track and coordinate ambulances
3. **Hospital Network**: Manage hospital beds and resources
4. **Insurance Network**: Link insurance policies to citizens
5. **Blood Bank Network**: Link blood type and donation history
6. **Message Queue**: Add RabbitMQ/Azure Service Bus for async event processing
7. **API Gateway**: Add request authentication and routing
8. **Caching**: Add Redis for frequently accessed data
9. **Search**: Add Elasticsearch for citizen search
10. **Analytics**: Add data warehouse for reporting
