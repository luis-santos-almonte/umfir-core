-- Script de PostgreSQL para crear las nuevas tablas del ERP de Seguros Médicos
-- Ejecutar después de tener la base de datos UMFIR creada
-- Compatible con Entity Framework Core

-- 1. Actualizar tabla Paciente con nuevos campos
ALTER TABLE "Paciente" 
ADD COLUMN IF NOT EXISTS "numeroInternoHabilitado" varchar(50),
ADD COLUMN IF NOT EXISTS "EstadoCivil" varchar(50),
ADD COLUMN IF NOT EXISTS "Ocupacion" varchar(100),
ADD COLUMN IF NOT EXISTS "EmpleadorActual" varchar(150),
ADD COLUMN IF NOT EXISTS "ContactoEmergenciaNombre" varchar(100),
ADD COLUMN IF NOT EXISTS "ContactoEmergenciaTelefono" varchar(20),
ADD COLUMN IF NOT EXISTS "ContactoEmergenciaRelacion" varchar(50),
ADD COLUMN IF NOT EXISTS "CodigoPostal" varchar(20),
ADD COLUMN IF NOT EXISTS "Ciudad" varchar(100),
ADD COLUMN IF NOT EXISTS "Provincia" varchar(100),
ADD COLUMN IF NOT EXISTS "Pais" varchar(100) DEFAULT 'República Dominicana',
ADD COLUMN IF NOT EXISTS "TelefonoAlternativo" varchar(20),
ADD COLUMN IF NOT EXISTS "CorreoAlternativo" varchar(100),
ADD COLUMN IF NOT EXISTS "PreferenciasComunicacion" text, -- JSON
ADD COLUMN IF NOT EXISTS "Nacionalidad" varchar(100),
ADD COLUMN IF NOT EXISTS "LugarNacimiento" varchar(100),
ADD COLUMN IF NOT EXISTS "RequiereTraductor" boolean DEFAULT false,
ADD COLUMN IF NOT EXISTS "IdiomaPreferido" varchar(50) DEFAULT 'Español',
ADD COLUMN IF NOT EXISTS "TieneDiscapacidad" boolean DEFAULT false,
ADD COLUMN IF NOT EXISTS "TipoDiscapacidad" varchar(100),
ADD COLUMN IF NOT EXISTS "RequiereAsistenciaEspecial" boolean DEFAULT false,
ADD COLUMN IF NOT EXISTS "ObservacionesEspeciales" text,
ADD COLUMN IF NOT EXISTS "FechaUltimaActualizacion" timestamp,
ADD COLUMN IF NOT EXISTS "ActualizadoPor" varchar(100);

-- 2. Crear tabla ElegibilidadBeneficios
CREATE TABLE IF NOT EXISTS "ElegibilidadBeneficios" (
    "Id" serial PRIMARY KEY,
    "PacienteId" integer NOT NULL,
    "SeguroId" integer NOT NULL,
    "NumeroPoliza" varchar(100) NOT NULL,
    "FechaVerificacion" timestamp NOT NULL DEFAULT NOW(),
    "EstadoElegibilidad" varchar(50) NOT NULL DEFAULT 'Activo', -- Activo, Suspendido, Cancelado
    "MontoCobertura" decimal(18,2) NOT NULL DEFAULT 0,
    "MontoDeducible" decimal(18,2) NOT NULL DEFAULT 0,
    "MontoCopagoConsulta" decimal(18,2) NOT NULL DEFAULT 0,
    "MontoCopagoMedicamentos" decimal(18,2) NOT NULL DEFAULT 0,
    "PlanCobertura" varchar(100),
    "FechaInicioCobertura" timestamp NOT NULL,
    "FechaFinCobertura" timestamp,
    "TipoAfiliacion" varchar(50) NOT NULL DEFAULT 'Titular', -- Titular, Dependiente
    "GrupoBeneficiario" varchar(100),
    "ServiciosCubiertos" text, -- JSON
    "LimitacionesEspeciales" text,
    "ObservacionesElegibilidad" text,
    "RequierePreautorizacion" boolean NOT NULL DEFAULT false,
    "ProveedorPreferido" varchar(150),
    "FechaUltimaActualizacion" timestamp NOT NULL DEFAULT NOW(),
    "ActualizadoPor" varchar(100),
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL,
    
    FOREIGN KEY ("PacienteId") REFERENCES "Paciente"("Id"),
    FOREIGN KEY ("SeguroId") REFERENCES "Seguros"("Id")
);

