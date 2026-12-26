# Bài tập chương 5

```powershell
docker compose up -d postgres
dotnet user-secrets set "JwtSettings:Secret" ([guid]::NewGuid().ToString("N")) --project EduHub.API
dotnet test
dotnet run --project EduHub.API
```

http://localhost:5050/swagger
