# 🔧 Configuración Local UMFIR Backend

## 📋 Pasos para configurar el backend con tu archivo .bak

### 1. Prerequisitos
- SQL Server o SQL Server Express instalado
- PowerShell con SqlServer module instalado
- Archivo .bak de la base de datos UMFIR

### 2. Instalar SQL Server Module (si no está instalado)
```powershell
# Ejecutar en PowerShell como Administrador
Install-Module -Name SqlServer -Force -AllowClobber
```

### 3. Restaurar Base de Datos

#### Opción A: Usar el script automatizado (RECOMENDADO)
```powershell
# Ejecutar en PowerShell como Administrador desde la carpeta del proyecto
.\scripts\RestaurarBaseDeDatos.ps1 -RutaArchivoBak "C:\Ruta\A\Tu\Archivo\UMFIR.bak"

# Con parámetros personalizados:
.\scripts\RestaurarBaseDeDatos.ps1 -RutaArchivoBak "C:\Backup\UMFIR.bak" -NombreBaseDatos "UMFIR_Local" -ServidorSQL "localhost" -ForzarSobreescritura
```

#### Opción B: Restaurar manualmente en SQL Server Management Studio (SSMS)
1. Abrir SSMS
2. Conectarse a tu instancia de SQL Server
3. Clic derecho en "Databases" → "Restore Database"
4. Seleccionar "Device" y buscar tu archivo .bak
5. Cambiar el nombre de la base de datos a `UMFIR_Local`
6. En "Options", marcar "Overwrite the existing database" si aplica
7. Hacer clic en "OK"

### 4. Configurar Connection String

El archivo `appsettings.Development.json` ya está configurado con varias opciones:

```json
{
  "ConnectionStrings": {
    "Default": "Server=.\\SQLEXPRESS;Database=UMFIR_Local;Trusted_Connection=true;TrustServerCertificate=true;",
    "LocalServer": "Server=localhost;Database=UMFIR_Local;Trusted_Connection=true;TrustServerCertificate=true;",
    "LocalServerWithAuth": "Server=localhost;Database=UMFIR_Local;User Id=sa;Password=YourPassword;TrustServerCertificate=true;"
  }
}
```

**Selecciona la cadena de conexión apropiada según tu configuración:**

- **SQL Server Express con Windows Auth**: Usar `Default`
- **SQL Server local con Windows Auth**: Usar `LocalServer`  
- **SQL Server con autenticación SQL**: Usar `LocalServerWithAuth` (actualizar password)

### 5. Ejecutar Migraciones (si es necesario)

```bash
# Desde la carpeta raíz del backend
dotnet run --project src/UMFIR.Migrator
```

### 6. Iniciar la Aplicación

```bash
# Desde la carpeta raíz del backend
dotnet run --project src/UMFIR.Web.Host --environment Development
```

### 7. Verificar Funcionamiento

La aplicación debería iniciarse en:
- **Backend API**: `https://localhost:44311`
- **Swagger**: `https://localhost:44311/swagger`

Probar estos endpoints:
- `GET https://localhost:44311/api/services/app/CuentasPorCobrar/getDashboard`
- `GET https://localhost:44311/api/services/app/Paciente/getPatientDocuments?patientId=1`

## 🔍 Solución de Problemas

### Error de conexión a la base de datos
```
Cannot connect to SQL Server
```
**Solución**: 
1. Verificar que SQL Server esté ejecutándose
2. Confirmar el nombre de la instancia (puede ser `SQLEXPRESS`, `MSSQLSERVER`, etc.)
3. Actualizar la cadena de conexión en `appsettings.Development.json`

### Error de permisos
```
User does not have permission to perform this action
```
**Solución**:
1. Ejecutar PowerShell como Administrador
2. Verificar permisos de usuario en SQL Server
3. Usar autenticación de Windows si es posible

### La base de datos ya existe
```
Database 'UMFIR_Local' already exists
```
**Solución**:
1. Usar el parámetro `-ForzarSobreescritura` en el script
2. O eliminar manualmente la base de datos existente en SSMS

### Error de rutas de archivos
```
Cannot access path
```
**Solución**:
1. Verificar que la ruta al archivo .bak sea correcta
2. Verificar permisos de lectura en el archivo .bak
3. Copiar el archivo .bak a una ubicación con permisos completos

## 📝 Notas Importantes

1. **Entorno de Desarrollo**: El archivo `appsettings.Development.json` solo se usa en modo Development
2. **Seguridad**: Las credenciales de desarrollo no deben usarse en producción
3. **Backup**: Hacer backup de tu configuración actual antes de restaurar
4. **Puerto**: La aplicación usa puerto 44311 por defecto
5. **CORS**: Configurado para funcionar con frontend en localhost:4200

## 🚀 Comandos Rápidos

```bash
# Restaurar DB + Iniciar aplicación
.\scripts\RestaurarBaseDeDatos.ps1 -RutaArchivoBak "C:\Tu\Archivo.bak"
dotnet run --project src/UMFIR.Web.Host --environment Development

# Solo iniciar (si la DB ya está configurada)
dotnet run --project src/UMFIR.Web.Host --environment Development

# Ver logs en tiempo real
dotnet run --project src/UMFIR.Web.Host --environment Development --verbosity normal
```