# Sistema de Autenticación - Backend API

Este repositorio contiene el código fuente para una API de autenticación y gestión de usuarios construida con **ASP.NET Core 6**. La API proporciona endpoints para el registro de nuevos usuarios, inicio de sesión mediante JWT (JSON Web Tokens), y gestión básica de usuarios y roles.

---

## ✨ Características Principales

- **Autenticación con JWT**: Sistema seguro de tokens para proteger los endpoints.
- **Gestión de Roles**: Basado en `ASP.NET Core Identity` para asignar roles (como `Administrador` y `Usuario`).
- **Registro de Usuarios**: Endpoint público para crear nuevas cuentas.
- **Persistencia de Datos**: Utiliza **Entity Framework Core** para interactuar con una base de datos SQL Server.
- **Arquitectura Limpia**: Separación de responsabilidades mediante una estructura de Servicios, Interfaces y Controladores.

---

## 🚀 Cómo Empezar

Sigue estos pasos para configurar y ejecutar el proyecto en tu entorno de desarrollo local.

### 1. Prerrequisitos

- **SDK de .NET 6**: [Descargar e instalar](https://dotnet.microsoft.com/download/dotnet/6.0).
- **SQL Server**: Una instancia de SQL Server (puede ser LocalDB, Express, o una instancia completa).
- **IDE de Desarrollo**:
  - Visual Studio 2022
  - JetBrains Rider
  - Visual Studio Code con la extensión de C#.

### 2. Clonar el Repositorio

```sh
git clone <URL-DEL-REPOSITORIO>
cd AuthenticationSystem
```

### 3. Configurar la Cadena de Conexión

La configuración de la base de datos se encuentra en el archivo `AuthenticationAPI/appsettings.json`. Debes ajustar la cadena de conexión para que coincida con tu configuración de SQL Server.

1.  Abre el archivo `AuthenticationAPI/appsettings.json`.
2.  Modifica la sección `ConnectionStrings`:

    ```json
    "ConnectionStrings": {
      "cadenaSQL": "Server=TU_SERVIDOR;Database=AuthenticationSystem;User Id=TU_USUARIO;Password=TU_CONTRASEÑA;TrustServerCertificate=True;"
    }
    ```

    - **`TU_SERVIDOR`**: La dirección de tu instancia de SQL Server (ej. `localhost`, `localhost,1433`, o `(localdb)\\mssqllocaldb`).
    - **`TU_USUARIO`**: Tu usuario de SQL Server (ej. `sa`).
    - **`TU_CONTRASEÑA`**: La contraseña para ese usuario.

### 4. Crear la Base de Datos

Este proyecto utiliza **Entity Framework Core Migrations** para crear y gestionar el esquema de la base de datos.

1.  Abre una terminal y navega a la carpeta del proyecto de la API:
    ```sh
    cd AuthenticationAPI
    ```

2.  Ejecuta el siguiente comando para aplicar las migraciones. Esto creará la base de datos (`AuthenticationSystem`) y todas las tablas necesarias si no existen.
    ```sh
    dotnet ef database update
    ```

    > **Nota**: Si no tienes `dotnet-ef` instalado, instálalo globalmente con: `dotnet tool install --global dotnet-ef`.

### 5. Ejecutar la Aplicación

Puedes ejecutar el proyecto desde tu IDE (presionando el botón de "Run" o `F5`) o usando la terminal:

```sh
cd AuthenticationAPI
dotnet run
```

La API se iniciará y estará escuchando en el puerto configurado (generalmente `localhost:5000` o similar). La consola te mostrará la URL exacta.

---

## 📖 Guía de la API

La API expone los siguientes endpoints principales:

### Auth Controller (`/api/auth`)

- `POST /api/auth/register`: Crea un nuevo usuario.
- `POST /api/auth/login`: Autentica a un usuario y devuelve un JWT.
- `GET /api/auth/me`: (Protegido) Devuelve la información del usuario autenticado.
- `POST /api/auth/logout`: (Protegido) Invalida el refresh token del usuario.

### Users Controller (`/api/users`)

- `GET /api/users`: (Protegido, Rol: Administrador) Devuelve una lista de todos los usuarios.
- `GET /api/users/{id}`: (Protegido) Devuelve un usuario específico por su ID.
- `DELETE /api/users/{id}`: (Protegido, Rol: Administrador) Elimina un usuario.

### Roles Controller (`/api/roles`)

- `POST /api/roles/{userId}/{role}`: (Protegido, Rol: Administrador) Asigna un rol a un usuario.

---

## 🛠️ Tecnologías Utilizadas

- **ASP.NET Core 6**: Framework para construir la API.
- **Entity Framework Core 6**: ORM para la gestión de la base de datos.
- **ASP.NET Core Identity**: Para la gestión de usuarios y roles.
- **JWT Bearer Authentication**: Para la autenticación basada en tokens.
- **SQL Server**: Base de datos relacional.