-- 3. Crear tabla Preautorizacion
CREATE TABLE IF NOT EXISTS "Preautorizacion" (
    "Id" serial PRIMARY KEY,
    "NumeroPreautorizacion" varchar(100) UNIQUE NOT NULL,
    "PacienteId" integer NOT NULL,
    "SeguroId" integer NOT NULL,
    "CitaId" integer,
    "TipoServicio" varchar(100) NOT NULL, -- Consulta, Procedimiento, Terapia, Medicamentos
    "CodigoServicio" varchar(50),
    "DescripcionServicio" text,
    "FechaSolicitud" timestamp NOT NULL DEFAULT NOW(),
    "FechaAprobacion" timestamp,
    "FechaVencimiento" timestamp,
    "EstadoPreautorizacion" varchar(50) NOT NULL DEFAULT 'Pendiente', -- Pendiente, Aprobada, Rechazada, Vencida
    "MontoSolicitado" decimal(18,2) NOT NULL DEFAULT 0,
    "MontoAprobado" decimal(18,2) DEFAULT 0,
    "JustificacionMedica" text,
    "DiagnosticoPrincipal" varchar(20), -- Código CIE-10
    "DiagnosticosSecundarios" text,
    "MedicoSolicitante" varchar(150),
    "ContactoSeguro" varchar(200),
    "NumeroReferenciaSeguro" varchar(100),
    "ObservacionesSeguro" text,
    "CondicionesAprobacion" text,
    "CantidadSesionesAprobadas" integer,
    "ProveedorAutorizado" varchar(150),
    "RequiereRevalidacion" boolean NOT NULL DEFAULT false,
    "FechaProximaRevalidacion" timestamp,
    "DocumentosAdjuntos" text, -- JSON
    "CreadoPor" varchar(100) NOT NULL,
    "FechaCreacion" timestamp NOT NULL DEFAULT NOW(),
    "ModificadoPor" varchar(100),
    "FechaModificacion" timestamp,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL,
    
    FOREIGN KEY ("PacienteId") REFERENCES "Paciente"("Id"),
    FOREIGN KEY ("SeguroId") REFERENCES "Seguros"("Id"),
    FOREIGN KEY ("CitaId") REFERENCES "Cita"("Id")
);

-- 4. Crear tabla ReclamoSeguro
CREATE TABLE IF NOT EXISTS "ReclamoSeguro" (
    "Id" serial PRIMARY KEY,
    "NumeroReclamo" varchar(100) UNIQUE NOT NULL,
    "PacienteId" integer NOT NULL,
    "SeguroId" integer NOT NULL,
    "CitaId" integer,
    "PreautorizacionId" integer,
    "TipoReclamo" varchar(100) NOT NULL, -- Consulta, Procedimiento, Medicamentos, Emergencia
    "FechaServicio" timestamp NOT NULL,
    "FechaEnvioReclamo" timestamp NOT NULL DEFAULT NOW(),
    "EstadoReclamo" varchar(50) NOT NULL DEFAULT 'Enviado', -- Enviado, En Proceso, Aprobado, Rechazado, Pagado
    "MontoReclamado" decimal(18,2) NOT NULL,
    "MontoAprobado" decimal(18,2),
    "MontoPagado" decimal(18,2),
    "MontoDeducible" decimal(18,2),
    "MontoCopago" decimal(18,2),
    "DiagnosticoPrincipal" varchar(20), -- Código CIE-10
    "DiagnosticosSecundarios" text,
    "ProcedimientosRealizados" text, -- JSON
    "MedicoTratante" varchar(150),
    "CentroAtencion" varchar(150),
    "NumeroFactura" varchar(100),
    "FechaRespuestaSeguro" timestamp,
    "ObservacionesSeguro" text,
    "MotivoRechazo" text,
    "NumeroAutorizacionPago" varchar(100),
    "FechaPago" timestamp,
    "FormaPago" varchar(50), -- Transferencia, Cheque, Efectivo
    "NumeroReferenciaPago" varchar(100),
    "RequiereDocumentacionAdicional" boolean NOT NULL DEFAULT false,
    "DocumentosFaltantes" text,
    "NumeroLote" varchar(50),
    "FormatoEnvio" varchar(50) DEFAULT 'Portal', -- EDI, Portal, Email
    "CreadoPor" varchar(100) NOT NULL,
    "FechaCreacion" timestamp NOT NULL DEFAULT NOW(),
    "ModificadoPor" varchar(100),
    "FechaModificacion" timestamp,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL,
    
    FOREIGN KEY ("PacienteId") REFERENCES "Paciente"("Id"),
    FOREIGN KEY ("SeguroId") REFERENCES "Seguros"("Id"),
    FOREIGN KEY ("CitaId") REFERENCES "Cita"("Id"),
    FOREIGN KEY ("PreautorizacionId") REFERENCES "Preautorizacion"("Id")
);

