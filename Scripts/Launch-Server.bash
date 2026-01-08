#!/usr/bin/env bash
set -euo pipefail
SERVER_DLL="project_heelmeesters.Server.dll"

# Migrations \& database update
echo "Creating migrations and updating the database..."
Scripts/Create-Migrations.bash
# cd publish/
echo "Launching the Heelmeesters server..."
dotnet run --launch-profile "backend"
