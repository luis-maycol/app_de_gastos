# ?? Guía de Despliegue

## Despliegue en Producción

Esta guía te ayudará a publicar la aplicación en producción.

---

## ?? Pre-requisitos

- ? .NET 8 SDK instalado
- ? Servidor con IIS (Windows) o Nginx (Linux)
- ? Certificado SSL (para HTTPS)

---

## ??? Compilar para Producción

### Backend API

```bash
cd Backend/GastosApi
dotnet publish -c Release -o ./publish
```

Esto creará los archivos publicados en `Backend/GastosApi/publish/`

### Frontend Blazor

```bash
cd Frontend/GastosApp
dotnet publish -c Release -o ./publish
```

Esto creará los archivos publicados en `Frontend/GastosApp/publish/`

---

## ?? Despliegue en IIS (Windows Server)

### Backend API

1. **Instalar .NET 8 Runtime en el servidor**
   - Descarga: https://dotnet.microsoft.com/download/dotnet/8.0

2. **Configurar IIS:**
   - Crear un nuevo sitio web
   - Nombre: `GastosApi`
   - Puerto: `5000` o el que prefieras
   - Ruta física: Apuntar a `Backend/GastosApi/publish`

3. **Configurar Application Pool:**
   - Sin código administrado
   - .NET CLR Version: Sin código administrado
   - Identity: ApplicationPoolIdentity

4. **Actualizar appsettings.json en producción:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=C:\\inetpub\\wwwroot\\gastos\\gastos.db"
  },
  "Jwt": {
    "Key": "[GENERA_UNA_CLAVE_SEGURA_AQUI_DE_AL_MENOS_32_CARACTERES]",
    "Issuer": "GastosApi",
    "Audience": "GastosClient"
  }
}
```

### Frontend Blazor

1. **Configurar IIS:**
   - Crear un nuevo sitio web
   - Nombre: `GastosApp`
   - Puerto: `80` (HTTP) o `443` (HTTPS)
   - Ruta física: Apuntar a `Frontend/GastosApp/publish/wwwroot`

2. **Actualizar la URL del Backend:**
   - Editar `Frontend/GastosApp/Program.cs` antes de publicar
   ```csharp
   builder.Services.AddScoped(sp => new HttpClient { 
       BaseAddress = new Uri("https://tudominio.com/api") 
   });
   ```

3. **Configurar MIME Types en IIS:**
   - Agregar extensión: `.wasm`
   - MIME type: `application/wasm`

---

## ?? Despliegue en Linux (Nginx + Systemd)

### Backend API

1. **Crear servicio systemd:**

```bash
sudo nano /etc/systemd/system/gastosapi.service
```

```ini
[Unit]
Description=Gastos API

[Service]
WorkingDirectory=/var/www/gastosapi
ExecStart=/usr/bin/dotnet /var/www/gastosapi/GastosApi.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=gastosapi
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=DOTNET_PRINT_TELEMETRY_MESSAGE=false

