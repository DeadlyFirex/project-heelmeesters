#!/usr/bin/env bash
set -euo pipefail

# --- Sanity checks: project root ---
PROJECT_NAME="project-heelmeesters"
DOCKER_PROJECT_NAME="src"
SOLUTION_FILE="project_heelmeesters.sln"
CONTEXTS_DIR="Database/Contexts"

if [[ "$(basename "$PWD")" != "$PROJECT_NAME" && "$(basename "$PWD")" != "$DOCKER_PROJECT_NAME" ]]; then
  echo "Error: this script must be run from the project root \`$PROJECT_NAME\` or from the Docker project directory \`$DOCKER_PROJECT_NAME\`."
  echo "Current directory is: '$(basename "$PWD")'"
  exit 1
fi

if [[ ! -f "$SOLUTION_FILE" ]]; then
  echo "Error: solution file '$SOLUTION_FILE' not found in the current directory."
  exit 1
fi

if [[ ! -d "$CONTEXTS_DIR" ]]; then
  echo "Error: contexts directory '$CONTEXTS_DIR' not found."
  exit 1
fi

# --- Discover DbContexts dynamically ---
echo "Scanning for DbContext files in '$CONTEXTS_DIR'..."

# Find files ending with DbContext.cs (top-level only)
mapfile -t context_files < <(find "$CONTEXTS_DIR" -maxdepth 1 -type f -name '*DbContext.cs' -print | sort)

if [[ ${#context_files[@]} -eq 0 ]]; then
  echo "Error: no '*DbContext.cs' files found in '$CONTEXTS_DIR'."
  exit 1
fi

# --- Clean existing Migrations directories ---
echo "Removing existing Migrations directories..."
rm -rf Migrations >/dev/null 2>&1

contexts=()
for file in "${context_files[@]}"; do
  filename="$(basename "$file")"      # e.g. AppointmentsDbContext.cs
  ctx="${filename%.cs}"               # strip .cs -> AppointmentsDbContext
  contexts+=("$ctx")
done

echo "Found contexts:"
for ctx in "${contexts[@]}"; do
  echo "  - $ctx"
done
echo

# --- Generate migrations for each context ---
for ctx in "${contexts[@]}"; do
  echo "Creating migration for context: $ctx"
  dotnet ef migrations add Default --context "$ctx"
  echo
done

echo "All migrations completed."
