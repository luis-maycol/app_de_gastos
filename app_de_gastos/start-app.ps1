# Script para iniciar Backend y Frontend simultáneamente

Write-Host "?? Iniciando aplicación de Gestión de Gastos..." -ForegroundColor Cyan
Write-Host ""

# Función para verificar si un puerto está en uso
function Test-Port {
    param($Port)
    $connection = Test-NetConnection -ComputerName localhost -Port $Port -InformationLevel Quiet -WarningAction SilentlyContinue
    return $connection
}

# Verificar puertos
Write-Host "?? Verificando puertos disponibles..." -ForegroundColor Yellow

if (Test-Port 5000) {
    Write-Host "??  El puerto 5000 ya está en uso. Por favor cierra la aplicación que lo esté usando." -ForegroundColor Red
    Write-Host "Presiona cualquier tecla para salir..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit
}

if (Test-Port 5001) {
    Write-Host "??  El puerto 5001 ya está en uso. Por favor cierra la aplicación que lo esté usando." -ForegroundColor Red
    Write-Host "Presiona cualquier tecla para salir..."
    $null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
    exit
}

Write-Host "? Puertos disponibles" -ForegroundColor Green
Write-Host ""

# Iniciar Backend
Write-Host "?? Iniciando Backend API (http://localhost:5000)..." -ForegroundColor Magenta
$backendJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD
    Set-Location Backend/GastosApi
    dotnet run
}

# Esperar un poco para que el backend inicie
Start-Sleep -Seconds 3

# Iniciar Frontend
Write-Host "?? Iniciando Frontend Blazor (http://localhost:5001)..." -ForegroundColor Magenta
$frontendJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD
    Set-Location Frontend/GastosApp
    dotnet run --urls "http://localhost:5001"
}

Write-Host ""
Write-Host "? ¡Aplicación iniciada correctamente!" -ForegroundColor Green
Write-Host ""
Write-Host "?? URLs disponibles:" -ForegroundColor Cyan
Write-Host "   Backend API:  http://localhost:5000/swagger" -ForegroundColor White
Write-Host "   Frontend:     http://localhost:5001" -ForegroundColor White
Write-Host ""
Write-Host "?? El navegador se abrirá automáticamente en unos segundos..." -ForegroundColor Yellow
Write-Host ""

# Esperar a que los servicios estén listos
Start-Sleep -Seconds 5

# Abrir el navegador
Start-Process "http://localhost:5001"

Write-Host "??  Presiona Ctrl+C para detener ambas aplicaciones" -ForegroundColor Yellow
Write-Host ""
Write-Host "?? Logs en tiempo real:" -ForegroundColor Cyan
Write-Host "----------------------------------------" -ForegroundColor Gray

# Función para mostrar logs
try {
    while ($true) {
        $backendOutput = Receive-Job -Job $backendJob
        $frontendOutput = Receive-Job -Job $frontendJob
        
        if ($backendOutput) {
            Write-Host "[BACKEND] " -ForegroundColor Magenta -NoNewline
            Write-Host $backendOutput
        }
        
        if ($frontendOutput) {
            Write-Host "[FRONTEND] " -ForegroundColor Blue -NoNewline
            Write-Host $frontendOutput
        }
        
        # Verificar si los jobs están corriendo
        if ($backendJob.State -eq "Failed" -or $frontendJob.State -eq "Failed") {
            Write-Host ""
            Write-Host "? Error: Una de las aplicaciones falló" -ForegroundColor Red
            break
        }
        
        Start-Sleep -Milliseconds 500
    }
}
finally {
    Write-Host ""
    Write-Host "?? Deteniendo aplicaciones..." -ForegroundColor Yellow
    
    # Detener los jobs
    Stop-Job -Job $backendJob, $frontendJob
    Remove-Job -Job $backendJob, $frontendJob
    
    Write-Host "? Aplicaciones detenidas correctamente" -ForegroundColor Green
}
