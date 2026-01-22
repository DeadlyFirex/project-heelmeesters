FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8082
ENV ASPNETCORE_HTTP_PORTS=8082

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG EF_Migration_Type=SQLite
WORKDIR /app
COPY . .

RUN dotnet tool install --global dotnet-ef
ENV PATH="$PATH:/root/.dotnet/tools"

RUN dotnet restore "./project_heelmeesters.Downstream.csproj"

RUN EF_Migration_Type=$EF_Migration_Type dotnet ef migrations add InitialMockMigration \
    --project ./project_heelmeesters.Downstream.csproj \
    --output-dir Migrations \
    --context SchemaDbContext

RUN dotnet publish "project_heelmeesters.Downstream.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["sh", "-c", "rm -f /app/Output/project_heelmeesters.db* && dotnet project_heelmeesters.Downstream.dll"]