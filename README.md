# Purin Puding Coffee

Aplicación web para la cafetería temática Purin Puding Coffee. Incluye consulta de menú dinámico por categorías, personalización de productos con extras, carrito de compras, flujo de pago para recoger con generación de folio, solicitud de reservas de mesa y panel administrativo protegido con JWT.

## Tecnologías

- Frontend: Angular 20 (standalone components, ReactiveFormsModule, HttpClient, SCSS).
- Backend: ASP.NET Core Web API (.NET 10) con Entity Framework Core.
- Base de datos: SQL Server.

## Estructura del proyecto

- `PurinPudding.API/`
  - `Controllers/` — Endpoints REST públicos y administrativos.
  - `Data/` — `AppDbContext` y datos semilla en `DbInitializer`.
  - `DTOs/` — Objetos de entrada y salida con validaciones `DataAnnotations`.
  - `Migrations/` — Migración inicial de la base de datos.
  - `Models/` — Entidades de dominio (`Categoria`, `Producto`, `ExtraProducto`, `Pedido`, `PedidoDetalle`, `Reserva`, `Usuario`).
- `purin-pudding-web/`
  - `public/assets/img/` — Imágenes estáticas locales.
  - `src/app/components/` — Barra de navegación, pie de página y tarjeta de producto.
  - `src/app/environments/` — Configuración de API local y producción.
  - `src/app/guards/` y `src/app/interceptors/` — Protección de rutas e interceptor JWT.
  - `src/app/models/` y `src/app/services/` — Interfaces y servicios HTTP / carrito.
  - `src/app/pages/` — Vistas públicas (`inicio`, `menu`, `producto-detalle`, `carrito`, `pago`, `confirmacion`, `nosotros`, `visitanos`, `login`) y módulo `admin`.

## Ejecución en local

### 1. Backend (`PurinPudding.API`)

1. Verifica la cadena de conexión `DefaultConnection` en `PurinPudding.API/appsettings.json` (configurada por defecto para `(localdb)\MSSQLLocalDB`).
2. Ejecuta la API:

```bash
cd PurinPudding.API
dotnet run
```

La API iniciará en `http://localhost:5079` (Swagger disponible en `http://localhost:5079/swagger`), aplicará las migraciones pendientes y cargará los datos iniciales si la base de datos está vacía.

### 2. Frontend (`purin-pudding-web`)

```bash
cd purin-pudding-web
npm install
ng serve
```

Abre `http://localhost:4200` en el navegador.

## Acceso administrativo de prueba

- Ruta: `/login`
- Correo: `admin@purinpuding.cafe`
- Contraseña: `Purin2026!`

## Enlaces publicados

- Frontend: https://purin-pudding-web-7689.azurewebsites.net/
- Backend API / Swagger: https://purin-pudding-api-7689.azurewebsites.net/swagger
- Repositorio: https://github.com/Broc0liii/purin-pudding-coffee
