# Sistema Seguimiento Tickets Byte

Aplicación web ASP.NET Core para gestionar tickets, prioridades, estados, alertas SLA y usuarios con roles.

## Requisitos

- .NET 10 SDK
- Docker Desktop o Docker Engine
- SQL Server 2022 (o contenedor `mcr.microsoft.com/mssql/server:2022-latest`)
- GitHub para versionado y Actions

## Estructura

- `Program.cs`: configuración de la aplicación y arranque
- `Data/ApplicationDbContext.cs`: contexto EF Core
- `Seed/SeedData.cs`: seed inicial de roles y superadmin
- `SocTic.sql`: script de base de datos
- `docker-compose.yml`: orquestación para SQL Server y la app

## Ejecutar localmente con Docker

1. Clona el repositorio.
2. Desde la raíz del proyecto ejecuta:

```bash
docker compose up -d db db-init
```

3. Luego levanta la aplicación:

```bash
docker compose up -d --build app
```

4. La app quedará disponible en:

- http://localhost:8081

## Cadena de conexión

La conexión se configura en `appsettings.json` y puede sobrescribirse con variables de entorno en Docker:

```text
ConnectionStrings__DefaultConnection=Server=db,1433;Database=SISTEMA_SEGUIMIENTOTICKETS;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;Encrypt=False;
```

## CI con GitHub Actions

La pipeline en `.github/workflows/ci.yml` valida:

- restauración del proyecto
- compilación de la solución
- validación del archivo `docker-compose.yml`
- build de la imagen Docker de la aplicación

## Usuario inicial de prueba

- Email: `superadmin@tickets.com`
- Password: `Admin123`
