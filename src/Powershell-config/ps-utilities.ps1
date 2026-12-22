# ==========================================
# SQL SERVER - CHECK SA PASSWORD
# ==========================================
# Finds the running SQL Server 2022 container and reads
# the SA password from its configured environment variables.
#
# Run this script from PowerShell:
#   .\get-sqlserver-sa-password.ps1
#
# The password is sensitive. Do not share the console output.

# Command 1: Find the running SQL Server container.
$containerId = docker ps --filter "ancestor=mcr.microsoft.com/mssql/server:2022-latest" --format "{{.ID}}" |
    Select-Object -First 1

if (-not $containerId) {
    throw "No running container found for mcr.microsoft.com/mssql/server:2022-latest."
}

Write-Host "SQL Server container: $containerId"

# Command 2: Read the SA password from the container environment.
docker inspect $containerId --format '{{range .Config.Env}}{{println .}}{{end}}' |
    Select-String 'MSSQL_SA_PASSWORD|SA_PASSWORD'
