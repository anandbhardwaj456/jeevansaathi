# Database Migration Guide

## Overview
JeevanSetu uses Entity Framework Core 8 with SQL Server for data persistence. This guide explains how to create, manage, and apply database migrations.

## Prerequisites

1. .NET 8 SDK installed
2. SQL Server or LocalDB running
3. Connection string configured in `appsettings.json`

## First-Time Setup

### Step 1: Create Initial Migration

```bash
cd src/JeevanSetu.Api

dotnet ef migrations add InitialCreate --project ../JeevanSetu.Persistence
```

This command:
- Analyzes the DbContext configuration
- Detects all DbSet<T> entities
- Creates a migration file with SQL schema changes
- Saves to `Migrations/` folder

### Step 2: Apply Migration to Database

```bash
dotnet ef database update --project ../JeevanSetu.Persistence
```

This command:
- Connects to the database specified in connection string
- Creates database if it doesn't exist
- Applies all pending migrations
- Updates `__EFMigrationsHistory` table

### Step 3: Verify Schema

Check that tables were created:
```sql
-- In SQL Server Management Studio
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo'
```

Expected tables:
- Citizens
- CitizenAddresses
- EmergencyContacts
- AspNetUsers
- AspNetRoles
- AspNetUserRoles
- AspNetUserClaims
- AspNetUserLogins

## Common Operations

### List All Migrations

```bash
dotnet ef migrations list --project ../JeevanSetu.Persistence
```

Output shows:
- Migration name
- Timestamp (creation date)
- "Pending" if not applied yet
- Migration status

### Create New Migration (After Code Changes)

When you modify DbContext or entities:

```bash
dotnet ef migrations add YourMigrationName --project ../JeevanSetu.Persistence
```

Naming conventions:
- `AddCitizenTable` - Adding new entity
- `AddIsActiveColumnToXyz` - Adding column
- `RemoveDeprecatedColumn` - Removing column
- `RenameColumnXtoY` - Renaming column
- `CreateXIndex` - Adding index

### Preview Migration SQL

Before applying:

```bash
dotnet ef migrations script --project ../JeevanSetu.Persistence
```

Output:
- Complete SQL to be executed
- Useful for code review
- Can be saved to file: `--output migration.sql`

### Apply Specific Migration

```bash
# Apply specific migration
dotnet ef database update MigrationName --project ../JeevanSetu.Persistence

# Revert to previous migration
dotnet ef database update PreviousMigrationName --project ../JeevanSetu.Persistence

# Revert all migrations (empty database)
dotnet ef database update 0 --project ../JeevanSetu.Persistence
```

### Drop and Recreate Database

```bash
# WARNING: This deletes all data!
dotnet ef database drop --project ../JeevanSetu.Persistence

# Then recreate
dotnet ef database update --project ../JeevanSetu.Persistence
```

## Migration Best Practices

### 1. Always Review Generated SQL

```bash
dotnet ef migrations script --project ../JeevanSetu.Persistence > review.sql
```

Check for:
- Correct column types
- Proper constraints
- Expected indexes

### 2. Use Meaningful Migration Names

❌ Bad:
```bash
dotnet ef migrations add Update
```

✅ Good:
```bash
dotnet ef migrations add AddCitizenProfileFields
```

### 3. One Logical Change Per Migration

❌ Bad: Adding multiple unrelated columns/tables
✅ Good: Separate migrations for separate concerns

### 4. Data Migrations for Schema Changes

For column renames or type changes that require data transformation:

```csharp
// In migration Up() method
migrationBuilder.Sql(@"
    UPDATE Citizens 
    SET NewColumn = OldColumn 
    WHERE NewColumn IS NULL
");
```

### 5. Idempotent Migrations

Migrations should be safe to run multiple times:

```csharp
// Good - Check if already exists
migrationBuilder.CreateIndex(
    name: "IX_Citizens_JeevanId",
    table: "Citizens",
    column: "JeevanId",
    unique: true);
    
// Bad - Will fail if index already exists
```

### 6. Test Migrations

Before deploying to production:

```bash
# Create backup of dev database
# Drop database
dotnet ef database drop --force

# Apply migrations fresh
dotnet ef database update
```

## Common Issues

### Issue: "Unable to create migrations"
```
Error: "DbContext was not found"
```

**Solution**:
```bash
# Ensure you're in correct directory
cd src/JeevanSetu.Api

# Use absolute project path if needed
dotnet ef migrations add MigrationName --project C:\path\to\JeevanSetu.Persistence
```

### Issue: "No DbContext found"
```
Error: "Multiple DbContexts found"
```

