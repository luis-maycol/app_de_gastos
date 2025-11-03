# ?? Gestión de Gastos - Aplicación Web

Una aplicación completa de gestión financiera personal que permite registrar ingresos y egresos, categorizarlos y recibir recomendaciones automáticas de ahorro basadas en tus hábitos financieros.

## ?? Características

- ? **Autenticación de usuarios** con JWT
- ?? **Registro de transacciones** (ingresos y egresos)
- ?? **Categorización** de gastos
- ?? **Recomendaciones automáticas** de ahorro personalizadas
- ?? **Dashboard** con estadísticas financieras
- ?? **Interfaz moderna y responsive**
- ?? Compatible con dispositivos móviles

## ??? Tecnologías

### Backend
- **.NET 8 Web API**
- **Entity Framework Core**
- **SQLite** como base de datos
- **JWT** para autenticación
- **BCrypt** para encriptación de contraseñas
- **Swagger** para documentación de API

### Frontend
- **Blazor WebAssembly**
- **CSS personalizado** con gradientes modernos
- **Blazored.LocalStorage** para persistencia local

## ?? Inicio Rápido

### Prerrequisitos
- .NET 8 SDK instalado
- PowerShell (incluido en Windows)
- (Opcional) Visual Studio 2022 o Visual Studio Code

### Opción 1: Visual Studio 2022

1. Abre el archivo `app_de_gastos.sln` con Visual Studio 2022
2. Ambos proyectos (Backend y Frontend) estarán cargados en la solución
3. Para ejecutar ambos simultáneamente:
   - Click derecho en la solución ? Propiedades ? Proyectos de inicio
   - Selecciona "Varios proyectos de inicio"
   - Establece GastosApi y GastosApp en "Iniciar"
   - Click en Aceptar y presiona F5

### Opción 2: Script Automático (Recomendado para PowerShell)

Ejecuta el script PowerShell que inicia ambas aplicaciones automáticamente:

```powershell
.\start-app-simple.ps1
```

Esto abrirá:
- Backend en `http://localhost:5000`
- Frontend en `http://localhost:5001`
- El navegador se abrirá automáticamente

### Opción 3: Manual

#### Backend
```bash
cd Backend/GastosApi
dotnet restore
dotnet run
```

#### Frontend (en otra terminal)
```bash
cd Frontend/GastosApp
dotnet restore
dotnet run --urls "http://localhost:5001"
```

### Opción 4: Compilar toda la solución

```bash
# Compilar ambos proyectos
dotnet build app_de_gastos.sln

# Restaurar dependencias
dotnet restore app_de_gastos.sln
```

## ?? Uso de la Aplicación

1. **Registro**: Crea una cuenta con tu nombre, email y contraseña
2. **Login**: Inicia sesión con tus credenciales
3. **Dashboard**: Visualiza tu resumen financiero
4. **Transacciones**: Agrega, edita o elimina ingresos y egresos
5. **Recomendaciones**: Recibe consejos personalizados de ahorro

## ?? Categorías Disponibles

### Ingresos
- Salario
- Freelance
- Inversiones
- Otros

### Egresos
- Vivienda
- Alimentación
- Transporte
- Entretenimiento
- Servicios
- Salud
- Educación
- Ropa
- Deudas
- Otros

## ?? Sistema de Recomendaciones

La aplicación analiza tus hábitos financieros y proporciona:

- **Tasa de ahorro**: Basada en la regla 50/30/20
- **Análisis por categoría**: Compara tus gastos con límites recomendados
- **Alertas personalizadas**: Categorías que superan el porcentaje ideal
- **Consejos financieros**: Tips para mejorar tu salud financiera

### Límites Recomendados por Categoría

| Categoría | Recomendado | Máximo |
|-----------|-------------|---------|
| Vivienda | 30% | 40% |
| Alimentación | 15% | 20% |
| Transporte | 10% | 15% |
| Entretenimiento | 5% | 10% |
| Servicios | 10% | 15% |
| Salud | 5% | 10% |
| Deudas | 10% | 20% |

## ?? Seguridad

- Contraseñas encriptadas con BCrypt
- Autenticación JWT con tokens de 7 días
- Validación de usuarios en cada petición
- Datos aislados por usuario

## ?? Estructura del Proyecto

```
app_de_gastos/
??? app_de_gastos.sln          # Archivo de solución que contiene ambos proyectos
??? Backend/
?   ??? GastosApi/
?       ??? Controllers/
?       ?   ??? AuthController.cs
?       ?   ??? TransaccionesController.cs
?       ?   ??? RecomendacionesController.cs
?       ??? Data/
?       ?   ??? AppDbContext.cs
?       ??? Models/
?       ?   ??? Models.cs
?       ??? Services/
?       ?   ??? JwtService.cs
?       ?   ??? RecomendacionService.cs
?       ??? Migrations/
?       ??? Program.cs
?       ??? GastosApi.csproj
?
??? Frontend/
?   ??? GastosApp/
?       ??? Pages/
?       ?   ??? Index.razor
?       ?   ??? Login.razor
?       ?   ??? Register.razor
?       ?   ??? Transacciones.razor
?       ?   ??? Recomendaciones.razor
?       ??? Services/
?       ?   ??? AuthService.cs
?       ?   ??? TransaccionService.cs
?       ?   ??? RecomendacionService.cs
?       ??? Shared/
?       ?   ??? MainLayout.razor
?       ??? wwwroot/
?       ?   ??? index.html
?       ?   ??? css/
?       ?       ??? app.css
?       ??? GastosApp.csproj
?
??? start-app-simple.ps1       # Script para iniciar ambas apps
??? README.md                  # Este archivo
??? GUIA_RAPIDA.md            # Guía rápida de usuario
??? .gitignore                # Archivos ignorados por Git
```

## ?? API Endpoints

### Autenticación
- `POST /api/auth/register` - Registrar usuario
- `POST /api/auth/login` - Iniciar sesión

### Transacciones
- `GET /api/transacciones` - Obtener todas las transacciones
- `GET /api/transacciones/{id}` - Obtener transacción por ID
- `POST /api/transacciones` - Crear transacción
- `PUT /api/transacciones/{id}` - Actualizar transacción
- `DELETE /api/transacciones/{id}` - Eliminar transacción

### Recomendaciones
- `GET /api/recomendaciones?meses={n}` - Obtener resumen y recomendaciones

## ?? Paleta de Colores

- Primario: `#667eea` (Azul/Púrpura)
- Secundario: `#764ba2` (Púrpura)
- Éxito: `#48bb78` (Verde)
- Peligro: `#f56565` (Rojo)
- Advertencia: `#ed8936` (Naranja)

## ?? Base de Datos

La aplicación utiliza SQLite con las siguientes tablas:

### Usuarios
- Id (PK)
- Nombre
- Email (Unique)
- PasswordHash
- FechaRegistro

### Transacciones
- Id (PK)
- UsuarioId (FK)
- Tipo (Ingreso/Egreso)
- Monto
- Categoria
- Descripcion
- Fecha

## ?? Contribuir

Las contribuciones son bienvenidas. Para cambios importantes:

1. Fork el proyecto
2. Crea una rama para tu característica
3. Commit tus cambios
4. Push a la rama
5. Abre un Pull Request

## ?? Licencia

Este proyecto es de código abierto y está disponible bajo la licencia MIT.

## ????? Autor

Desarrollado con ?? usando .NET y Blazor

## ?? Soporte

Si encuentras algún problema o tienes sugerencias:
- Abre un issue en GitHub
- Revisa la documentación de Swagger en `/swagger`

---

**¡Disfruta gestionando tus finanzas! ????**
