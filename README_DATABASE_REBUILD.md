# Database Rebuild Instructions

## Overview
The original TestEng database no longer exists. This guide explains how to rebuild the database schema from the Entity Framework DbContext.

## Current Situation
- **DbContext**: `MODS/Utils/TestEngDb/TestEngContext.cs` (3,445 lines)
- **Approach**: Database-First (no EF migrations)
- **Database**: SQL Server database named `TestEng`
- **Connection**: 10.147.131.117\TestEng,1433

## Rebuild Options

### Option 1: Use EF Core to Generate SQL Schema (Recommended)

**Prerequisites**:
1. Fix compilation errors in the project (IHostingEnvironment ambiguous references)
2. Install EF Core tools: `dotnet tool install --global dotnet-ef`

**Steps**:
```powershell
# Navigate to MODS project
cd "c:\Users\fitde\OneDrive\Documents\VS Code\Mods\MODS"

# Create a temporary migration
dotnet ef migrations add InitialCreate --context TestEngContext

# Generate SQL script from migration
dotnet ef migrations script --output ..\CreateDatabase.sql --idempotent

# Remove migration files (optional)
Remove-Item -Recurse Migrations
```

### Option 2: Extract Schema from Existing Database Backup

If you have a backup (.bak file) of the original database:

```powershell
# Restore from backup using SQL Server Management Studio or:
sqlcmd -S 10.147.131.117\TestEng,1433 -U TestEng -P iU6M4llf4yYGUFZS7a89 -Q "RESTORE DATABASE TestEng FROM DISK='C:\path\to\backup.bak' WITH REPLACE"
```

### Option 3: Script from Another SQL Server Instance

If the database exists on another server:

**Using SQL Server Management Studio (SSMS)**:
1. Right-click database → Tasks → Generate Scripts
2. Select all objects
3. Advanced → Types of data to script → Schema only
4. Save as `CreateDatabase.sql`

**Using PowerShell**:
```powershell
# Install SqlServer module if needed
Install-Module -Name SqlServer -Scope CurrentUser

# Script out the database
$serverInstance = "source-server\instance"
$databaseName = "TestEng"
$outputFile = ".\CreateDatabase.sql"

Import-Module SqlServer
$db = Get-SqlDatabase -ServerInstance $serverInstance -Name $databaseName
$scripter = New-Object Microsoft.SqlServer.Management.Smo.Scripter($db.Parent)
$scripter.Options.ScriptDrops = $false
$scripter.Options.IncludeHeaders = $true
$scripter.Options.ToFileOnly = $true
$scripter.Options.Filename = $outputFile
$scripter.EnumScript($db.Tables)
```

### Option 4: Manual Schema Creation from DbContext

The DbContext file contains the complete schema definition. A SQL generation utility needs to be created.

## After Getting the SQL Script

Once you have `CreateDatabase.sql`:

```powershell
# Run the database creation script
.\CreateDatabaseOnServer.ps1
```

This will:
1. Create an empty TestEng database
2. Execute the schema script
3. Set up all tables, relationships, and indexes

## Configure Connection String

```powershell
dotnet user-secrets set "ConnectionStrings:TestEngContext" "data source=10.147.131.117\TestEng,1433;initial catalog=TestEng;persist security info=True;user id=TestEng;password=iU6M4llf4yYGUFZS7a89;MultipleActiveResultSets=True;TrustServerCertificate=True;"
```

## Files Created

- `GenerateDatabaseSchema.ps1` - PowerShell script to generate schema from EF Core
- `CreateDatabaseOnServer.ps1` - PowerShell script to create database on SQL Server
- `CreateDatabase.sql` - SQL schema script (generated)

## Database Schema Overview

The TestEng database contains 90+ tables organized into domains:

- **Engine Management**: Eng, EngType, EngHealth
- **Components**: Cam, Head, Inj, Piston, Turbo (Type/Instance/Config pattern)
- **Test Records**: TestRecord, LiveData, AveData
- **Oil Analysis**: OilSample, OilSampleElements, OilMeas
- **Fuel Management**: FuelType, Tank, TankType
- **Test Cell Infrastructure**: Dyno, LocationType, Channels, PID
- **Change Tracking**: CellChangelog, CellChangelogV3
- **User Management**: Employees, EmployeeAccessLevel, EmployeePasswordResets
- **Projects**: Project, WorkType, Services

See DATABASE_STRUCTURE.md for complete documentation.

## Next Steps

1. Choose one of the rebuild options above
2. Generate `CreateDatabase.sql`
3. Run `CreateDatabaseOnServer.ps1`
4. Configure connection string
5. Test the application: `dotnet run --project MODS`

## Troubleshooting

**Build errors preventing EF Core tools**:
- Fix IHostingEnvironment ambiguous references (use `Microsoft.AspNetCore.Hosting.IHostingEnvironment`)
- Fix missing namespace for Microsoft.AspNetCore.Rewrite.Internal

**Can't connect to SQL Server**:
- Verify server is accessible: `Test-NetConnection 10.147.131.117 -Port 1433`
- Check credentials
- Ensure SQL Server allows remote connections

**Generated SQL fails**:
- Check SQL Server version compatibility
- Review error messages for missing dependencies
- Ensure adequate permissions to create database

## Contact

For questions about the original database structure, refer to DATABASE_STRUCTURE.md or check version control history.
