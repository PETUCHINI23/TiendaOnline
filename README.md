# TiendaOnlineAPI

Web API REST académica para una tienda en línea. Desarrollada con ASP.NET Core 10, C#, Entity Framework Core 10 y MySQL.

## Requisitos
- .NET SDK 10
- MySQL Server 8 o compatible
- Visual Studio 2022 actualizado o Visual Studio Code
- Postman

## Tablas y relaciones
1. **Usuarios**: clientes registrados. Un usuario puede tener muchos pedidos (1-N).
2. **Categorias**: clasificación de productos. Una categoría tiene muchos productos (1-N).
3. **Productos**: catálogo. Un producto puede aparecer en muchos detalles de pedido (1-N).
4. **Pedidos**: compras de usuarios. Un pedido tiene muchos detalles y pagos (1-N).
5. **DetallesPedido**: productos y cantidades de cada pedido.
6. **Pagos**: pagos asociados a un pedido.

Diagrama:

```mermaid
erDiagram
 USUARIOS ||--o{ PEDIDOS : realiza
 CATEGORIAS ||--o{ PRODUCTOS : contiene
 PEDIDOS ||--o{ DETALLESPEDIDO : incluye
 PRODUCTOS ||--o{ DETALLESPEDIDO : aparece_en
 PEDIDOS ||--o{ PAGOS : registra
```

## Configuración
1. Abre la carpeta `TiendaOnlineAPI` en VS Code o Visual Studio.
2. Crea una base de datos MySQL o ejecuta `sql/estructura_inicial.sql` desde MySQL Workbench.
3. Edita `appsettings.json` localmente y coloca el usuario/contraseña de tu MySQL. Cambia también `Jwt:Key` por una clave aleatoria larga. No subas contraseñas reales al repositorio.
4. Configura los datos privados con User Secrets (en la carpeta del proyecto):

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=tienda_online;User=root;Password=TU_PASSWORD;"
dotnet user-secrets set "Jwt:Key" "UNA_CLAVE_ALEATORIA_LARGA_DE_AL_MENOS_64_CARACTERES"
```

5. Abre una terminal en la carpeta del `.csproj` y ejecuta:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.12
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Si ya ejecutaste el script SQL, puedes usarlo para crear el esquema inicial, pero para la entrega de EF Core se recomienda crear y aplicar la migración con los comandos anteriores sobre una base vacía. No ejecutes ambos métodos sobre las mismas tablas.

La primera migración se genera en tu equipo con el SDK y las herramientas de EF Core. La carpeta `Migrations` se creará después de ejecutar `dotnet ef migrations add InitialCreate`.

## Endpoints principales
Cada recurso tiene GET lista, GET por ID, POST, PUT por ID y DELETE:
- `/api/usuarios`
- `/api/categorias`
- `/api/productos`
- `/api/pedidos`
- `/api/detallespedido`
- `/api/pagos`

Otros endpoints:
- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/perfil/me` (requiere Bearer JWT)
- `GET /api/diagnostico/ciclos-di` (muestra ejemplos Singleton y Transient)
- `GET /api/externo/producto/1` (consume DummyJSON mediante HttpClient)
- `GET /api/precios/calcular?subtotal=1000` (usa keyed service)
- OpenAPI: `/openapi/v1.json` en Development.

## Postman
Importa `Postman/TiendaOnlineAPI.postman_collection.json`. Cambia `baseUrl` si usas otra dirección. Ejecuta primero Registro y Login. Copia el token de la respuesta de login en la variable `token` para probar el endpoint protegido.

## CORS
Los orígenes permitidos están en `Cors:Origins` de `appsettings.json`. Se usa la política `FrontendPolicy`, con `WithOrigins`, y `UseCors` está después de `UseHttpsRedirection` y antes de `UseAuthorization`. Para probar desde un frontend local, agrega su origen exacto a esa lista y reinicia la API.

Postman no aplica las mismas restricciones CORS que un navegador. Para demostrar CORS, usa además un frontend servido desde `http://127.0.0.1:5500` o `http://localhost:5500`, y revisa `Access-Control-Allow-Origin` en Network/DevTools.

## Inyección de dependencias
- **Scoped**: DbContext, repositorios, servicios CRUD y AuthService; viven durante una petición.
- **Transient**: `RequestTraceService`, crea una instancia nueva por resolución. Se muestra en `/api/diagnostico/ciclos-di`.
- **Singleton**: `AppInfoService`, comparte una instancia durante toda la vida de la aplicación. Se muestra en `/api/diagnostico/ciclos-di`.
- **Keyed service**: `IPricingService` está registrado con las claves `standard` y `discount`; `PreciosController` recibe la clave `standard` mediante `[FromKeyedServices]`.

## Seguridad y notas
- Las contraseñas se almacenan como hash PBKDF2, nunca en texto plano.
- La API no procesa pagos reales; la tabla Pagos es académica.
- Cambia la clave JWT y la contraseña de MySQL antes de ejecutar.
- Los DTOs son lo único que reciben/devuelven los controladores; las entidades permanecen dentro de la aplicación.

## Capturas de evidencia
Guarda en `Capturas/` imágenes reales de: POST 201, GET 200, GET inexistente 404, validación 400, login JWT 200, endpoint protegido 200 con token y prueba CORS desde el frontend. No se incluyen capturas ficticias.
