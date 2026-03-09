# RealTimeApp - Backend API

Esta es la API del backend para el proyecto RealTimeApp. Está construida utilizando el entorno **ASP.NET Core 8** y proporciona servicios de comunicación en tiempo real, gestión de datos y lógica de la aplicación.

## Tecnologías Principales

- **.NET 8 (C#)**: Framework principal para desarrollar el backend.
- **Entity Framework Core**: ORM principal para las interacciones con la base de datos.
- **MySQL (Pomelo.EntityFrameworkCore.MySql)**: Proveedor de la base de datos relacional.
- **Servicios de SignalR**: Utilizado para la mensajería y la comunicación en tiempo real (`/chathub`).
- **Swagger/OpenAPI**: Interfaz de pruebas y documentación de la API.

## Requisitos Previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Instancia y servidor de base de datos MySQL en funcionamiento (por defecto, la cadena de conexión busca `localhost` con el usuario `root` y la contraseña `1234`).
- Consola de comandos (CLI) de Entity Framework Core de .NET (opcional, para gestionar modelos y migraciones adicionales).

## Ejecutar Localmente

Sigue estos pasos para arrancar el backend en tu entorno local:

1. Clona el repositorio y abre una terminal en el directorio `RealTimeApp.Api`.
2. Restaura las dependencias (opcional, `dotnet run` lo hará por ti):
   ```bash
   dotnet restore
   ```
3. Ejecuta el servidor:
   ```bash
   dotnet run
   ```

La API se ejecutará en la URL definida por defecto (normalmente `https://localhost:7194` o `http://localhost:5194`). Puedes explorar los *endpoints* a través de Swagger dirigiéndote a la ruta `/swagger`.

## Migraciones de Base de Datos

Las migraciones se aplican automáticamente al arrancar la aplicación (`Program.cs` contiene lógica para migrar la base de datos en el inicio). Sin embargo, si necesitas ejecutar una actualización manual:

```bash
dotnet ef database update
```

Para añadir nuevos modelos, recuerda siempre crear una migración nueva:

```bash
dotnet ef migrations add NombreDeTuMigracion
```
