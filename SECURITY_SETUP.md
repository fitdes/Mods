# Security Configuration Setup

## CRITICAL: Database Connection String Configuration

The database connection string has been removed from `appsettings.json` for security reasons.

### Option 1: User Secrets (Recommended for Development)

1. Right-click the MODS project in Visual Studio
2. Select "Manage User Secrets"
3. Add the following JSON:

```json
{
  "ConnectionStrings": {
    "TestEngContext": "data source=10.147.131.117\\TestEng,1433;initial catalog=TestEng;persist security info=True;user id=TestEng;password=iU6M4llf4yYGUFZS7a89;MultipleActiveResultSets=True;"
  }
}
```

**OR** via command line:
```powershell
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:TestEngContext" "data source=10.147.131.117\\TestEng,1433;initial catalog=TestEng;persist security info=True;user id=TestEng;password=iU6M4llf4yYGUFZS7a89;MultipleActiveResultSets=True;"
```

### Option 2: Environment Variables (Recommended for Production)

Set the environment variable:

**Windows (PowerShell):**
```powershell
$env:ConnectionStrings__TestEngContext = "data source=10.147.131.117\\TestEng,1433;initial catalog=TestEng;persist security info=True;user id=TestEng;password=iU6M4llf4yYGUFZS7a89;MultipleActiveResultSets=True;"
```

**Windows (Command Prompt):**
```cmd
setx ConnectionStrings__TestEngContext "data source=10.147.131.117\\TestEng,1433;initial catalog=TestEng;persist security info=True;user id=TestEng;password=iU6M4llf4yYGUFZS7a89;MultipleActiveResultSets=True;"
```

**Linux/macOS:**
```bash
export ConnectionStrings__TestEngContext="data source=10.147.131.117\\TestEng,1433;initial catalog=TestEng;persist security info=True;user id=TestEng;password=iU6M4llf4yYGUFZS7a89;MultipleActiveResultSets=True;"
```

### Option 3: Azure Key Vault (Recommended for Cloud Deployment)

1. Install package:
```powershell
dotnet add package Azure.Extensions.AspNetCore.Configuration.Secrets
dotnet add package Azure.Identity
```

2. Update Program.cs to add Key Vault:
```csharp
.ConfigureAppConfiguration((context, config) =>
{
    if (context.HostingEnvironment.IsProduction())
    {
        var builtConfig = config.Build();
        var keyVaultUrl = builtConfig["KeyVault:Url"];
        
        config.AddAzureKeyVault(
            new Uri(keyVaultUrl),
            new DefaultAzureCredential());
    }
})
```

## Next Steps

1. **Immediately** configure the connection string using one of the above methods
2. **Never** commit `appsettings.Development.json` with real credentials
3. **Review** all team members have proper secret management setup
4. **Rotate** the database password if this file was previously committed to version control

## Verification

Test the application starts correctly:
```powershell
dotnet run
```

Check logs in `Logs/` folder for any configuration errors.
