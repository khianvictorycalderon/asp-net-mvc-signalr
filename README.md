# ASP.NET MVC SignalR
Testing signalr with asp-net full-stack.

### Prerequisites:
- .NET Framework

### Setup:
1. After cloning the project, create a file named `appsettings.Development.json` that contains:
    ```json
    {
    "Logging": {
        "LogLevel": {
        "Default": "Information",
        "Microsoft.AspNetCore": "Warning"
        }
    },
    "AllowedHosts": "*"
    }
    ```
2. Run your project via `dotnet watch run` if you want live changes with your codes or simply just `dotnet run` for fast and simple development. 
3. Enjoy!