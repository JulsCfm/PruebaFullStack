# User Management System

Sistema de gestión de usuarios desarrollado como prueba técnica Full Stack, con autenticación JWT, control de acceso basado en roles y operaciones CRUD sobre usuarios.

## 1. Tecnologías utilizadas

### Backend
- .NET 8 / ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- BCrypt/PasswordHasher mediante el servicio de hashing de ASP.NET Core
- xUnit

### Frontend
- Angular 20
- TypeScript
- HTML y CSS
- Angular SSR

### Base de datos
- Microsoft SQL Server
- Tablas relacionales, claves primarias y foráneas, restricciones e índices.

## 2. Arquitectura del proyecto

El backend utiliza una arquitectura por capas:

- **Domain:** entidades del sistema.
- **Application:** DTOs, interfaces, servicios y reglas de negocio.
- **Infrastructure:** acceso a datos y repositorios.
- **API:** controladores, autenticación, autorización y configuración.

El frontend Angular consume los endpoints de la API mediante HTTP.

## 3. Roles y permisos

| Funcionalidad | SuperAdmin | Admin | Viewer |
|---|---|---|---|
| Consultar usuarios | Sí | Sí | Sí |
| Crear usuarios | Sí | Sí | No |
| Editar usuarios | Sí | Sí* | No |
| Desactivar usuarios | Sí | Sí* | No |
| Eliminar usuarios | Sí | Sí* | No |
| Administrar SuperAdmin | Sí | No | No |

*Los administradores no pueden modificar ni administrar cuentas SuperAdmin. El sistema protege al último SuperAdmin activo y evita que un usuario desactive o elimine su propia cuenta.*

## 4. Estructura del repositorio

```text
PruebaFullStack/
├── backend/
│   ├── UserManagement.API/
│   ├── UserManagement.Application/
│   ├── UserManagement.Domain/
│   ├── UserManagement.Infrastructure/
│   └── UserManagement.sln
├── frontend/
├── tests/
│   └── UserManagement.Tests/
├── database/
│   └── UserManagementDB.sql
├── .env.example
├── .gitignore
└── README.md
```

## 5. Requisitos previos

- .NET SDK 8
- Node.js y npm
- Angular CLI compatible con Angular 20
- Microsoft SQL Server
- SQL Server Management Studio (SSMS), recomendado
- Visual Studio Code o Visual Studio

## 6. Configuración de la base de datos

1. Abrir SQL Server Management Studio.
2. Conectarse a la instancia de SQL Server.
3. Abrir `database/UserManagementDB.sql`.
4. Ejecutar el script completo.
5. Verificar que se hayan creado las tablas `Roles` y `Users`.

El script crea la base de datos, su estructura, restricciones, índices y los roles iniciales.

Roles iniciales:

- 1: SuperAdmin
- 2: Admin
- 3: Viewer

## 7. Configuración del backend

Abrir una terminal en la raíz del proyecto y configurar las variables de entorno necesarias:

- `ConnectionStrings__DefaultConnection`
- `Jwt__Key`
- `InitialAdmin__Email`
- `InitialAdmin__Password`

La clave JWT debe estar codificada en Base64 y contener al menos 32 bytes. La contraseña inicial del SuperAdmin debe cumplir los requisitos definidos por el inicializador.

No almacenar contraseñas, claves JWT ni credenciales reales dentro del repositorio.

Ejemplo de configuración local de conexión:

```text
Server=localhost;Database=UserManagementDB;Trusted_Connection=True;TrustServerCertificate=True;
```

Ejecutar el backend:

```powershell
cd backend/UserManagement.API
dotnet restore
dotnet run
```

La API se ejecuta localmente en:

```text
http://localhost:5183
```

## 8. Configuración del frontend

Desde la raíz del proyecto:

```powershell
cd frontend
npm install
npm start
```

El frontend consume la API configurada en el proyecto Angular.

Para generar la compilación de producción:

```powershell
npm run build
```

## 9. Funcionalidades implementadas

- Inicio de sesión con autenticación JWT.
- Control de acceso por roles.
- Consulta y listado de usuarios.
- Creación de usuarios.
- Edición de información.
- Desactivación de cuentas.
- Eliminación lógica de usuarios.
- Búsqueda y filtros.
- Paginación en la API.
- Validaciones de datos.
- Protección de cuentas SuperAdmin.
- Limitación de intentos de inicio de sesión.
- Endpoint de comprobación de salud de la API.

## 10. Endpoints principales

| Método | Endpoint | Descripción |
|---|---|---|
| POST | `/api/Auth/login` | Iniciar sesión |
| GET | `/api/Users` | Consultar usuarios |
| GET | `/api/Users/{id}` | Consultar usuario |
| POST | `/api/Users` | Crear usuario |
| PUT | `/api/Users/{id}` | Actualizar usuario |
| PATCH | `/api/Users/{id}/deactivate` | Desactivar usuario |
| DELETE | `/api/Users/{id}` | Eliminación lógica |
| GET | `/health` | Estado de la API |

Las operaciones protegidas requieren un token JWT válido. Los permisos dependen del rol del usuario.

## 11. Pruebas unitarias

El proyecto utiliza xUnit.

Para ejecutar las pruebas:

```powershell
dotnet test backend/UserManagement.sln
```

Las pruebas incluyen validaciones de DTOs, paginación y reglas del servicio de usuarios.

## 12. Compilación

Backend:

```powershell
dotnet build backend/UserManagement.sln
```

Frontend:

```powershell
cd frontend
npm run build
```

## 13. Flujo de trabajo Git

Se utilizaron las siguientes ramas:

- `main`: versión principal de entrega.
- `develop`: integración de cambios.
- `feature/user-management`: desarrollo de funcionalidades de gestión de usuarios.

## 14. Seguridad

- Autenticación mediante JWT.
- Contraseñas almacenadas mediante hashing.
- Autorización basada en roles.
- Validación de entradas.
- Protección del último SuperAdmin activo.
- Limitación de intentos de inicio de sesión.
- Configuración sensible mediante variables de entorno.

## 15. Estado del proyecto

Aplicación Full Stack funcional en entorno local, con backend .NET 8, frontend Angular, base de datos SQL Server y pruebas unitarias automatizadas.

El despliegue en servidor de producción requiere configuración adicional del entorno de alojamiento.