-- 5. Crear tabla CuentaPorCobrarSeguro
CREATE TABLE IF NOT EXISTS "CuentaPorCobrarSeguro" (
    "Id" serial PRIMARY KEY,
    "ReclamoSeguroId" integer NOT NULL,
    "PacienteId" integer NOT NULL,
    "SeguroId" integer NOT NULL,
    "NumeroFactura" varchar(100) NOT NULL,
    "FechaFactura" timestamp NOT NULL,
    "FechaVencimiento" timestamp NOT NULL,
    "MontoOriginal" decimal(18,2) NOT NULL,
    "MontoAdeudado" decimal(18,2) NOT NULL,
    "MontoPagado" decimal(18,2) NOT NULL DEFAULT 0,
    "EstadoCuenta" varchar(50) NOT NULL DEFAULT 'Pendiente', -- Pendiente, Vencida, Pagada, En Cobranza
    "DiasVencimiento" integer NOT NULL DEFAULT 0,
    "RangoAntiguedad" varchar(20), -- 0-30, 31-60, 61-90, 91+
    "TipoPagador" varchar(50) NOT NULL DEFAULT 'Seguro', -- Seguro, Paciente, Mixto
    "ContactoCobranza" varchar(200),
    "UltimaGestionCobranza" timestamp,
    "AccionCobranza" varchar(100),
    "ObservacionesCobranza" text,
    "EnProcesoLegal" boolean NOT NULL DEFAULT false,
    "AgenciaCobranza" varchar(150),
    "ComisionCobranza" decimal(5,2),
    "RequiereAtencionEspecial" boolean NOT NULL DEFAULT false,
    "CreadoPor" varchar(100) NOT NULL,
    "FechaCreacion" timestamp NOT NULL DEFAULT NOW(),
    "ModificadoPor" varchar(100),
    "FechaModificacion" timestamp,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL,
    
    FOREIGN KEY ("ReclamoSeguroId") REFERENCES "ReclamoSeguro"("Id"),
    FOREIGN KEY ("PacienteId") REFERENCES "Paciente"("Id"),
    FOREIGN KEY ("SeguroId") REFERENCES "Seguros"("Id")
);

