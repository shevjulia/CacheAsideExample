# CacheAsideExample

## Prerequisites
- .NET 10 SDK
- Docker + Docker Compose
- [Task](https://taskfile.dev/)
- `dotnet-ef` tool (`dotnet tool install --global dotnet-ef`)

## Run Project
1. Start infrastructure:
```powershell
task up
```
Or run Docker Compose directly:
```powershell
docker compose up -d
```
2. Apply migrations:
```powershell
task migration:apply
```
3. Run API:
```powershell
dotnet run --project Web/Web.csproj
```

API URLs (development):
- `http://localhost:5096`
- `https://localhost:7254`

## Migrations (Task commands)
Create migration:
```powershell
task migration:add name=InitSchema
```

Apply migrations:
```powershell
task migration:apply
```

Rollback to a specific migration:
```powershell
task migration:rollback target=InitSchema
```
