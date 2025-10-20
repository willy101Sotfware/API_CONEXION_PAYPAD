# API de Conexiones Remotas PAYPAD

Esta aplicación permite gestionar conexiones remotas a máquinas con diferentes herramientas como TeamViewer, AnyDesk, RustDesk, etc.

## Características

- API RESTful para gestionar conexiones remotas
- Base de datos SQLite para almacenamiento local
- Interfaz web para administrar conexiones
- Documentación de API con Swagger
- Fácil despliegue en IIS

## Tecnologías utilizadas

- ASP.NET Core 9.0
- Entity Framework Core
- SQLite
- HTML, CSS, JavaScript (frontend)
- Swagger/OpenAPI

## Despliegue en IIS

### Requisitos previos

1. Servidor con IIS instalado
2. .NET 9.0 Runtime instalado
3. Permisos de escritura en el directorio de la aplicación

### Pasos para el despliegue

1. **Publicar la aplicación:**
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. **Copiar archivos al servidor:**
   - Copie el contenido de la carpeta `publish` al directorio de su sitio web en IIS

3. **Configurar el sitio en IIS:**
   - Abra el Administrador de IIS
   - Cree un nuevo sitio web o use el sitio predeterminado
   - Apunte la ruta física al directorio donde copió los archivos

4. **Permisos:**
   - Asegúrese de que el grupo `IIS_IUSRS` tenga permisos de lectura y escritura en el directorio
   - El proceso de la aplicación necesita permisos para crear y escribir en la base de datos `paypad.db`

5. **Iniciar el sitio:**
   - Inicie el sitio en IIS
   - Acceda a la aplicación mediante la URL asignada

## Uso de la aplicación

### Acceso a la interfaz web
- Navegue a la raíz de la aplicación (por ejemplo: `http://localhost:8080/`)

### Acceso a la documentación de la API
- Navegue a `/swagger` para acceder a la documentación interactiva de la API

### Endpoints de la API

- `GET /api/PAYPAD` - Obtener todas las conexiones
- `GET /api/PAYPAD/{id}` - Obtener una conexión específica
- `POST /api/PAYPAD` - Crear una nueva conexión
- `PUT /api/PAYPAD/{id}` - Actualizar una conexión existente
- `DELETE /api/PAYPAD/{id}` - Eliminar una conexión

## Estructura de datos

La aplicación almacena la siguiente información para cada conexión:

- Nombre de la máquina
- TeamViewer ID y contraseña
- AnyDesk ID y contraseña
- RustDesk ID y contraseña
- Dirección IP
- Clave de escritorio remoto

## Desarrollo

### Requisitos

- .NET 9.0 SDK
- Visual Studio o Visual Studio Code (opcional)

### Ejecutar en modo desarrollo

```bash
dotnet run
```

La aplicación estará disponible en `http://localhost:5000` por defecto.

### Compilar

```bash
dotnet build
```

## Solución de problemas

### Problemas comunes

1. **Permisos de base de datos:**
   - Asegúrese de que el proceso de IIS tenga permisos de escritura en el directorio de la aplicación

2. **Error 500.30:**
   - Verifique que .NET 9.0 Runtime esté instalado en el servidor

3. **Archivos estáticos no cargan:**
   - Verifique la configuración de MIME types en web.config

## Licencia

Este proyecto es de código abierto y está disponible bajo la licencia MIT.