-- 6. Crear tabla DocumentoMedico
CREATE TABLE IF NOT EXISTS "DocumentoMedico" (
    "Id" serial PRIMARY KEY,
    "CodigoDocumento" varchar(100) UNIQUE NOT NULL,
    "PacienteId" integer,
    "CitaId" integer,
    "ReclamoSeguroId" integer,
    "TipoDocumento" varchar(100) NOT NULL, -- Historia Clinica, Receta, Examen, Autorizacion, Reporte
    "Categoria" varchar(50) NOT NULL DEFAULT 'Clinico', -- Clinico, Administrativo, Legal, Financiero
    "Titulo" varchar(200) NOT NULL,
    "Descripcion" text,
    "RutaArchivo" varchar(500) NOT NULL,
    "NombreArchivo" varchar(255) NOT NULL,
    "ExtensionArchivo" varchar(10),
    "TamanoArchivo" bigint NOT NULL DEFAULT 0,
    "MimeType" varchar(100),
    "FechaCreacion" timestamp NOT NULL DEFAULT NOW(),
    "FechaDocumento" timestamp,
    "CreadoPor" varchar(100) NOT NULL,
    "MedicoResponsable" varchar(150),
    "NivelConfidencialidad" varchar(50) NOT NULL DEFAULT 'Restringido', -- Publico, Restringido, Confidencial, Secreto
    "RequiereAutorizacion" boolean NOT NULL DEFAULT false,
    "AutorizadoPor" varchar(100),
    "FechaAutorizacion" timestamp,
    "EstadoDocumento" varchar(50) NOT NULL DEFAULT 'Borrador', -- Borrador, Firmado, Aprobado, Archivado
    "EsFirmadoDigitalmente" boolean NOT NULL DEFAULT false,
    "FirmaDigital" text,
    "ChecksumDocumento" varchar(128),
    "Version" integer NOT NULL DEFAULT 1,
    "DocumentoPadreId" integer,
    "Etiquetas" text, -- JSON
    "MetadatosAdicionales" text, -- JSON
    "FechaRetencion" timestamp,
    "PoliticaRetencion" varchar(100),
    "EsArchivado" boolean NOT NULL DEFAULT false,
    "FechaArchivado" timestamp,
    "UbicacionFisica" varchar(200),
    "CodigoBarras" varchar(100),
    "QRCode" text,
    "IndiceTexto" text, -- Para búsquedas full-text
    "FechaUltimoAcceso" timestamp,
    "ContadorAccesos" integer NOT NULL DEFAULT 0,
    "ModificadoPor" varchar(100),
    "FechaModificacion" timestamp,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL,
    
    FOREIGN KEY ("PacienteId") REFERENCES "Paciente"("Id"),
    FOREIGN KEY ("CitaId") REFERENCES "Cita"("Id"),
    FOREIGN KEY ("ReclamoSeguroId") REFERENCES "ReclamoSeguro"("Id"),
    FOREIGN KEY ("DocumentoPadreId") REFERENCES "DocumentoMedico"("Id")
);

-- 7. Crear tabla IndicadorCalidad
CREATE TABLE IF NOT EXISTS "IndicadorCalidad" (
    "Id" serial PRIMARY KEY,
    "CodigoIndicador" varchar(50) UNIQUE NOT NULL,
    "NombreIndicador" varchar(200) NOT NULL,
    "Descripcion" text,
    "CategoriaIndicador" varchar(50) NOT NULL, -- Estructura, Proceso, Resultado
    "AreaAplicacion" varchar(100) NOT NULL, -- Clinica, Administrativa, Financiera, Seguridad
    "TipoMedicion" varchar(50) NOT NULL, -- Porcentaje, Ratio, Promedio, Conteo
    "Formula" text,
    "MetaObjetivo" decimal(10,4),
    "UmbralAceptable" decimal(10,4),
    "UmbralCritico" decimal(10,4),
    "UnidadMedida" varchar(50),
    "FrecuenciaMedicion" varchar(50) NOT NULL, -- Diaria, Semanal, Mensual, Trimestral, Anual
    "ResponsableIndicador" varchar(100),
    "FuenteDatos" varchar(200),
    "MetodologiaCalculo" text,
    "EstaActivo" boolean NOT NULL DEFAULT true,
    "FechaImplementacion" timestamp NOT NULL DEFAULT NOW(),
    "FechaDiscontinuacion" timestamp,
    "EstandarReferencia" varchar(100), -- Joint Commission, CMS, Local
    "CreadoPor" varchar(100) NOT NULL,
    "FechaCreacion" timestamp NOT NULL DEFAULT NOW(),
    "ModificadoPor" varchar(100),
    "FechaModificacion" timestamp,
    "TenantId" integer NOT NULL
);

-- 8. Crear tabla MedicionCalidad
CREATE TABLE IF NOT EXISTS "MedicionCalidad" (
    "Id" serial PRIMARY KEY,
    "IndicadorCalidadId" integer NOT NULL,
    "FechaMedicion" timestamp NOT NULL,
    "PeriodoMedicion" varchar(50) NOT NULL, -- 2024-01, 2024-Q1, 2024-01-15
    "ValorNumerador" decimal(18,4) NOT NULL DEFAULT 0,
    "ValorDenominador" decimal(18,4) NOT NULL DEFAULT 1,
    "ValorCalculado" decimal(18,4) NOT NULL,
    "UnidadResultado" varchar(50),
    "EstatusResultado" varchar(50) NOT NULL, -- Cumple, No Cumple, En Riesgo
    "VariacionAnterior" varchar(50), -- Mejora, Empeora, Sin Cambio
    "PorcentajeVariacion" decimal(10,4),
    "AnalisisTendencia" text,
    "AccionesRequeridas" text,
    "ResponsableAccion" varchar(100),
    "FechaAccion" timestamp,
    "ObservacionesMedicion" text,
    "MetodologiaAplicada" text,
    "FuenteDatosUtilizada" varchar(200),
    "DatoValidado" boolean NOT NULL DEFAULT false,
    "ValidadoPor" varchar(100),
    "FechaValidacion" timestamp,
    "DepartamentoResponsable" varchar(100),
    "CreadoPor" varchar(100) NOT NULL,
    "FechaCreacion" timestamp NOT NULL DEFAULT NOW(),
    "ModificadoPor" varchar(100),
    "FechaModificacion" timestamp,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL,
    
    FOREIGN KEY ("IndicadorCalidadId") REFERENCES "IndicadorCalidad"("Id")
);

