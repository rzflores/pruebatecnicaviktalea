# Instrucciones para correr el Backend (.NET API) en local

## Requisitos
- .NET 8 SDK
- SQL Server (puedes usar una instancia local o Docker)

## Pasos para correr el proyecto

1. Restaura los paquetes NuGet:
   ```
   dotnet restore
   ```

2. Aplica las migraciones a la base de datos:
   ```
   dotnet ef database update
   ```
   > Asegúrate de tener configurada la cadena de conexión correcta en `appsettings.json`.

3. Ejecuta el proyecto:
   ```
   dotnet run
   ```

4. Accede a la API en:
   - http://localhost:5000 (o el puerto configurado)

## Notas
- Si usas SQL Server en Docker, la cadena de conexión recomendada es:
  `Server=localhost,1433;Database=master;User Id=sa;Password=Your_password123;TrustServerCertificate=True;`
- Para herramientas de migración, asegúrate de tener instalado el paquete `Microsoft.EntityFrameworkCore.Tools`.
