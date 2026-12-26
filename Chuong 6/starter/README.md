# Bài tập chương 6

```powershell
dotnet user-secrets set "JwtSettings:Secret" ([guid]::NewGuid().ToString("N")) --project EduHub.API
dotnet test
dotnet run --project EduHub.API
```

http://localhost:5060/swagger

Docker Compose dùng `.env` theo mẫu `.env.example` và lệnh `docker compose up --build`.
