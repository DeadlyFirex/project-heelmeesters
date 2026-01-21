Start-Process dotnet -ArgumentList 'run --launch-profile "http"' -NoNewWindow
Start-Process dotnet -ArgumentList 'run --project Downstream\project_heelmeesters.Downstream.csproj' -NoNewWindow