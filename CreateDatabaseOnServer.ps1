# PowerShell Script to Create TestEng Database on SQL Server
# This script will create the database and execute the schema

param(
    [string]$ServerInstance = "10.147.131.117\TestEng,1433",
    [string]$DatabaseName = "TestEng",
    [string]$Username = "TestEng",
    [string]$Password = "iU6M4llf4yYGUFZS7a89",
    [string]$SchemaScriptPath = ".\CreateDatabase.sql"
)

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "TestEng Database Creation Script" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# Connection string for master database
$masterConnectionString = "Server=$ServerInstance;Database=master;User Id=$Username;Password=$Password;TrustServerCertificate=True;"
$dbConnectionString = "Server=$ServerInstance;Database=$DatabaseName;User Id=$Username;Password=$Password;TrustServerCertificate=True;"

Write-Host "Server: $ServerInstance" -ForegroundColor Yellow
Write-Host "Database: $DatabaseName" -ForegroundColor Yellow
Write-Host ""

# Function to execute SQL command
function Execute-SqlCommand {
    param(
        [string]$ConnectionString,
        [string]$Query
    )
    
    try {
        $connection = New-Object System.Data.SqlClient.SqlConnection($ConnectionString)
        $connection.Open()
        
        $command = $connection.CreateCommand()
        $command.CommandText = $Query
        $command.CommandTimeout = 300  # 5 minutes timeout
        
        $result = $command.ExecuteNonQuery()
        
        $connection.Close()
        return $true
    }
    catch {
        Write-Host "SQL Error: $_" -ForegroundColor Red
        if ($connection.State -eq 'Open') {
            $connection.Close()
        }
        return $false
    }
}

# Step 1: Check if database exists and drop it
Write-Host "Step 1: Checking if database exists..." -ForegroundColor Yellow

$checkDbQuery = @"
IF EXISTS (SELECT name FROM sys.databases WHERE name = '$DatabaseName')
BEGIN
    ALTER DATABASE [$DatabaseName] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [$DatabaseName];
    PRINT 'Database dropped successfully';
END
"@

if (Execute-SqlCommand -ConnectionString $masterConnectionString -Query $checkDbQuery) {
    Write-Host "✓ Database check complete" -ForegroundColor Green
} else {
    Write-Host "✗ Failed to check/drop database" -ForegroundColor Red
    exit 1
}

# Step 2: Create the database
Write-Host ""
Write-Host "Step 2: Creating database..." -ForegroundColor Yellow

$createDbQuery = @"
CREATE DATABASE [$DatabaseName]
ON PRIMARY 
(
    NAME = N'${DatabaseName}',
    FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.TESTENG\MSSQL\DATA\${DatabaseName}.mdf',
    SIZE = 100MB,
    MAXSIZE = UNLIMITED,
    FILEGROWTH = 10MB
)
LOG ON 
(
    NAME = N'${DatabaseName}_log',
    FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.TESTENG\MSSQL\DATA\${DatabaseName}_log.ldf',
    SIZE = 50MB,
    MAXSIZE = 2GB,
    FILEGROWTH = 10MB
);
"@

if (Execute-SqlCommand -ConnectionString $masterConnectionString -Query $createDbQuery) {
    Write-Host "✓ Database created successfully" -ForegroundColor Green
} else {
    Write-Host "✗ Failed to create database" -ForegroundColor Red
    exit 1
}

# Step 3: Execute schema script if it exists
Write-Host ""
if (Test-Path $SchemaScriptPath) {
    Write-Host "Step 3: Executing schema script..." -ForegroundColor Yellow
    Write-Host "Reading script from: $SchemaScriptPath" -ForegroundColor Gray
    
    $schemaScript = Get-Content $SchemaScriptPath -Raw
    
    # Split by GO statements and execute each batch
    $batches = $schemaScript -split '\r?\nGO\r?\n'
    $batchCount = $batches.Count
    $currentBatch = 0
    
    foreach ($batch in $batches) {
        $currentBatch++
        if ($batch.Trim().Length -gt 0) {
            Write-Host "  Executing batch $currentBatch of $batchCount..." -ForegroundColor Gray
            
            if (-not (Execute-SqlCommand -ConnectionString $dbConnectionString -Query $batch)) {
                Write-Host "✗ Failed to execute batch $currentBatch" -ForegroundColor Red
                Write-Host "Batch content (first 200 chars): $($batch.Substring(0, [Math]::Min(200, $batch.Length)))" -ForegroundColor Gray
                exit 1
            }
        }
    }
    
    Write-Host "✓ Schema script executed successfully" -ForegroundColor Green
} else {
    Write-Host "Step 3: Schema script not found at: $SchemaScriptPath" -ForegroundColor Yellow
    Write-Host "Skipping schema creation. You'll need to run the schema script manually." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Run one of these commands first to generate the schema:" -ForegroundColor White
    Write-Host "  Option 1: .\GenerateDatabaseSchema.ps1" -ForegroundColor Cyan
    Write-Host "  Option 2: dotnet run --project MODS GenerateSchemaFromContext.cs" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "Database creation complete!" -ForegroundColor Green
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Database: $DatabaseName" -ForegroundColor White
Write-Host "Server: $ServerInstance" -ForegroundColor White
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "1. Update connection string in user secrets" -ForegroundColor White
Write-Host "2. Run: dotnet user-secrets set 'ConnectionStrings:TestEngContext' '<connection-string>'" -ForegroundColor Cyan
Write-Host "3. Test the application: dotnet run --project MODS" -ForegroundColor Cyan
Write-Host ""
