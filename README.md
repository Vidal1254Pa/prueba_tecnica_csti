# Prueba Tecnica CSTI

Proyecto full stack con:

- Backend en `.NET 8` con `DDD`, `CQRS`, `Entity Framework Core`, `JWT`, `Swagger` y `Serilog` con logs en SQL Server.
- Frontend en `Angular 19` con `Tailwind CSS`, `TanStack Query` y `ng-icons`.

## Requisitos

- `.NET SDK 8`
- `Node.js 20+`
- `npm`
- `SQL Server`

## Estructura

- `backend/`: API ASP.NET Core
- `frontend/`: aplicacion Angular
- `PruebaTecnicaCsti.sln`: solucion principal

## Configuracion base

La API usa por defecto esta cadena de conexion:

```json
"DefaultConnection": "Server=.;Database=PruebaTecnicaCstiDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Archivo:

- `backend/src/PruebaTecnicaCsti.Api/appsettings.json`

Si tu instancia de SQL Server es distinta, cambia esa cadena antes de iniciar el backend.

## Iniciar el backend

Desde la raiz del proyecto:

```powershell
dotnet restore
dotnet run --project .\backend\src\PruebaTecnicaCsti.Api\PruebaTecnicaCsti.Api.csproj --launch-profile http
```

La API quedara disponible en:

- `http://localhost:5059`
- `http://localhost:5059/swagger`

Notas:

- La base de datos se crea automaticamente si no existe.
- Las migraciones pendientes se aplican automaticamente al iniciar.
- Tambien se insertan datos iniciales para usuarios y productos.

## Iniciar el frontend

En otra terminal:

```powershell
cd .\frontend
npm install
npm start
```

La aplicacion quedara disponible en:

- `http://localhost:4200`

## Credenciales iniciales

Usuario administrador generado por el seeder:

- Correo: `admin@csti.local`
- Contrasena: `Admin123*`

## Flujo recomendado para probar

1. Levanta el backend.
2. Levanta el frontend.
3. Abre `http://localhost:4200`.
4. Inicia sesion con el usuario administrador.
5. Prueba la gestion de productos y usuarios.

## Migraciones de Entity Framework

Normalmente no necesitas ejecutarlas manualmente porque la aplicacion las aplica al iniciar.
Si haces cambios de modelo y quieres generar una nueva migracion:

```powershell
dotnet ef migrations add NombreDeLaMigracion --project .\backend\src\PruebaTecnicaCsti.Infrastructure\PruebaTecnicaCsti.Infrastructure.csproj --startup-project .\backend\src\PruebaTecnicaCsti.Api\PruebaTecnicaCsti.Api.csproj --output-dir Persistence\Migrations
```

Si deseas aplicar migraciones manualmente:

```powershell
dotnet ef database update --project .\backend\src\PruebaTecnicaCsti.Infrastructure\PruebaTecnicaCsti.Infrastructure.csproj --startup-project .\backend\src\PruebaTecnicaCsti.Api\PruebaTecnicaCsti.Api.csproj
```

## Comandos utiles

Backend:

```powershell
dotnet build .\PruebaTecnicaCsti.sln
```

Frontend:

```powershell
cd .\frontend
npm run build
```
