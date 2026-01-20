#!/usr/bin/env pwsh
$ErrorActionPreference = 'Stop'
$ProjectName       = 'project-heelmeesters'
$ProjectCsProj     = 'project_heelmeesters.Server.csproj'
$DockerProjectName = 'app'
$SolutionFile      = 'project_heelmeesters.sln'
$ContextsDir       = 'Database/Contexts'
$MigrationDir      = 'Migrations/'
$DatabaseDir       = 'Output'
$DatabasePattern   = '*.db*'
$CurrentDirName = Split-Path -Leaf (Get-Location)
$env:EF_Migration_Type="SQLite"

if ($CurrentDirName -ne $ProjectName -and $CurrentDirName -ne $DockerProjectName) {
    Write-Error "This script must be run from the project root '$ProjectName' or '$DockerProjectName'.
Current directory is '$CurrentDirName'."
}

if (-not (Test-Path $SolutionFile)) {
    Write-Error "Solution file '$SolutionFile' not found in the current directory."
}

if (-not (Test-Path $ContextsDir)) {
    Write-Error "Contexts directory '$ContextsDir' not found."
}

$SkipDb = $false
if ($args -contains '--skip-db') {
    $SkipDb = $true
}

if (-not $SkipDb) {
    Write-Host "Deleting existing database files matching '$DatabasePattern' in '$DatabaseDir'..."
    if (Test-Path $DatabaseDir) {
        Get-ChildItem -Path $DatabaseDir -Filter $DatabasePattern -File -ErrorAction SilentlyContinue |
                Remove-Item -Force -ErrorAction SilentlyContinue
    }
} else {
    Write-Host "Skipping deletion of database files due to --skip-db flag."
}

Write-Host "Removing existing 'Migrations' directory if it exists..."
if (Test-Path 'Migrations') { Remove-Item 'Migrations' -Recurse -Force }

Write-Host "Scanning for DbContext files in '$ContextsDir'..."

$ContextFiles = Get-ChildItem `
    -Path $ContextsDir `
    -Filter '*DbContext.cs' `
    -File `
    | Sort-Object Name

if ($ContextFiles.Count -eq 0) {
    Write-Error "No '*DbContext.cs' files found in '$ContextsDir'."
}

$Contexts = foreach ($file in $ContextFiles) {
    [System.IO.Path]::GetFileNameWithoutExtension($file.Name)
}

Write-Host "Found contexts:"
$Contexts | ForEach-Object { Write-Host "  - $_" }
Write-Host

foreach ($ctx in $Contexts) {
    Write-Host "Creating migration for context: $ctx"
    dotnet ef migrations add Default --context $ctx --project $ProjectCsProj --startup-project $ProjectCsProj --output-dir $MigrationDir --verbose
    Write-Host
}

Write-Host "All migrations completed."
