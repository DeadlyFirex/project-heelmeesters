#!/usr/bin/env bash
set -euo pipefail
# Global settings
PROJECT_NAME="project-heelmeesters"
PROJECT_CSPROJ="project_heelmeesters.Server.csproj"
DOCKER_PROJECT_NAME="app"
SOLUTION_FILE="project_heelmeesters.sln"
DATABASE_FILE_PATTERN="*.db*"
CONTEXTS_DIR="Database/Contexts"
MIGRATION_DIR="Migrations/"
DATABASE_DIR="Output"
# Downstream settings
DOWNSTREAM_CONTEXTS_DIR="Downstream/Database/Contexts"
DOWNSTREAM_DATABASE_DIR="Downstream/Output"
DOWNSTREAM_PROJECT_CSPROJ="Downstream/project_heelmeesters.Downstream.csproj"
DOWNSTREAM_MIGRATION_DIR="Downstream/Migrations/"


if [[ "$(basename "$PWD")" != "$PROJECT_NAME" && "$(basename "$PWD")" != "$DOCKER_PROJECT_NAME" ]]; then
  echo "Error: this script must be run from the project root '$PROJECT_NAME' or from the Docker project directory '$DOCKER_PROJECT_NAME'."
  echo "Current directory is: '$(basename "$PWD")'"
  exit 1
fi

if [[ ! -f "$SOLUTION_FILE" ]]; then
  echo "Error: solution file '$SOLUTION_FILE' not found in the current directory."
  exit 1
fi

if [[ ! -d "$CONTEXTS_DIR" || ! -d "$DOWNSTREAM_CONTEXTS_DIR" ]]; then
  echo "Error: contexts directory '$CONTEXTS_DIR' or '$DOWNSTREAM_CONTEXTS_DIR' not found."
  exit 1
fi

SKIP_DB=false
for arg in "$@"; do
  if [[ "$arg" == "--skip-db" ]]; then
    SKIP_DB=true
    break
  fi
done

if [[ "$SKIP_DB" == false ]]; then
  echo "Deleting existing database files matching '${DATABASE_FILE_PATTERN}'"
  rm -f "${DATABASE_DIR}/${DATABASE_FILE_PATTERN}"
  rm -f "${DOWNSTREAM_DATABASE_DIR}/${DATABASE_FILE_PATTERN}"
else
  echo "Skipping deletion of database file due to --skip-db flag."
fi

echo "Scanning for DbContext files in '$CONTEXTS_DIR'..."

mapfile -t context_files < <(find "$CONTEXTS_DIR" -maxdepth 1 -type f -name '*DbContext.cs' -print | sort)
mapfile -t downstream_context_files < <(find "$DOWNSTREAM_CONTEXTS_DIR" -maxdepth 1 -type f -name '*DbContext.cs' -print | sort)

if [[ ${#context_files[@]} -eq 0 || ${#downstream_context_files[@]} -eq 0 ]]; then
  echo "Error: no '*DbContext.cs' files found in '$CONTEXTS_DIR' or '$DOWNSTREAM_CONTEXTS_DIR'."
  exit 1
fi

echo "Removing existing Migrations directories..."
rm -rf $MIGRATION_DIR >/dev/null 2>&1
rm -rf $DOWNSTREAM_MIGRATION_DIR >/dev/null 2>&1

contexts=()
for file in "${context_files[@]}"; do
  filename="$(basename "$file")"
  ctx="${filename%.cs}"
  contexts+=("$ctx")
done

downstream_contexts=()
for file in "${downstream_context_files[@]}"; do
  filename="$(basename "$file")"
  ctx="${filename%.cs}"
  downstream_contexts+=("$ctx")
done

echo "Found contexts:"
for ctx in "${contexts[@]}"; do
  echo "Server  - $ctx"
done
for ctx in "${downstream_contexts[@]}"; do
  echo "Downstream  - $ctx"
done
echo

for ctx in "${contexts[@]}"; do
  echo "Creating migration for context: $ctx"
  EF_Migration_Type="SQLite" dotnet ef migrations add Default --context "$ctx" --project "$PROJECT_CSPROJ" \
    --startup-project "$PROJECT_CSPROJ" --output-dir "$MIGRATION_DIR" --verbose
  echo
done

for dctx in "${downstream_contexts[@]}"; do
  echo "Creating migration for context: $ctx"
  EF_Migration_Type="SQLite" dotnet ef migrations add Default --context "$dctx" --project "$DOWNSTREAM_PROJECT_CSPROJ" \
    --startup-project "$DOWNSTREAM_PROJECT_CSPROJ" --output-dir "$MIGRATION_DIR" --verbose
  echo
done

echo "All migrations completed."