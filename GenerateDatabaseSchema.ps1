# PowerShell Script to Generate Database Schema from EF Core DbContext
# This script creates SQL scripts to recreate the TestEng database

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Database Schema Generation Script" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""

# Check if EF Core tools are installed
Write-Host "Checking for EF Core tools..." -ForegroundColor Yellow
$efToolCheck = dotnet tool list -g | Select-String "dotnet-ef"

if (-not $efToolCheck) {
    Write-Host "EF Core tools not found. Installing..." -ForegroundColor Yellow
    dotnet tool install --global dotnet-ef
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Failed to install EF Core tools" -ForegroundColor Red
        exit 1
    }
    Write-Host "EF Core tools installed successfully" -ForegroundColor Green
} else {
    Write-Host "EF Core tools already installed" -ForegroundColor Green
}

Write-Host ""
Write-Host "Generating SQL schema script..." -ForegroundColor Yellow

# Navigate to MODS project directory
Set-Location "c:\Users\fitde\OneDrive\Documents\VS Code\Mods\MODS"

# Generate migration (temporary - we'll use it to generate SQL)
Write-Host "Creating initial migration..." -ForegroundColor Yellow
dotnet ef migrations add InitialCreate --context TestEngContext --output-dir Migrations --force

if ($LASTEXITCODE -eq 0) {
    Write-Host "Migration created successfully" -ForegroundColor Green
    
    # Generate SQL script from migration
    Write-Host ""
    Write-Host "Generating SQL script..." -ForegroundColor Yellow
    $sqlScriptPath = "..\CreateDatabase.sql"
    dotnet ef migrations script --context TestEngContext --output $sqlScriptPath --idempotent
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "SQL script generated successfully: $sqlScriptPath" -ForegroundColor Green
        
        # Optionally remove the migration folder if you don't need it
        $removeMigration = Read-Host "Do you want to remove the migration files? (y/n)"
        if ($removeMigration -eq 'y') {
            Remove-Item -Recurse -Force "Migrations"
            Write-Host "Migration files removed" -ForegroundColor Green
        }
    } else {
        Write-Host "Failed to generate SQL script" -ForegroundColor Red
        exit 1
    }
} else {
    Write-Host "Failed to create migration" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Schema generation complete!" -ForegroundColor Green
Write-Host "SQL script location: $(Resolve-Path $sqlScriptPath)" -ForegroundColor Cyan
Write-Host ""
Write-Host "To create the database:" -ForegroundColor Yellow
Write-Host "1. Create an empty database named 'TestEng' on your SQL Server" -ForegroundColor White
Write-Host "2. Run the generated SQL script against that database" -ForegroundColor White
Write-Host "==================================" -ForegroundColor Cyan
