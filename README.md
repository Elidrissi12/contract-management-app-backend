## ContractHub Backend (.NET 8)

This is the ContractHub backend, built with ASP.NET Core Web API and MYSQL using a Clean Architecture layout:

- `ContractHub.Domain`
- `ContractHub.Application`
- `ContractHub.Infrastructure`
- `ContractHub.Api`

### Running the API

1. Ensure PostgreSQL is running and update the `DefaultConnection` string in `src/ContractHub.Api/appsettings.json`.
2. From the repository root, run:

```bash
dotnet restore
dotnet ef migrations add InitialCreate -p src/ContractHub.Infrastructure/ContractHub.Infrastructure.csproj -s src/ContractHub.Api/ContractHub.Api.csproj
dotnet ef database update -p src/ContractHub.Infrastructure/ContractHub.Infrastructure.csproj -s src/ContractHub.Api/ContractHub.Api.csproj
dotnet run --project src/ContractHub.Api/ContractHub.Api.csproj
```

The API will expose REST endpoints under `/api/*` and Swagger UI at `/swagger`.

by zaki el idrissi abdallah