[Install]
WantedBy=multi-user.target
```

2. **Habilitar y iniciar:**
```bash
sudo systemctl enable gastosapi
sudo systemctl start gastosapi
sudo systemctl status gastosapi
```

3. **Configurar Nginx como reverse proxy:**

```nginx
server {
    listen 80;
    server_name api.tudominio.com;

    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### Frontend Blazor

```nginx
server {
    listen 80;
    server_name tudominio.com;
    root /var/www/gastosapp/wwwroot;
    index index.html;

    location / {
        try_files $uri $uri/ /index.html =404;
    }

    # Configurar MIME types para Blazor
    types {
        application/wasm wasm;
    }
}
```

---

## ?? Configuración de Seguridad

### 1. HTTPS con Let's Encrypt

```bash
sudo apt install certbot python3-certbot-nginx
sudo certbot --nginx -d tudominio.com -d api.tudominio.com
```

### 2. Generar clave JWT segura

```bash
openssl rand -base64 64
```

Usar esta clave en `appsettings.json`

### 3. Configurar CORS en producción

En `Backend/GastosApi/Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins("https://tudominio.com")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Usar en producción
app.UseCors("Production");
```

---

## ?? Despliegue con Docker

### Backend Dockerfile

```dockerfile
# Backend/GastosApi/Dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["GastosApi.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "GastosApi.dll"]
```

### Frontend Dockerfile

```dockerfile
# Frontend/GastosApp/Dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["GastosApp.csproj", "./"]
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM nginx:alpine AS final
WORKDIR /usr/share/nginx/html
COPY --from=build /app/publish/wwwroot .
COPY nginx.conf /etc/nginx/nginx.conf
```

### Docker Compose

```yaml
# docker-compose.yml
version: '3.8'

services:
  api:
    build:
      context: ./Backend/GastosApi
      dockerfile: Dockerfile
    ports:
      - "5000:5000"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
    volumes:
      - ./data:/app/data
    restart: always

  web:
    build:
      context: ./Frontend/GastosApp
      dockerfile: Dockerfile
    ports:
      - "80:80"
    depends_on:
      - api
    restart: always
```

**Ejecutar:**
```bash
docker-compose up -d
```

---

## ?? Despliegue en Azure

### Backend (Azure App Service)

```bash
# Login a Azure
az login

# Crear resource group
az group create --name GastosRG --location eastus

# Crear App Service plan
az appservice plan create --name GastosPlan --resource-group GastosRG --sku B1 --is-linux

# Crear Web App para API
az webapp create --resource-group GastosRG --plan GastosPlan --name gastosapi-unique --runtime "DOTNETCORE:8.0"

# Publicar desde Visual Studio o CLI
cd Backend/GastosApi
az webapp up --name gastosapi-unique --resource-group GastosRG
```

### Frontend (Azure Static Web Apps)

```bash
# Crear Static Web App
az staticwebapp create --name gastos-frontend --resource-group GastosRG --source Frontend/GastosApp --location eastus2

# Publicar
cd Frontend/GastosApp
dotnet publish -c Release
# Subir el contenido de publish/wwwroot a Azure Portal
```

---

## ?? Configuración Post-Despliegue

### 1. Verificar Base de Datos

```bash
# Verificar que gastos.db se creó correctamente
# Verificar permisos de escritura en la carpeta
```

### 2. Configurar Variables de Entorno

**Producción:**
```bash
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=Data Source=/path/to/gastos.db
Jwt__Key=TU_CLAVE_SEGURA_AQUI
```

### 3. Probar Endpoints

```bash
# Test de health
curl https://api.tudominio.com/swagger

# Test de login
curl -X POST https://api.tudominio.com/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@test.com","password":"test123"}'
```

---

## ?? Monitoreo

### Logs en Linux

```bash
# Ver logs del API
sudo journalctl -u gastosapi -f

# Ver logs de Nginx
sudo tail -f /var/log/nginx/error.log
```

### Logs en Windows (IIS)

- Event Viewer ? Windows Logs ? Application
- IIS Logs: `C:\inetpub\logs\LogFiles`

---

## ?? Actualización de la Aplicación

### Proceso de actualización:

1. **Backup de la base de datos:**
```bash
cp gastos.db gastos.db.backup
```

2. **Compilar nueva versión:**
```bash
dotnet publish -c Release
```

3. **Detener servicios:**
```bash
# Linux
sudo systemctl stop gastosapi

# Windows IIS
Stop-Website -Name "GastosApi"
```

4. **Copiar archivos nuevos**

5. **Iniciar servicios:**
```bash
# Linux
sudo systemctl start gastosapi

# Windows IIS
Start-Website -Name "GastosApi"
```

---

## ?? Checklist de Despliegue

- [ ] Backend compilado en modo Release
- [ ] Frontend compilado en modo Release
- [ ] URL del API actualizada en Frontend
- [ ] Clave JWT segura generada
- [ ] CORS configurado para dominio de producción
- [ ] HTTPS configurado con certificado válido
- [ ] Base de datos con permisos correctos
- [ ] Variables de entorno configuradas
- [ ] Logs de aplicación funcionando
- [ ] Endpoints testeados
- [ ] Backup de base de datos configurado

---

## ?? Solución de Problemas Comunes

### Error: Base de datos no se puede escribir
```bash
# Linux
sudo chown www-data:www-data /path/to/gastos.db
sudo chmod 664 /path/to/gastos.db
```

### Error: CORS bloqueado
- Verificar que el dominio frontend esté en la lista de CORS
- Verificar que HTTPS esté configurado correctamente

### Error 502 Bad Gateway (Nginx)
```bash
# Verificar que el servicio esté corriendo
sudo systemctl status gastosapi

# Verificar logs
sudo journalctl -u gastosapi -n 50
```

---

## ?? Recursos Adicionales

- [Documentación oficial de .NET](https://docs.microsoft.com/dotnet)
- [Guía de Blazor](https://docs.microsoft.com/aspnet/core/blazor)
- [Azure App Service](https://azure.microsoft.com/services/app-service/)
- [Docker Documentation](https://docs.docker.com/)

---

**¡Tu aplicación está lista para producción!** ??

