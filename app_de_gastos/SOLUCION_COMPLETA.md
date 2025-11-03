# ? SOLUCIÓN COMPLETA - app_de_gastos.sln

## ?? ¡Configuración de Solución Completada!

### ?? Estructura de la Solución

La solución `app_de_gastos.sln` ahora contiene ambos proyectos:

```
app_de_gastos.sln
??? Backend\GastosApi\GastosApi.csproj
??? Frontend\GastosApp\GastosApp.csproj
```

### ? Verificación

Para verificar que ambos proyectos están en la solución:

```bash
dotnet sln app_de_gastos.sln list
```

**Resultado esperado:**
```
Proyectos
---------
Backend\GastosApi\GastosApi.csproj
Frontend\GastosApp\GastosApp.csproj
```

### ?? Formas de Ejecutar

#### 1. Visual Studio 2022 (Múltiples proyectos de inicio)

1. Abre `app_de_gastos.sln` en Visual Studio 2022
2. Click derecho en la solución ? **Propiedades**
3. En **Proyectos de inicio comunes** ? Selecciona **Varios proyectos de inicio**
4. Establece ambos proyectos en **Iniciar**:
   - ? GastosApi ? Iniciar
   - ? GastosApp ? Iniciar
5. Click en **Aceptar**
6. Presiona **F5** para ejecutar ambos proyectos simultáneamente

#### 2. Script PowerShell (Recomendado)

```powershell
.\start-app-simple.ps1
```

Este script:
- ? Inicia el Backend en http://localhost:5000
- ? Inicia el Frontend en http://localhost:5001
- ? Abre el navegador automáticamente

#### 3. Línea de Comandos (Compilar solución)

**Restaurar dependencias:**
```bash
dotnet restore app_de_gastos.sln
```

**Compilar toda la solución:**
```bash
dotnet build app_de_gastos.sln
```

**Ejecutar Backend:**
```bash
cd Backend/GastosApi
dotnet run
```

**Ejecutar Frontend (en otra terminal):**
```bash
cd Frontend/GastosApp
dotnet run --urls "http://localhost:5001"
```

### ?? Proyectos Incluidos

#### 1. Backend - GastosApi (.NET 8 Web API)

**Ubicación:** `Backend/GastosApi/`

**Componentes:**
- ? Controllers (Auth, Transacciones, Recomendaciones)
- ? Models (Usuario, Transacción, DTOs)
- ? Services (JWT, Recomendaciones)
- ? Data (DbContext, Migraciones)
- ? SQLite Database
- ? Swagger/OpenAPI

**URL:** http://localhost:5000
**Swagger:** http://localhost:5000/swagger

#### 2. Frontend - GastosApp (Blazor WebAssembly)

**Ubicación:** `Frontend/GastosApp/`

**Componentes:**
- ? Pages (Login, Register, Dashboard, Transacciones, Recomendaciones)
- ? Services (Auth, Transacciones, Recomendaciones)
- ? Shared Components (MainLayout)
- ? CSS personalizado con gradientes
- ? Blazored.LocalStorage

**URL:** http://localhost:5001

### ?? Ventajas de la Solución Unificada

? **Gestión centralizada** de ambos proyectos
? **Compilación simultánea** con un solo comando
? **Debugging conjunto** en Visual Studio
? **Mejor organización** del código
? **Control de versiones** simplificado
? **CI/CD más fácil** de configurar

### ?? Comandos Útiles

```bash
# Ver proyectos en la solución
dotnet sln app_de_gastos.sln list

# Agregar un nuevo proyecto (si fuera necesario)
dotnet sln app_de_gastos.sln add [ruta/al/proyecto.csproj]

# Remover un proyecto
dotnet sln app_de_gastos.sln remove [ruta/al/proyecto.csproj]

# Limpiar la solución
dotnet clean app_de_gastos.sln

# Compilar en modo Release
dotnet build app_de_gastos.sln --configuration Release
```

### ?? Archivos de la Solución

| Archivo | Descripción |
|---------|-------------|
| `app_de_gastos.sln` | Archivo de solución principal |
| `Backend/GastosApi/GastosApi.csproj` | Proyecto del Backend API |
| `Frontend/GastosApp/GastosApp.csproj` | Proyecto del Frontend Blazor |
| `start-app-simple.ps1` | Script de inicio rápido |
| `README.md` | Documentación completa |
| `GUIA_RAPIDA.md` | Guía de usuario |
| `.gitignore` | Archivos ignorados por Git |

### ?? Configuración de Visual Studio

Al abrir la solución en Visual Studio 2022, verás:

```
?? Solución 'app_de_gastos' (2 de 2 proyectos)
  ?? Backend
    ?? GastosApi
      ?? Controllers
      ?? Data
      ?? Models
      ?? Services
      ?? Migrations
      ?? Program.cs
  ?? Frontend
    ?? GastosApp
      ?? Pages
      ?? Services
      ?? Shared
      ?? wwwroot
      ?? App.razor
```

### ?? Propiedades de Proyectos de Inicio

Para configurar múltiples proyectos de inicio en Visual Studio:

1. **Click derecho** en la solución `app_de_gastos`
2. Selecciona **Propiedades**
3. Ve a **Proyectos de inicio comunes**
4. Selecciona **Varios proyectos de inicio**
5. Configura:

| Proyecto | Acción | URL |
|----------|--------|-----|
| GastosApi | Iniciar | http://localhost:5000 |
| GastosApp | Iniciar | http://localhost:5001 |

6. Click **Aceptar**

### ?? Inicio Rápido

**Opción más rápida:**
```powershell
.\start-app-simple.ps1
```

**Con Visual Studio:**
1. Abre `app_de_gastos.sln`
2. Presiona `F5`

**Desde la terminal:**
```bash
# Terminal 1
cd Backend/GastosApi && dotnet run

# Terminal 2
cd Frontend/GastosApp && dotnet run --urls "http://localhost:5001"
```

### ?? Notas Importantes

- ? La base de datos SQLite se crea automáticamente al iniciar el Backend
- ? Las migraciones se aplican automáticamente
- ? El CORS está configurado para permitir comunicación entre puertos
- ? Los tokens JWT duran 7 días
- ? Las contraseñas se encriptan con BCrypt

### ?? Para Desarrolladores

**Agregar una nueva migración:**
```bash
cd Backend/GastosApi
dotnet ef migrations add NombreDeLaMigracion
```

**Aplicar migraciones:**
```bash
cd Backend/GastosApi
dotnet ef database update
```

**Restaurar base de datos:**
```bash
# Elimina el archivo gastos.db y reinicia la aplicación
# Las migraciones se aplicarán automáticamente
```

---

## ? ¡Todo Listo!

La solución `app_de_gastos.sln` está completamente configurada con ambos proyectos (Backend y Frontend).

**Ejecuta:**
```powershell
.\start-app-simple.ps1
```

**Y comienza a gestionar tus finanzas! ????**

---

**Desarrollado con ?? usando .NET 8, Blazor WebAssembly y SQLite**
