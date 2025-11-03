# ?? Guía Rápida de Inicio

## Instalación y Ejecución

### Método 1: Usando el Script (RECOMENDADO)

1. Abre PowerShell en la carpeta del proyecto
2. Ejecuta el script:
   ```powershell
   .\start-app-simple.ps1
   ```
3. ¡Listo! El navegador se abrirá automáticamente en `http://localhost:5001`

### Método 2: Manual

**Terminal 1 - Backend:**
```bash
cd Backend/GastosApi
dotnet run
```

**Terminal 2 - Frontend:**
```bash
cd Frontend/GastosApp
dotnet run --urls "http://localhost:5001"
```

## ?? Primeros Pasos

### 1?? Registro de Usuario
- Ve a la página de registro
- Ingresa tu nombre, email y contraseña
- Haz clic en "Registrarse"

### 2?? Agregar Transacciones

**Ingresos:**
- Ve a "Transacciones"
- Selecciona "Ingreso" como tipo
- Elige categoría (Salario, Freelance, etc.)
- Ingresa el monto y descripción
- Haz clic en "Agregar"

**Egresos:**
- Selecciona "Egreso" como tipo
- Elige la categoría apropiada (Vivienda, Alimentación, etc.)
- Ingresa monto y descripción
- Haz clic en "Agregar"

### 3?? Ver Dashboard
- El dashboard muestra tu resumen financiero:
  - Total de ingresos
  - Total de egresos
  - Balance actual
  - Últimas 5 transacciones
  - Primeras recomendaciones

### 4?? Recomendaciones
- Ve a la sección "Recomendaciones"
- Selecciona el período de análisis (1, 3, 6 o 12 meses)
- Revisa:
  - Tu tasa de ahorro
  - Recomendaciones personalizadas por categoría
  - Distribución de gastos
  - Consejos financieros

## ?? Consejos de Uso

### Categorías Recomendadas

**Para Ingresos:**
- Salario: Ingreso fijo mensual
- Freelance: Trabajos independientes
- Inversiones: Rendimientos de inversiones
- Otros: Otros ingresos ocasionales

**Para Egresos:**
- Vivienda: Alquiler, hipoteca, mantenimiento
- Alimentación: Supermercado, restaurantes
- Transporte: Gasolina, transporte público, mantenimiento vehículo
- Entretenimiento: Cine, juegos, salidas
- Servicios: Luz, agua, internet, teléfono
- Salud: Consultas médicas, medicinas, seguro
- Educación: Cursos, libros, universidad
- Ropa: Vestuario y calzado
- Deudas: Pagos de préstamos y tarjetas de crédito

### Límites Recomendados

| Categoría | % Ideal | % Máximo |
|-----------|---------|----------|
| Vivienda | 30% | 40% |
| Alimentación | 15% | 20% |
| Ahorro | 20% | - |

### Funcionalidades

? **Editar Transacción:**
- Haz clic en el botón ?? de la transacción
- Modifica los datos
- Haz clic en "Actualizar"

? **Eliminar Transacción:**
- Haz clic en el botón ??? de la transacción
- Confirma la eliminación

? **Filtrar por Período:**
- En la sección de Recomendaciones
- Cambia el selector de período
- Los análisis se actualizan automáticamente

## ?? Interpretación de Recomendaciones

### Niveles de Alerta

?? **Verde (Success):** ¡Excelente! Estás dentro de los límites recomendados

?? **Amarillo (Warning):** Atención, estás cerca del límite recomendado

?? **Rojo (Danger):** ?? Necesitas reducir gastos en esta categoría

### Tasa de Ahorro

- **Mayor a 20%:** ? ¡Excelente gestión financiera!
- **10-20%:** ?? Bien, pero puedes mejorar
- **Menor a 10%:** ?? Necesitas aumentar tu ahorro

## ?? Seguridad

- Tu contraseña está encriptada con BCrypt
- Las sesiones duran 7 días
- Cada usuario solo ve sus propios datos
- Los datos se almacenan localmente en SQLite

## ? Solución de Problemas

**La aplicación no inicia:**
- Verifica que tengas .NET 8 SDK instalado
- Revisa que los puertos 5000 y 5001 estén disponibles

**No veo mis transacciones:**
- Verifica que estés logueado
- Refresca la página (F5)

**Las recomendaciones no aparecen:**
- Asegúrate de tener al menos 1 ingreso y 1 egreso registrados
- Verifica el período seleccionado

## ?? API Swagger

Puedes explorar la API en:
`http://localhost:5000/swagger`

## ?? Soporte

Si encuentras problemas:
1. Revisa esta guía
2. Consulta el README.md completo
3. Verifica los logs en las consolas del Backend y Frontend

---

**¡Comienza a gestionar tus finanzas de manera inteligente! ??**
