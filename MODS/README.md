# MODS - Engine Management System

ASP.NET Core 8.0 web application for automotive/engine management, oil sample tracking, and test records.

## ⚠️ CRITICAL SECURITY UPDATE - November 2025

**This application has been upgraded to .NET 8.0 LTS with critical security improvements.**

### Required Setup Steps

1. **Configure Database Connection (REQUIRED)**
   - Connection string has been removed from source control for security
   - See [SECURITY_SETUP.md](../SECURITY_SETUP.md) for detailed instructions
   - **You must configure user secrets before running the application**

2. **Install .NET 8.0 SDK**
   - Download from: https://dotnet.microsoft.com/download/dotnet/8.0
   - Verify: `dotnet --version` (should show 8.0.x)

## Technology Stack

- **Framework**: ASP.NET Core 8.0 with Razor Pages
- **Database**: Entity Framework Core 8.0 with Proxies
- **Frontend**: React, JavaScript, Moment.js (timezone support)
- **Logging**: Serilog (Console + File)
- **Data Processing**: ExcelDataReader, PDFsharp
- **Utilities**: System.Linq.Dynamic.Core, custom libraries

## Features

This application manages:
- Engine configurations and specifications
- Oil sample data collection and analysis
- Engine test records and alarm checking
- Component management: boost, cam, coolant, head, injection, pistons
- Excel import/export functionality
- PDF report generation

## Project Structure

```
MODS/
├── Pages/                    # Razor Pages
│   └── Services/            # Service pages including oil sample data
├── wwwroot/                 # Static files
│   ├── css/                # Stylesheets
│   ├── js/                 # JavaScript files and React components
│   └── pdf/                # Generated PDF outputs
├── FormsTablesLib/         # Custom forms and tables library (referenced project)
├── UtilitiesExtensionsLib/ # Utility and extension methods (referenced project)
└── MODS.csproj            # Project file
```

## Prerequisites

✅ **Required**: You need to install the .NET 8.0 SDK to build and run this project.

### Install .NET 8.0 SDK

1. Download from: https://dotnet.microsoft.com/download/dotnet/8.0
2. Install the SDK (not just the runtime)
3. Verify installation: `dotnet --version`

### Configure User Secrets (CRITICAL)

Before running the application, configure the database connection string:

```powershell
cd MODS
dotnet user-secrets set "ConnectionStrings:TestEngContext" "your-connection-string-here"
```

See [SECURITY_SETUP.md](../SECURITY_SETUP.md) for complete instructions.

## Getting Started

### 1. Configure Secrets (First Time Setup)
```powershell
# Navigate to project directory
cd MODS

# Initialize user secrets
dotnet user-secrets init

# Set connection string (replace with your actual connection)
dotnet user-secrets set "ConnectionStrings:TestEngContext" "your-connection-string"
```

### 2. Restore Dependencies
```powershell
dotnet restore
```

## Development

### Using VS Code Tasks

This workspace includes preconfigured tasks:
- **Build** (`Ctrl+Shift+B`): Compile the project
- **Restore**: Restore NuGet packages
- **Watch**: Run with file watching for automatic reload
- **Publish**: Create production build

### Debugging

Press `F5` to start debugging with the `.NET Core Launch (web)` configuration.

## Configuration Notes

- **User Secrets**: Used for development credentials (never committed)
- **Environment Variables**: Recommended for production deployment
- **Azure Key Vault**: Supported for cloud deployments
- Database connection string configured via hierarchical configuration system
- Static content updates require server restart unless using the watch task
- Health checks monitor database connectivity at `/health`

Logs include:
- HTTP request/response details
- Database queries (in Development mode)
- Exception stack traces
- Custom application events

Application logs are written to:
- **Console**: Real-time output during development
- **Files**: `Logs/mods-YYYYMMDD.log` (30-day retention)

## Health Check

Once running, verify the application health:
- Navigate to: `http://localhost:5000/health`
- Should return status 200 OK with database connectivity check

## Development

### Using VS Code Tasks

This workspace includes preconfigured tasks:
## Dependencies

### NuGet Packages
- ExcelDataReader 3.7.0
- PDFsharp 6.1.1
- React.Core 5.2.12
- Microsoft.EntityFrameworkCore.SqlServer 8.0.10
- Microsoft.EntityFrameworkCore.Proxies 8.0.10
- System.Linq.Dynamic.Core 1.4.7
- Serilog.AspNetCore 8.0.3

### Referenced Projects
- FormsTablesLib
## Notes

- **✅ Upgraded to .NET 8.0 LTS** (supported until November 2026)
- **🔒 Security hardened** with user secrets and Serilog logging
- **📊 Health monitoring** enabled at `/health` endpoint
- Database files (`*.db`) are excluded from publishing
- All sensitive configuration moved to user secrets or environment variables

## Migration Notes (November 2025)

This project has been upgraded from .NET Core 2.2 to .NET 8.0. Key changes:

1. **Breaking Changes**:
   - `Startup.ConfigureServices` updated for .NET 8 compatibility
   - `Program.cs` modernized with minimal hosting model
   - Connection strings must be in user secrets or environment variables
   
2. **New Features**:
   - Structured logging with Serilog
   - Health checks for monitoring
   - Improved error handling utilities
   - User secrets support for development

3. **Required Actions**:
   - Configure connection string before first run
   - Review and test all functionality
   - Update deployment pipelines for .NET 8

## Security Best Practices

- ✅ Never commit connection strings or secrets to source control
- ✅ Use user secrets for local development
- ✅ Use environment variables or Azure Key Vault for production
- ✅ Review `Logs/` folder regularly for security events
- ✅ Keep all NuGet packages updated
- ✅ Rotate database passwords if previously exposed
## Dependencies

### NuGet Packages
- ExcelDataReader 3.6.0
- PDFsharp 1.50.5147
- React.Core 5.0.0
- Microsoft.EntityFrameworkCore.Proxies 2.2.6
- System.Linq.Dynamic.Core 1.0.19

### Referenced Projects
- FormsTablesLib
- UtilitiesExtensionsLib

## Notes

- This project targets .NET Core 2.2, which is out of support. Consider upgrading to a supported version.
- Some folders and files are excluded from the build (see `.csproj` for details)
