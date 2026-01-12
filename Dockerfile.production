FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY . .
# Restore dependencies
RUN dotnet restore "./project_heelmeesters.Server.csproj"
RUN dotnet tool restore

# Build the project
RUN dotnet publish "project_heelmeesters.Server.csproj" -c Release -o /app/publish

# Make the launch scripts executable
# RUN chmod +x ./Scripts/Create-Migrations.bash
# RUN chmod +x ./Scripts/Launch-Server.bash
# ENTRYPOINT ["Scripts/Launch-Server.bash"]

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "project_heelmeesters.Server.dll"]