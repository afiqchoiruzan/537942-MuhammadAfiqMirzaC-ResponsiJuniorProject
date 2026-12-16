# DevTracker: Developer Team Performance Tracker

Aplikasi desktop C# Windows Forms (.NET 8) dengan database PostgreSQL (Npgsql).

## Cara Menjalankan
1. Buat database `responsi_junpro` di pgAdmin 4, lalu jalankan isi file `sql/setup_database.sql` di Query Tool.
2. Cek konfigurasi password database di `Repositories/DatabaseConnection.cs` (default: `postgres`).
3. Jalankan lewat Visual Studio atau terminal:
```powershell
dotnet restore
dotnet run
```
