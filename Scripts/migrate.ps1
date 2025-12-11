#!/usr/bin/env pwsh
$ErrorActionPreference = 'Stop'

# --- Sanity checks: project root ---
$ProjectName  = 'project-heelmeesters'
$DockerProjectName = 'src'
$SolutionFile = 'project_heelmeesters.sln'
$ContextsDir  = 'Database/Contexts'

$CurrentDirName = Split-Path -Leaf (Get-Location)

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

# --- Clean up existing Migrations directory ---
Write-Host "Removing existing 'Migrations' directory if it exists..."
if (Test-Path 'Migrations') { Remove-Item 'Migrations' -Recurse -Force }

# --- Discover DbContexts dynamically ---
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

# --- Generate migrations for each context ---
foreach ($ctx in $Contexts) {
    Write-Host "Creating migration for context: $ctx"
    dotnet ef migrations add Default --context $ctx
    Write-Host
}

Write-Host "All migrations completed."
