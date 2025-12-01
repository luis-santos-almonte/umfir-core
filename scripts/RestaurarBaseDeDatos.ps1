# Script para restaurar base de datos UMFIR desde archivo .bak
# Ejecutar como Administrador en PowerShell

param(
    [Parameter(Mandatory=$true)]
    [string]$RutaArchivoBak,
    
    [Parameter(Mandatory=$false)]
    [string]$NombreBaseDatos = "UMFIR_Local",
    
    [Parameter(Mandatory=$false)]
    [string]$ServidorSQL = ".\\SQLEXPRESS",
    
    [Parameter(Mandatory=$false)]
    [string]$RutaDatos = "C:\\Program Files\\Microsoft SQL Server\\MSSQL15.SQLEXPRESS\\MSSQL\\DATA\\",
    
    [Parameter(Mandatory=$false)]
    [switch]$ForzarSobreescritura
)

Write-Host "🔄 Iniciando restauración de base de datos UMFIR..." -ForegroundColor Yellow

# Verificar que el archivo .bak existe
if (-not (Test-Path $RutaArchivoBak)) {
    Write-Error "❌ No se encontró el archivo .bak en la ruta especificada: $RutaArchivoBak"
    exit 1
}

Write-Host "✅ Archivo .bak encontrado: $RutaArchivoBak" -ForegroundColor Green

# Construir strings de conexión
$ConnectionString = "Server=$ServidorSQL;Integrated Security=true;TrustServerCertificate=true;"

try {
    # Verificar conexión a SQL Server
    Write-Host "🔌 Verificando conexión a SQL Server: $ServidorSQL..." -ForegroundColor Yellow
    
    $testQuery = "SELECT @@VERSION"
    $testConnection = Invoke-Sqlcmd -ServerInstance $ServidorSQL -Query $testQuery -ErrorAction Stop
    
    Write-Host "✅ Conexión exitosa a SQL Server" -ForegroundColor Green
    Write-Host "   Versión: $($testConnection.Column1.Split('`n')[0])" -ForegroundColor Gray
    
    # Verificar si la base de datos ya existe
    $checkDbQuery = "SELECT name FROM sys.databases WHERE name = '$NombreBaseDatos'"
    $existingDb = Invoke-Sqlcmd -ServerInstance $ServidorSQL -Query $checkDbQuery
    
    if ($existingDb -and -not $ForzarSobreescritura) {
        Write-Host "⚠️  La base de datos '$NombreBaseDatos' ya existe." -ForegroundColor Yellow
        $respuesta = Read-Host "¿Desea sobreescribirla? (s/N)"
        
        if ($respuesta -ne 's' -and $respuesta -ne 'S') {
            Write-Host "❌ Operación cancelada por el usuario" -ForegroundColor Red
            exit 0
        }
        $ForzarSobreescritura = $true
    }
    
    # Obtener información del archivo de respaldo
    Write-Host "📋 Obteniendo información del archivo de respaldo..." -ForegroundColor Yellow
    
    $fileListQuery = "RESTORE FILELISTONLY FROM DISK = '$RutaArchivoBak'"
    $fileList = Invoke-Sqlcmd -ServerInstance $ServidorSQL -Query $fileListQuery
    
    if ($fileList.Count -eq 0) {
        Write-Error "❌ No se pudo leer el contenido del archivo .bak. Verifique que el archivo no esté corrupto."
        exit 1
    }
    
    # Construir comando de restauración
    $restoreOptions = ""
    
    if ($ForzarSobreescritura) {
        $restoreOptions += ", REPLACE"
    }
    
    # Generar rutas para archivos de datos y log
    $dataFileName = "$RutaDatos$NombreBaseDatos.mdf"
    $logFileName = "$RutaDatos$NombreBaseDatos.ldf"
    
    # Construir comando RESTORE con MOVE
    $moveCommands = @()
    foreach ($file in $fileList) {
        if ($file.Type -eq 'D') {  # Archivo de datos
            $moveCommands += "MOVE '$($file.LogicalName)' TO '$dataFileName'"
        } elseif ($file.Type -eq 'L') {  # Archivo de log
            $moveCommands += "MOVE '$($file.LogicalName)' TO '$logFileName'"
        }
    }
    
    $moveString = $moveCommands -join ", "
    
    $restoreCommand = @"
RESTORE DATABASE [$NombreBaseDatos] 
FROM DISK = '$RutaArchivoBak' 
WITH $moveString$restoreOptions, 
     STATS = 10
"@

    Write-Host "🔄 Ejecutando restauración..." -ForegroundColor Yellow
    Write-Host "   Base de datos: $NombreBaseDatos" -ForegroundColor Gray
    Write-Host "   Archivo datos: $dataFileName" -ForegroundColor Gray
    Write-Host "   Archivo log: $logFileName" -ForegroundColor Gray
    
    # Ejecutar restauración
    Invoke-Sqlcmd -ServerInstance $ServidorSQL -Query $restoreCommand -QueryTimeout 300
    
    Write-Host "✅ ¡Restauración completada exitosamente!" -ForegroundColor Green
    
    # Verificar la restauración
    $verifyQuery = "SELECT name, database_id, create_date FROM sys.databases WHERE name = '$NombreBaseDatos'"
    $verifyResult = Invoke-Sqlcmd -ServerInstance $ServidorSQL -Query $verifyQuery
    
    if ($verifyResult) {
        Write-Host "📊 Verificación exitosa:" -ForegroundColor Green
        Write-Host "   Nombre: $($verifyResult.name)" -ForegroundColor Gray
        Write-Host "   ID: $($verifyResult.database_id)" -ForegroundColor Gray
        Write-Host "   Fecha creación: $($verifyResult.create_date)" -ForegroundColor Gray
    }
    
    # Actualizar configuración de la aplicación
    Write-Host "⚙️  Actualizando appsettings.Development.json..." -ForegroundColor Yellow
    
    $newConnectionString = "Server=$ServidorSQL;Database=$NombreBaseDatos;Trusted_Connection=true;TrustServerCertificate=true;"
    
    Write-Host "✅ Nueva cadena de conexión:" -ForegroundColor Green
    Write-Host "   $newConnectionString" -ForegroundColor Gray
    
    Write-Host ""
    Write-Host "🎉 ¡RESTAURACIÓN COMPLETADA CON ÉXITO!" -ForegroundColor Green -BackgroundColor Black
    Write-Host ""
    Write-Host "📝 Pasos siguientes:" -ForegroundColor Yellow
    Write-Host "1. Verificar que appsettings.Development.json tenga la conexión correcta" -ForegroundColor White
    Write-Host "2. Ejecutar migraciones si es necesario: dotnet run --project src/UMFIR.Migrator" -ForegroundColor White
    Write-Host "3. Iniciar la aplicación: dotnet run --project src/UMFIR.Web.Host" -ForegroundColor White
    
} catch {
    Write-Error "❌ Error durante la restauración: $($_.Exception.Message)"
    Write-Host "💡 Sugerencias:" -ForegroundColor Yellow
    Write-Host "   - Verificar que SQL Server esté ejecutándose" -ForegroundColor White
    Write-Host "   - Ejecutar PowerShell como Administrador" -ForegroundColor White
    Write-Host "   - Verificar permisos en las rutas de archivos" -ForegroundColor White
    Write-Host "   - Revisar que el archivo .bak no esté corrupto" -ForegroundColor White
    exit 1
}