-- 9. Crear tabla EventoAuditoria
CREATE TABLE IF NOT EXISTS "EventoAuditoria" (
    "Id" bigserial PRIMARY KEY,
    "TipoEvento" varchar(100) NOT NULL, -- Login, DataAccess, Transaction, SystemChange, Security
    "CategoriaEvento" varchar(100) NOT NULL, -- Clinico, Administrativo, Financiero, Seguridad, Sistema
    "AccionEjecutada" varchar(50) NOT NULL, -- CREATE, READ, UPDATE, DELETE, LOGIN, LOGOUT
    "EntidadAfectada" varchar(100),
    "EntidadId" integer,
    "UsuarioId" varchar(100),
    "NombreUsuario" varchar(100),
    "RolUsuario" varchar(100),
    "FechaEvento" timestamp NOT NULL DEFAULT NOW(),
    "DireccionIP" varchar(45),
    "UserAgent" text,
    "SesionId" varchar(100),
    "ModuloSistema" varchar(100), -- Citas, Pacientes, Facturacion
    "DescripcionEvento" text,
    "ValoresAnteriores" text, -- JSON
    "ValoresNuevos" text, -- JSON
    "MetadatosAdicionales" text, -- JSON
    "NivelSeveridad" varchar(20) NOT NULL DEFAULT 'Info', -- Info, Warning, Error, Critical
    "EsEventoCritico" boolean NOT NULL DEFAULT false,
    "RequiereInvestigacion" boolean NOT NULL DEFAULT false,
    "MotivoAcceso" varchar(200),
    "AccesoAutorizado" boolean NOT NULL DEFAULT true,
    "JustificacionAcceso" text,
    "PacienteAfectado" varchar(100),
    "ContieneInformacionSensible" boolean NOT NULL DEFAULT false,
    "HashIntegridad" varchar(128),
    "FirmaDigital" text,
    "EsInmutable" boolean NOT NULL DEFAULT true,
    "OrigenEvento" varchar(50) NOT NULL DEFAULT 'WebApp', -- WebApp, MobileApp, API, System
    "VersionAplicacion" varchar(20),
    "EventoPadreId" bigint,
    "CorrelacionId" varchar(100),
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL,
    
    FOREIGN KEY ("EventoPadreId") REFERENCES "EventoAuditoria"("Id")
);

-- Crear índices para mejorar performance
CREATE INDEX IF NOT EXISTS "idx_elegibilidad_paciente" ON "ElegibilidadBeneficios"("PacienteId");
CREATE INDEX IF NOT EXISTS "idx_elegibilidad_seguro" ON "ElegibilidadBeneficios"("SeguroId");
CREATE INDEX IF NOT EXISTS "idx_elegibilidad_estado" ON "ElegibilidadBeneficios"("EstadoElegibilidad");

CREATE INDEX IF NOT EXISTS "idx_preauth_numero" ON "Preautorizacion"("NumeroPreautorizacion");
CREATE INDEX IF NOT EXISTS "idx_preauth_paciente" ON "Preautorizacion"("PacienteId");
CREATE INDEX IF NOT EXISTS "idx_preauth_estado" ON "Preautorizacion"("EstadoPreautorizacion");
CREATE INDEX IF NOT EXISTS "idx_preauth_fecha" ON "Preautorizacion"("FechaSolicitud");