**Solution**:
If multiple DbContexts exist (unlikely in Phase 1):
```bash
dotnet ef migrations add MigrationName --context ApplicationDbContext --project ../JeevanSetu.Persistence
```

### Issue: "Migration already exists"
```
Error: "Duplicate migration name"
```

**Solution**:
Use unique name:
```bash
dotnet ef migrations add AddCitizenFields_v2
```

### Issue: "Cannot connect to database"
```
Error: "Connection string invalid" or "Server not found"
```

**Solution**:
1. Check SQL Server is running
2. Verify connection string in appsettings.json
3. Test connection:
```bash
sqlcmd -S (localdb)\mssqllocaldb -Q "SELECT @@VERSION"
```

### Issue: "Migration applied successfully but database unchanged"
```
No tables created after database update
```

**Solution**:
1. Verify DbSet<T> exists in ApplicationDbContext
2. Check OnModelCreating() has entity configurations
3. Review migration code for SQL
4. Check database logs

## Migration Workflow for Teams

### Developer A - Makes Changes
```bash
# 1. Modify entity
# 2. Create migration
dotnet ef migrations add AddNewFeature

# 3. Commit migration files
git add src/JeevanSetu.Persistence/Migrations/
git commit -m "Add migration: AddNewFeature"

# 4. Push to repository
git push
```

### Developer B - Receives Changes
```bash
# 1. Pull changes
git pull

# 2. Apply migrations
dotnet ef database update

# 3. Continue development
```

### Merge Conflicts in Migrations

If two developers create migrations simultaneously:

**Option 1: Manual Merge** (Recommended)
```csharp
// ApplicationDbContext.cs - Snapshot should reference latest migration
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    // Your configurations
}
```

**Option 2: Recreate Migration**
```bash
# Remove conflicting migration
dotnet ef migrations remove --project ../JeevanSetu.Persistence

# Create new migration combining both changes
dotnet ef migrations add CombinedChanges

# Apply
dotnet ef database update
```

## Production Deployment

### Pre-Deployment Checklist
- [ ] All migrations created locally
- [ ] Migrations tested on fresh database
- [ ] SQL reviewed for performance issues
- [ ] Backup created of production database
- [ ] Deployment plan documented

### Safe Deployment Steps
```bash
# 1. Backup production database
# 2. Run migration on staging environment
dotnet ef database update --project ../JeevanSetu.Persistence

# 3. Run tests on staging
dotnet test

# 4. If successful, apply to production
# Use same command on production environment
```

### Rollback Plan
```bash
# If migration fails, revert to previous:
dotnet ef database update PreviousMigrationName

# Investigate issue
# Create new migration with fix
# Reapply
```

## Monitoring Migrations

### Check Applied Migrations
```sql
SELECT MigrationId, ProductVersion FROM __EFMigrationsHistory
ORDER BY MigrationId DESC
```

### Migration Statistics
```bash
# Count migrations
dotnet ef migrations list | wc -l

# Get latest migration name
dotnet ef migrations list | tail -1
```

## Advanced Topics

### Custom Seed Data

In migration Up() method:

```csharp
migrationBuilder.InsertData(
    table: "Citizens",
    columns: new[] { "Id", "JeevanId", "FirstName", "LastName" },
    values: new object[] { 
        Guid.NewGuid(), 
        "JEVN-test-001", 
        "Test", 
        "User" 
    });
```

### Index Management

```csharp
// Add index
migrationBuilder.CreateIndex(
    name: "IX_Citizens_Email",
    table: "Citizens",
    column: "EmailAddress");

// Drop index
migrationBuilder.DropIndex(
    name: "IX_Citizens_Email",
    table: "Citizens");
```

### Constraint Management

```csharp
// Add foreign key
migrationBuilder.AddForeignKey(
    name: "FK_Addresses_Citizens",
    table: "CitizenAddresses",
    column: "CitizenId",
    principalTable: "Citizens",
    principalColumn: "Id");

// Drop constraint
migrationBuilder.DropForeignKey(
    name: "FK_Addresses_Citizens",
    table: "CitizenAddresses");
```

## Resources

- [EF Core Migrations Documentation](https://docs.microsoft.com/ef/core/managing-schemas/migrations/)
- [SQL Server Connection Strings](https://www.connectionstrings.com/sql-server/)
- [Database First vs Code First](https://docs.microsoft.com/ef/core/managing-schemas/)

## Support

For migration issues:
1. Check ARCHITECTURE.md for data model overview
2. Review existing migrations in `Migrations/` folder
3. Check SQL Server error logs
4. Consult README.md troubleshooting section

---

**Last Updated**: $(date)
