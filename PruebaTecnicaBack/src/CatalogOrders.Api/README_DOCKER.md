# Dockerización Backend (.NET API)

## Construcción y ejecución con Docker

1. Asegúrate de tener Docker y Docker Compose instalados y en ejecución.
2. Desde la raíz del proyecto, ejecuta:

```
docker compose up --build
```

Esto construirá y levantará todos los servicios, incluyendo el backend, frontend y la base de datos SQL Server.

## Acceso a la API
- URL: http://localhost:5000

## Variables importantes
- ASPNETCORE_ENVIRONMENT=Development
- ConnectionStrings__DefaultConnection=Server=db,1433;Database=master;User Id=sa;Password=Your_password123;TrustServerCertificate=True;

## Notas
- El backend depende del servicio de base de datos definido como `db` en docker-compose.yml.
- La cadena de conexión se pasa como variable de entorno en docker-compose.yml.
- El puerto 5000 del host está mapeado al puerto 80 del contenedor.
