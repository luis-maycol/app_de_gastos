# Script simplificado para iniciar Backend y Frontend

Write-Host "?? Iniciando Gestión de Gastos..." -ForegroundColor Cyan
Write-Host ""

# Iniciar Backend en una nueva ventana
Write-Host "?? Iniciando Backend API..." -ForegroundColor Magenta
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\Backend\GastosApi'; Write-Host '?? Backend API corriendo en http://localhost:5000' -ForegroundColor Green; dotnet run"

Start-Sleep -Seconds 3

# Iniciar Frontend en una nueva ventana
Write-Host "?? Iniciando Frontend Blazor..." -ForegroundColor Blue
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\Frontend\GastosApp'; Write-Host '?? Frontend corriendo en http://localhost:5001' -ForegroundColor Green; dotnet run --urls 'http://localhost:5001'"

Start-Sleep -Seconds 5

# Abrir el navegador
Write-Host "?? Abriendo navegador..." -ForegroundColor Yellow
Start-Process "http://localhost:5001"

Write-Host ""
Write-Host "? ¡Aplicación iniciada!" -ForegroundColor Green
Write-Host ""
Write-Host "?? URLs:" -ForegroundColor Cyan
Write-Host "   Backend:  http://localhost:5000/swagger" -ForegroundColor White
Write-Host "   Frontend: http://localhost:5001" -ForegroundColor White
Write-Host ""
Write-Host "Para detener: Cierra las ventanas del Backend y Frontend" -ForegroundColor Yellow
