# Guía de Instalación y Configuración — CineTicket

## 1. Requisitos previos

| Herramienta | Versión recomendada |
|---|---|
| .NET SDK | 10.0 |
| SQL Server | 2019+ (Express, Developer o LocalDB) |
| IDE | Visual Studio 2022 o VS Code con la extensión C# Dev Kit |
| Git | Cualquier versión reciente |

## 2. Clonar el repositorio

```bash
git clone <url-del-repositorio>
cd "Proyecto CineTicket"
```

## 3. Configurar la cadena de conexión

Editar `CineTicket.Web/appsettings.json` y reemplazar el valor de
`ConnectionStrings:CineTicketConnection` con los datos de tu instancia de
SQL Server, por ejemplo:

```json
"ConnectionStrings": {
  "CineTicketConnection": "Server=TU_SERVIDOR;Database=CineTicketDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
}
```

> No es necesario crear la base de datos manualmente: el proyecto la crea y
> la migra automáticamente al iniciar (ver `Program.cs`, `db.Database.Migrate()`).

## 4. Restaurar dependencias y compilar

```bash
dotnet restore
dotnet build
```

## 5. Ejecutar las pruebas automatizadas (recomendado antes de desplegar)

```bash
dotnet test CineTicket.Tests/CineTicket.Tests.csproj
```

Todas las pruebas deben pasar (unitarias e integración) antes de continuar.

## 6. Ejecutar la aplicación localmente

```bash
dotnet run --project CineTicket.Web/CineTicket.Web.csproj
```

Al iniciar por primera vez, la aplicación:
1. Crea la base de datos `CineTicketDB` si no existe.
2. Aplica todas las migraciones, incluyendo los roles semilla
   (`Administrador` = IdRol 1, `Cliente` = IdRol 2).

La aplicación quedará disponible en la URL que indique la consola
(por ejemplo `https://localhost:7215`).

## 7. Crear el primer usuario administrador

Por seguridad, no se siembra ninguna contraseña de administrador por
defecto. Para crear el primer administrador:

1. Regístrate normalmente desde la aplicación (**Ingresar → Registrarse**).
   Esto crea tu usuario con `IdRol = 2` (Cliente).
2. Ejecuta una única vez en SQL Server:

   ```sql
   UPDATE Usuarios SET IdRol = 1 WHERE Correo = 'tu-correo@ejemplo.com';
   ```

3. Vuelve a iniciar sesión: ahora tendrás acceso al panel de administración
   (gestión de películas, salas, funciones, usuarios y reportes).

## 8. Despliegue en la nube (Azure)

El repositorio incluye un workflow de GitHub Actions
(`.github/workflows/main_cineticket.yml`) que automáticamente:
1. Compila el proyecto.
2. Ejecuta `dotnet test` (si alguna prueba falla, el despliegue se detiene).
3. Publica y despliega a **Azure Web App**.

Para que funcione en tu propia cuenta de Azure, deberás configurar el
secreto de publicación (`AZUREAPPSERVICE_PUBLISHPROFILE`) en la
configuración de GitHub Actions del repositorio.

## 9. Variables/servicios opcionales

- **Reportes exportables**: no requieren configuración adicional (ClosedXML
  y QuestPDF funcionan sin credenciales externas).
- **Asistente virtual**: funciona 100% en el navegador (JavaScript), no
  requiere API keys.