CREATE INDEX IF NOT EXISTS "idx_reclamo_numero" ON "ReclamoSeguro"("NumeroReclamo");
CREATE INDEX IF NOT EXISTS "idx_reclamo_paciente" ON "ReclamoSeguro"("PacienteId");
CREATE INDEX IF NOT EXISTS "idx_reclamo_estado" ON "ReclamoSeguro"("EstadoReclamo");
CREATE INDEX IF NOT EXISTS "idx_reclamo_fecha" ON "ReclamoSeguro"("FechaServicio");

CREATE INDEX IF NOT EXISTS "idx_cuentacobrar_factura" ON "CuentaPorCobrarSeguro"("NumeroFactura");
CREATE INDEX IF NOT EXISTS "idx_cuentacobrar_estado" ON "CuentaPorCobrarSeguro"("EstadoCuenta");
CREATE INDEX IF NOT EXISTS "idx_cuentacobrar_vencimiento" ON "CuentaPorCobrarSeguro"("FechaVencimiento");

CREATE INDEX IF NOT EXISTS "idx_documento_codigo" ON "DocumentoMedico"("CodigoDocumento");
CREATE INDEX IF NOT EXISTS "idx_documento_paciente" ON "DocumentoMedico"("PacienteId");
CREATE INDEX IF NOT EXISTS "idx_documento_tipo" ON "DocumentoMedico"("TipoDocumento");
CREATE INDEX IF NOT EXISTS "idx_documento_fecha" ON "DocumentoMedico"("FechaCreacion");

CREATE INDEX IF NOT EXISTS "idx_indicador_codigo" ON "IndicadorCalidad"("CodigoIndicador");
CREATE INDEX IF NOT EXISTS "idx_indicador_categoria" ON "IndicadorCalidad"("CategoriaIndicador");
CREATE INDEX IF NOT EXISTS "idx_indicador_area" ON "IndicadorCalidad"("AreaAplicacion");

CREATE INDEX IF NOT EXISTS "idx_medicion_indicador" ON "MedicionCalidad"("IndicadorCalidadId");
CREATE INDEX IF NOT EXISTS "idx_medicion_fecha" ON "MedicionCalidad"("FechaMedicion");
CREATE INDEX IF NOT EXISTS "idx_medicion_periodo" ON "MedicionCalidad"("PeriodoMedicion");

CREATE INDEX IF NOT EXISTS "idx_auditoria_tipo" ON "EventoAuditoria"("TipoEvento");
CREATE INDEX IF NOT EXISTS "idx_auditoria_categoria" ON "EventoAuditoria"("CategoriaEvento");
CREATE INDEX IF NOT EXISTS "idx_auditoria_fecha" ON "EventoAuditoria"("FechaEvento");
CREATE INDEX IF NOT EXISTS "idx_auditoria_usuario" ON "EventoAuditoria"("UsuarioId");
CREATE INDEX IF NOT EXISTS "idx_auditoria_entidad" ON "EventoAuditoria"("EntidadAfectada", "EntidadId");

-- Crear secuencias para números automáticos
CREATE SEQUENCE IF NOT EXISTS seq_numero_preautorizacion START 1000;
CREATE SEQUENCE IF NOT EXISTS seq_numero_reclamo START 10000;
CREATE SEQUENCE IF NOT EXISTS seq_codigo_documento START 1;

-- Comentarios en tablas
COMMENT ON TABLE "ElegibilidadBeneficios" IS 'Gestión de elegibilidad y beneficios de seguros médicos';
COMMENT ON TABLE "Preautorizacion" IS 'Sistema de preautorizaciones médicas con seguros';
COMMENT ON TABLE "ReclamoSeguro" IS 'Gestión de reclamos y facturación a seguros médicos';
COMMENT ON TABLE "CuentaPorCobrarSeguro" IS 'Cuentas por cobrar específicas de seguros médicos';
COMMENT ON TABLE "DocumentoMedico" IS 'Gestión documental completa para expedientes médicos';
COMMENT ON TABLE "IndicadorCalidad" IS 'Definición de indicadores de calidad y cumplimiento';
COMMENT ON TABLE "MedicionCalidad" IS 'Mediciones periódicas de indicadores de calidad';
COMMENT ON TABLE "EventoAuditoria" IS 'Registro completo de auditoría para cumplimiento normativo';

-- Script completado
SELECT 'Script de creación de tablas ERP Microservicios ejecutado correctamente' AS resultado;