<div align="center">

<img src="logo.png" alt="15EC logo" width="240" />

# Project Heelmeesters

Main repository for the P6 `project-heelmeesters` group project.

[GitHub](https://https://github.com/DeadlyFirex/project-heelmeesters/)

</div>

## Overview
Project Heelmeesters is a full-stack web application built by the H group to demonstrate a modern SPA + API architecture. 
The repository contains an ASP\.NET Core (\.NET 10) back\-end implemented in C\#, 
and a Vue\.js front\-end using TypeScript and JavaScript. 
The app exposes a RESTful API for data operations, serves a client single\-page application, 
and is set up for local development and containerized deployment with Docker\. 
CI/CD is handled via GitHub Actions to automate builds and releases.

## Installation
### Manual
1. Download the [latest source archive](https://github.com/DeadlyFirex/project-heelmeesters/archive/refs/heads/main.zip).
2. Unpack the `.zip` in any folder
### Via Git
1. Ensure you have [Git](https://git-scm.com/tools/command-line) installed.
> Note: SSH keys are required for clone access, \
> See the [GitHub Docs](https://docs.github.com/en/authentication/connecting-to-github-with-ssh) for more information.
2. Clone the repository:
   ```bash
   $ ~ git clone git@github.com:DeadlyFirex/project-heelmeesters.git
   ```

---

## Building
#### .NET SDK
> Ensure [.NET10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) is installed on your system \
> Ensure [NodeJS](https://nodejs.org/en/download/) (with `npm`) is installed on your system
1. Navigate to the repository root
2. Install NuGet packages:
```bash
   $ ~ dotnet restore project_heelmeesters.sln --force
```
3. Build the solution:
```bash
   $ ~ dotnet build project_heelmeesters.sln --configuration Release
```
4. Optionally, manually build VueJS:
```bash
   $ ~ cd Client/
   $ ~ npm ci
   $ ~ npm run build
```

---

## Running
### Locally
> Ensure you've completed the [Development](#development) steps below.
1. Run the project from your IDE of choice, or:
```bash
   $ ~ dotnet run --launch-profile "http"
```
> Front-end will be available at `http://localhost:55050`,
> and the back-end API will be available at `http://localhost:8080`,
> adjust configuration in `Properties/launchSettings.json` as needed.

The `SpaProxy` will automatically forward requests to the back-end API.
### Docker
> Ensure [Docker](https://www.docker.com/get-started/) & [Docker Compose](https://www.docker.com/get-started/) is installed on your system.

The repository contains multiple `Dockerfile` and `docker-compose.yml` files. Each with relevant file extensions wich represent the environment the file should be used for.
>The `Development` environment can be run on any computer. The `Production environment` is only meant to be used on the server, due to DNS configuration only present on said server.

#### Setup
Apply the following steps to set up the docker environment:

1. Build the Docker image:
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml build --with-dependencies --no-cache
```
> Due to a Windows Docker bug, you may need to run the `npm run build` command
2. Build the VueJS front-end
```bash
   $ ~ cd Client/
   $ ~ npm ci
   $ ~ npm run build
```
3. Run the Docker containers
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml up --detach
```
> By default, this will detach the containers from your terminal, \
> To run in the foreground, remove the `--detach` argument.
3. Access the logs (optional)
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml logs -f
```
4. Access the front-end at `http://localhost:80` by default.
5. Stopping the containers
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml down --volumes --remove-orphans
```
> Remove the `--volumes` argument to keep the database data intact.
6. Removing all images (optional)
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml rm --all --force --volumes
```
7. Clear absolutely all Docker data (optional)
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml rm --force --stop --volumes ; 
   docker rmi project-heelmeesters-backend:latest project-heelmeesters-client:latest --force ; 
   docker volume rm project-heelmeesters_mssqldata --force
```
#### Restart/Update
To restart/update the servers, apply the following steps:
1. Ensure you are in the right directory
```bash
   $ ~ cd /opt/docker-projects/team-h/Acceptance
```
Or for production
```bash
   $ ~ cd /opt/docker-projects/team-h/Production
```
2. Update the branch
```bash
   $ ~ git fetch
   $ ~ git pull
```
3. Build the VueJS front-end
```bash
   $ ~ cd Client/
   $ ~ npm ci
   $ ~ npm run build
```
4. Stop the running containers
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml down --volumes --remove-orphans
```
5. Remove any images (Optional)
```bash
   $ ~ docker rmi acceptance_client:latest
   $ ~ docker rmi acceptance_backend:latest
```
Or for production
```bash
   $ ~ docker rmi production_client:latest
   $ ~ docker rmi production_backend:latest
```
> Not removing the images may lead to certain features not being updated once the containers are running again
6. Rebuild the docker images
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml build --with-dependencies --no-cache
```
7. Run the Docker containers
```bash
   $ ~ docker compose -f docker-compose.<Environment>.yml up --detach
```
Migrations are expected to be present in the directories on the server, due to the server not having dotnet installed.

---

## Development
### Databases
By default, the application is configured to use an `MSSQL` database. \
If the application is run via `Docker`, an MSSQL container will be created automatically. \
Instead, if running locally and no valid connection string is provided, a local SQLite database will be used. \
#### Setup
To simply create migrations with the current contexts, use the following commands:
```ps
   $ ~ .\Scripts\migrate.ps1
```
or in (Git) Bash
```bash
   $ ~ ./Scripts/migrate.bash
```
> These scripts will remove any existing migrations and SQLite `.db` files. After which a new SQLite migration will be created

#### Development
To create and update the database schema, use Entity Framework Core migrations. \
> Ensure that no other instances of the application are running when applying migrations. \
> If using SQLite locally, ensure the database file is not locked by another process. \

To create migrations manually, a migration type can be specified using the `EF_Migration_Type` environmental variable. \
If no variable is given, a SQLServer migration will be created. \
Currently supported migration options are `SQLite` and `SQLServer`. \
To create a migration, use the following commands:
```ps
   $ ~ $env:EF_Migration_Type="<MigrationType>"

   # The following command is rerquired if SQLServer is selected
   $ ~ $env:ConnectionStrings__MyConnection="<ConnectionString>"

   $ ~ dotnet ef migrations add <MigrationName> --context SchemaDbContext
```
or in (Git) Bash
```bash
   $ ~ EF_Migration_Type="<MigrationType>" dotnet ef migrations add <MigrationName> --context SchemaDbContext

   # The following command is rerquired if SQLServer is selected
   $ ~ EF_Migration_Type="<MigrationType>" ConnectionStrings__MyConnection="<ConnectionString>" dotnet ef migrations add <MigrationName> --context SchemaDbContext
```
To apply the migrations simply run:
```ps
   $ ~ dotnet ef database update --context SchemaDbContext
```

---

## Techstack
| Component                     | Purpose                        | Notes                                                                                  |
|-------------------------------|--------------------------------|----------------------------------------------------------------------------------------|
| Back-end                      | API and server                 | C\# with ASP\.NET Core (\.NET 10); Entity Framework Core for data access; `dotnet` CLI |
| Front-end                     | Single-page application        | Vue 3 with TypeScript and JavaScript; Vite / Vue CLI; `npm` and Node.js for tooling    |
| Database                      | Relational storage             | EF Core with configurable providers (PostgreSQL or SQL Server)                         |
| Containerization              | Local / production deployments | Docker and Docker Compose                                                              |
| CI/CD                         | Automated build, test, release | GitHub Actions (tags trigger releases)                                                 |
| Tooling & package management  | Development & packaging        | `npm`, `dotnet` CLI, Git                                                               |


---

## CI/CD
Integration and Deployment is managed through GitHub Actions. \
Any tags will automatically build, release and upload a release to GitHub.


---

## Versioning
Semantic versioning MAJOR.MINOR.PATCH is followed:
- MAJOR: Breaking changes / large sets of new assets
- MINOR: New gear variants / balancing adjustments
- PATCH: Fixes & polish (no content additions)
