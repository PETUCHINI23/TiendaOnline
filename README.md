# TiendaOnlineAPI

API REST desarrollada con ASP.NET Core 10, C#, Entity Framework Core 10 y MySQL para la gestión integral de una tienda en línea (catálogo de productos, categorías, usuarios, pedidos, detalle de órdenes y pagos), con autenticación mediante JWT y validación de datos.

## Stack Tecnológico
- **.NET 10 / ASP.NET Core Web API**
- **Entity Framework Core 10** (`MySql.EntityFrameworkCore`)
- **MySQL 8**
- **Autenticación:** JWT Bearer + hashing de contraseñas con PBKDF2
- **Documentación OpenAPI / Postman**

## Modelo de Datos

```mermaid
erDiagram
    USUARIOS ||--o{ PEDIDOS : realiza
    CATEGORIAS ||--o{ PRODUCTOS : contiene
    PEDIDOS ||--o{ DETALLESPEDIDO : incluye
    PRODUCTOS ||--o{ DETALLESPEDIDO : aparece_en
    PEDIDOS ||--o{ PAGOS : registra
```

- **Usuarios:** registro y perfiles de clientes.
- **Categorias:** clasificación del catálogo.
- **Productos:** inventario, precios y disponibilidad.
- **Pedidos y DetallesPedido:** órdenes de compra y desglose de artículos/cantidades.
- **Pagos:** registro de transacciones asociadas a cada pedido.

## Instalación y Ejecución

### 1. Requisitos previos
- .NET SDK 10
- MySQL Server 8+

### 2. Configuración de entorno
Configura la cadena de conexión a MySQL y la clave de firma JWT usando `dotnet user-secrets` dentro de la carpeta del proyecto (`TiendaOnlineAPI/`):

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=tienda_online;User=root;Password=TU_PASSWORD;"
dotnet user-secrets set "Jwt:Key" "TU_CLAVE_SECRETA_DE_AL_MENOS_64_CARACTERES"
```

*(Opcional: también puedes ajustar los orígenes permitidos en `Cors:Origins` dentro de `appsettings.json` según el puerto de tu frontend).*

### 3. Base de datos y arranque
Para levantar el esquema mediante Entity Framework Core:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

*(Como alternativa, en `sql/estructura_inicial.sql` se incluye el script SQL base para importación directa en MySQL).*

## Endpoints Principales

### Autenticación y Perfil
- `POST /api/auth/register` — Registro de nuevo usuario.
- `POST /api/auth/login` — Inicio de sesión y emisión de token JWT.
- `GET /api/perfil/me` — Consulta del perfil autenticado (requiere `Authorization: Bearer <token>`).

### Recursos CRUD (`GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}`)
- `/api/usuarios`
- `/api/categorias`
- `/api/productos`
- `/api/pedidos`
- `/api/detallespedido`
- `/api/pagos`

### Servicios Adicionales
- `GET /api/precios/calcular?subtotal=1000` — Cálculo de importes y descuentos mediante servicios con clave (`Keyed Services`).
- `GET /api/externo/producto/1` — Consulta de catálogo externo mediante `HttpClient`.
- `GET /api/diagnostico/ciclos-di` — Verificación de instancias y ciclos de vida (`Singleton`, `Scoped`, `Transient`).
- `GET /openapi/v1.json` — Especificación OpenAPI (entorno `Development`).

## Pruebas con Postman
En `Postman/TiendaOnlineAPI.postman_collection.json` se encuentra la colección lista para importar:
1. Ajusta la variable `baseUrl` al puerto local donde corra la API.
2. Ejecuta `Register` y `Login` para obtener el JWT.
3. Asigna el token recibido a la variable `token` de la colección para probar las rutas protegidas.
