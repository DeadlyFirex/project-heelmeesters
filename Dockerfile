FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
# Restore dependencies
RUN dotnet restore "./project_heelmeesters.Server.csproj"
RUN dotnet tool restore

# Migrations & database update
RUN rm -rf ./Migrations/
RUN dotnet ef migrations add InitialCreate --project project_heelmeesters.Server.csproj --startup-project . --output-dir Migrations
# RUN dotnet ef database update --project project_heelmeesters.Server.csproj --startup-project .

# Build the project
RUN dotnet publish "project_heelmeesters.Server.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "project_heelmeesters.Server.dll"]
