# Compila la solución y abre una ventana de PowerShell por cada sede indicada.
# Uso (desde la raíz del repositorio):
#   Todo en una computadora:
#     powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -IniciarRabbit
#     powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Transporte Http
#   Dos computadoras (la 1 tiene RabbitMQ):
#     Computadora 1: powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes LIB,ALA -IniciarRabbit
#     Computadora 2: powershell -ExecutionPolicy Bypass -File scripts\iniciar_sedes.ps1 -Sedes SJO,LIM -RabbitHost <IP de la computadora 1>
param(
    [string[]]$Sedes = @("LIB", "ALA", "SJO", "LIM"),
    [string]$Transporte = "RabbitMQ",
    [string]$RabbitHost = "localhost",
    [string]$RabbitUsuario = "",
    [string]$RabbitContrasena = "",
    [switch]$IniciarRabbit,
    [switch]$SinCompilar
)

# Con -File, PowerShell entrega "LIB,ALA" como un solo texto: se separa por comas.
$listaSedes = @()
foreach ($valor in $Sedes) {
    foreach ($parte in ($valor -split ",")) {
        $codigo = $parte.Trim()
        if ($codigo -ne "") {
            $listaSedes += $codigo.ToUpper()
        }
    }
}
$Sedes = $listaSedes

$raiz = Split-Path -Parent $PSScriptRoot
$proyecto = Join-Path $raiz "src\ConviTEC.Web"
$usaRabbit = $Transporte.ToLower() -eq "rabbitmq"
$rabbitLocal = ($RabbitHost -eq "localhost") -or ($RabbitHost -eq "127.0.0.1")

# Usuario de RabbitMQ: guest solo sirve en la misma máquina; desde otra se usa convitec.
if ($RabbitUsuario -eq "") {
    if ($rabbitLocal) {
        $RabbitUsuario = "guest"
        $RabbitContrasena = "guest"
    }
    else {
        $RabbitUsuario = "convitec"
        $RabbitContrasena = "convitec123"
    }
}

function Show-IpLocal {
    Write-Host "IP de esta computadora (para la otra computadora):" -ForegroundColor Cyan
    $configuraciones = Get-NetIPConfiguration
    foreach ($configuracion in $configuraciones) {
        if (($configuracion.IPv4DefaultGateway -ne $null) -and ($configuracion.NetAdapter.Status -eq "Up")) {
            foreach ($direccion in $configuracion.IPv4Address) {
                Write-Host ("   " + $configuracion.InterfaceAlias + ": " + $direccion.IPAddress) -ForegroundColor Cyan
            }
        }
    }
}

# Arranca el contenedor de RabbitMQ (lo crea si no existe) y el usuario para otras computadoras.
if ($IniciarRabbit -and $usaRabbit) {
    Write-Host "Iniciando RabbitMQ en Docker..."
    docker start rabbitmq 2>$null | Out-Null
    if ($LASTEXITCODE -ne 0) {
        docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management | Out-Null
        if ($LASTEXITCODE -ne 0) {
            Write-Host "No se pudo iniciar RabbitMQ. ¿Está abierto Docker Desktop?" -ForegroundColor Red
            exit 1
        }
    }
    Write-Host "Esperando a que RabbitMQ termine de arrancar..."
    docker exec rabbitmq rabbitmqctl await_startup | Out-Null
    docker exec rabbitmq rabbitmqctl add_user convitec convitec123 2>$null | Out-Null
    docker exec rabbitmq rabbitmqctl set_permissions -p / convitec ".*" ".*" ".*" | Out-Null
    Write-Host "RabbitMQ listo (panel: http://localhost:15672, usuario convitec / convitec123)." -ForegroundColor Green
}

# Si RabbitMQ está en otra computadora, se comprueba que se llegue a él antes de abrir las sedes.
if ($usaRabbit -and ($rabbitLocal -eq $false)) {
    Write-Host "Comprobando conexión con RabbitMQ en $RabbitHost..."
    $llega = Test-NetConnection $RabbitHost -Port 5672 -InformationLevel Quiet -WarningAction SilentlyContinue
    if ($llega -eq $false) {
        Write-Host "No se llega a $RabbitHost en el puerto 5672." -ForegroundColor Red
        Write-Host "Revise: misma red, IP correcta, RabbitMQ encendido y firewall de la otra computadora." -ForegroundColor Red
        exit 1
    }
}

if ($SinCompilar -eq $false) {
    dotnet build (Join-Path $raiz "ConviTEC.sln")
    if ($LASTEXITCODE -ne 0) {
        Write-Host "La compilación falló." -ForegroundColor Red
        exit 1
    }
}

foreach ($sede in $Sedes) {
    $comando = "`$host.UI.RawUI.WindowTitle = 'ConviTEC $sede'; `$env:DOTNET_ROLL_FORWARD = 'Major'; Set-Location `"$raiz`"; " +
        "dotnet run --project `"$proyecto`" --no-build -- --Sede $sede --Transporte $Transporte " +
        "--RabbitMQ:Host $RabbitHost --RabbitMQ:Usuario $RabbitUsuario --RabbitMQ:Contrasena $RabbitContrasena"
    Start-Process powershell -ArgumentList "-NoExit", "-Command", $comando
}

Write-Host ""
Write-Host "Sedes iniciadas: $($Sedes -join ', '). Cada ventana muestra la dirección para abrir en el navegador." -ForegroundColor Green
Show-IpLocal
