-- =============================================================================
-- SCRIPT DE MIGRACION MANUAL PARA UMFIR
-- Basado en: 20251122094230_AddRiesgoLaboralFieldsToCita
-- Fecha: 2025-11-26
-- IMPORTANTE: Ejecutar en PostgreSQL (pgAdmin o psql)
-- Este script PRESERVA los datos existentes
-- =============================================================================

-- =============================================================================
-- PARTE 1: AGREGAR COLUMNAS A TABLAS EXISTENTES
-- =============================================================================

-- Tabla: Seguros
ALTER TABLE "Seguros" ADD COLUMN IF NOT EXISTS "PagoDiferencia" integer NOT NULL DEFAULT 0;
ALTER TABLE "Seguros" ADD COLUMN IF NOT EXISTS "esRiesgoLaboral" boolean NOT NULL DEFAULT false;

-- Tabla: Paciente
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "ActualizadoPor" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "Ciudad" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "CodigoPostal" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "ContactoEmergenciaNombre" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "ContactoEmergenciaRelacion" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "ContactoEmergenciaTelefono" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "CorreoAlternativo" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "EmpleadorActual" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "EstadoCivil" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "FechaUltimaActualizacion" timestamp with time zone;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "IdiomaPreferido" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "LugarNacimiento" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "Nacionalidad" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "ObservacionesEspeciales" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "Ocupacion" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "Pais" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "PreferenciasComunicacion" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "Provincia" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "RequiereAsistenciaEspecial" boolean NOT NULL DEFAULT false;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "RequiereTraductor" boolean NOT NULL DEFAULT false;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "TelefonoAlternativo" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "TieneDiscapacidad" boolean NOT NULL DEFAULT false;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "TipoDiscapacidad" text;
ALTER TABLE "Paciente" ADD COLUMN IF NOT EXISTS "numeroInternoHabilitado" text;

-- Tabla: ExamenFisico
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Caracteristica" character varying(100);
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Comentarios" character varying(1000);
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Especialidad" character varying(100);
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "IsActive" boolean NOT NULL DEFAULT false;
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Respuesta1" character varying(255);
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Respuesta2" character varying(255);
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Respuesta3" character varying(255);
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Respuesta4" character varying(255);
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Respuesta5" character varying(255);
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "TipoPersona" text;
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "respuestaseleccionada" text;
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "ordengrupo" integer NOT NULL DEFAULT 0;
ALTER TABLE "ExamenFisico" ADD COLUMN IF NOT EXISTS "Orden" integer NOT NULL DEFAULT 0;

-- Tabla: Empleados
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "Cargo" text;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "Departamento" text;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "EsExentoISR" boolean NOT NULL DEFAULT false;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "EstadoCivil" text;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "FechaFinContrato" timestamp with time zone;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "FechaNacimiento" timestamp with time zone;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "NumeroCuentaBanco" text;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "NumeroHijos" integer NOT NULL DEFAULT 0;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "NumeroSeguroSocial" text;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "SalarioMinimoAplicable" numeric;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "Sector" text;
ALTER TABLE "Empleados" ADD COLUMN IF NOT EXISTS "TipoContrato" text;

-- Tabla: Diagnostico
ALTER TABLE "Diagnostico" ADD COLUMN IF NOT EXISTS "HistEnf_Act_Texto" text;
ALTER TABLE "Diagnostico" ADD COLUMN IF NOT EXISTS "IndMovDificultaMarcha" boolean NOT NULL DEFAULT false;
ALTER TABLE "Diagnostico" ADD COLUMN IF NOT EXISTS "IndMovDolor" boolean NOT NULL DEFAULT false;
ALTER TABLE "Diagnostico" ADD COLUMN IF NOT EXISTS "IndMovEdema" boolean NOT NULL DEFAULT false;
ALTER TABLE "Diagnostico" ADD COLUMN IF NOT EXISTS "IndMovFaltaMovilidad" boolean NOT NULL DEFAULT false;
ALTER TABLE "Diagnostico" ADD COLUMN IF NOT EXISTS "IndMovTrastornoDesarrollo" boolean NOT NULL DEFAULT false;
ALTER TABLE "Diagnostico" ADD COLUMN IF NOT EXISTS "TerapiaOcupacional" text;
ALTER TABLE "Diagnostico" ADD COLUMN IF NOT EXISTS "UserTerapista" text;

-- Tabla: ConceptoDeducciones
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "AplicaTopeTSS" boolean NOT NULL DEFAULT false;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "CategoriaDeduccion" text;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "CodigoDGII" text;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "CodigoTSS" text;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "EsAporteAFP" boolean NOT NULL DEFAULT false;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "EsAporteINFOTEP" boolean NOT NULL DEFAULT false;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "EsAporteSFS" boolean NOT NULL DEFAULT false;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "EsAporteSRL" boolean NOT NULL DEFAULT false;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "OrdenPrioridad" integer NOT NULL DEFAULT 0;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "PorcentajeMaximoDescuento" numeric;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "PorcentajeRiesgoSRL" numeric;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "RequiereAutorizacion" boolean NOT NULL DEFAULT false;
ALTER TABLE "ConceptoDeducciones" ADD COLUMN IF NOT EXISTS "TipoTSS" text;

-- Tabla: Cita - Renombrar columnas si existen con nombres antiguos y agregar nuevas
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "AutorizadoPorSRL" boolean;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "DescripcionEventoLaboral" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "Direccion" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "EmpleadorNombre" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "EmpleadorRNC" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "EsRiesgoLaboral" boolean NOT NULL DEFAULT false;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "Estado" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "FechaCierre" timestamp with time zone;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "FechaEventoLaboral" timestamp with time zone;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "IdSeguroRiesgoLaboral" integer;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "NumAutorizacion" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "NumDiagTerapia" integer;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "NumMovContab" integer;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "NumeroEventoLaboral" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "ObservCita" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "monto" integer;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "Hora" integer;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "Minuto" integer;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "UserTerapista" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "ObservTerapia" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "identificacion" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "nss" text;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "idSeguro" integer;
ALTER TABLE "Cita" ADD COLUMN IF NOT EXISTS "idPaciente" integer;

-- Tabla: AutorizacionMedica
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "Estado" text;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "IdSeguro" integer NOT NULL DEFAULT 0;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "IndSel" boolean NOT NULL DEFAULT false;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "Lote" integer;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "Ncf" text;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "autorizadoPorSRL" boolean NOT NULL DEFAULT false;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "descripcionEvento" text;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "empleadorNombre" text;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "empleadorRNC" text;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "esEventoLaboral" boolean NOT NULL DEFAULT false;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "fechaEvento" timestamp with time zone;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "idSeguroCobertura" integer;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "numeroEventoLaboral" text;
ALTER TABLE "AutorizacionMedica" ADD COLUMN IF NOT EXISTS "tipoEvento" text;

-- =============================================================================
-- PARTE 2: CREAR NUEVAS TABLAS
-- =============================================================================

-- Tabla: AppDocuments
CREATE TABLE IF NOT EXISTS "AppDocuments" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" integer,
    "ModuleName" character varying(50) NOT NULL,
    "Identifier" character varying(50) NOT NULL,
    "FileName" character varying(255) NOT NULL,
    "OriginalFileName" character varying(255) NOT NULL,
    "FilePath" character varying(500) NOT NULL,
    "MimeType" character varying(100),
    "FileSize" bigint NOT NULL,
    "Description" character varying(1000),
    "Category" character varying(50),
    "IsActive" boolean NOT NULL DEFAULT true,
    "UploadDate" timestamp with time zone NOT NULL,
    "Tags" character varying(500),
    "RelatedEntityId" integer,
    "RelatedEntityType" character varying(100),
    "CreationTime" timestamp with time zone NOT NULL DEFAULT NOW(),
    "CreatorUserId" bigint,
    "LastModificationTime" timestamp with time zone,
    "LastModifierUserId" bigint,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeleterUserId" bigint,
    "DeletionTime" timestamp with time zone
);

-- Tabla: CIE10
CREATE TABLE IF NOT EXISTS "CIE10" (
    "Id" SERIAL PRIMARY KEY,
    "Codigo" integer NOT NULL,
    "Descripcion" text
);

-- Tabla: CuentaPorCobrarSeguro
CREATE TABLE IF NOT EXISTS "CuentaPorCobrarSeguro" (
    "Id" SERIAL PRIMARY KEY,
    "ReclamoSeguroId" integer NOT NULL,
    "PacienteId" integer NOT NULL,
    "SeguroId" integer NOT NULL,
    "NumeroFactura" text,
    "FechaFactura" timestamp with time zone NOT NULL,
    "FechaVencimiento" timestamp with time zone NOT NULL,
    "MontoOriginal" numeric NOT NULL,
    "MontoAdeudado" numeric NOT NULL,
    "MontoPagado" numeric NOT NULL,
    "EstadoCuenta" text,
    "DiasVencimiento" integer NOT NULL,
    "RangoAntiguedad" text,
    "TipoPagador" text,
    "ContactoCobranza" text,
    "UltimaGestionCobranza" timestamp with time zone,
    "AccionCobranza" text,
    "ObservacionesCobranza" text,
    "EnProcesoLegal" boolean NOT NULL DEFAULT false,
    "AgenciaCobranza" text,
    "ComisionCobranza" numeric,
    "RequiereAtencionEspecial" boolean NOT NULL DEFAULT false,
    "CreadoPor" text,
    "FechaCreacion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "ModificadoPor" text,
    "FechaModificacion" timestamp with time zone,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL DEFAULT 1
);

-- Tabla: DocumentoMedico
CREATE TABLE IF NOT EXISTS "DocumentoMedico" (
    "Id" SERIAL PRIMARY KEY,
    "CodigoDocumento" text,
    "PacienteId" integer,
    "CitaId" integer,
    "ReclamoSeguroId" integer,
    "TipoDocumento" text,
    "Categoria" text,
    "Titulo" text,
    "Descripcion" text,
    "RutaArchivo" text,
    "NombreArchivo" text,
    "ExtensionArchivo" text,
    "TamanoArchivo" bigint NOT NULL DEFAULT 0,
    "MimeType" text,
    "FechaCreacion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "FechaDocumento" timestamp with time zone,
    "CreadoPor" text,
    "MedicoResponsable" text,
    "NivelConfidencialidad" text,
    "RequiereAutorizacion" boolean NOT NULL DEFAULT false,
    "AutorizadoPor" text,
    "FechaAutorizacion" timestamp with time zone,
    "EstadoDocumento" text,
    "EsFirmadoDigitalmente" boolean NOT NULL DEFAULT false,
    "FirmaDigital" text,
    "ChecksumDocumento" text,
    "Version" integer NOT NULL DEFAULT 1,
    "DocumentoPadreId" integer,
    "Etiquetas" text,
    "MetadatosAdicionales" text,
    "FechaRetencion" timestamp with time zone,
    "PoliticaRetencion" text,
    "EsArchivado" boolean NOT NULL DEFAULT false,
    "FechaArchivado" timestamp with time zone,
    "UbicacionFisica" text,
    "CodigoBarras" text,
    "QRCode" text,
    "IndiceTexto" text,
    "FechaUltimoAcceso" timestamp with time zone,
    "ContadorAccesos" integer NOT NULL DEFAULT 0,
    "ModificadoPor" text,
    "FechaModificacion" timestamp with time zone,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL DEFAULT 1
);

-- Tabla: ElegibilidadBeneficios
CREATE TABLE IF NOT EXISTS "ElegibilidadBeneficios" (
    "Id" SERIAL PRIMARY KEY,
    "PacienteId" integer NOT NULL,
    "SeguroId" integer NOT NULL,
    "NumeroPoliza" text,
    "FechaVerificacion" timestamp with time zone NOT NULL,
    "EstadoElegibilidad" text,
    "MontoCobertura" numeric NOT NULL DEFAULT 0,
    "MontoDeducible" numeric NOT NULL DEFAULT 0,
    "MontoCopagoConsulta" numeric NOT NULL DEFAULT 0,
    "MontoCopagoMedicamentos" numeric NOT NULL DEFAULT 0,
    "PlanCobertura" text,
    "FechaInicioCobertura" timestamp with time zone NOT NULL,
    "FechaFinCobertura" timestamp with time zone,
    "TipoAfiliacion" text,
    "GrupoBeneficiario" text,
    "ServiciosCubiertos" text,
    "LimitacionesEspeciales" text,
    "ObservacionesElegibilidad" text,
    "RequierePreautorizacion" boolean NOT NULL DEFAULT false,
    "ProveedorPreferido" text,
    "FechaUltimaActualizacion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "ActualizadoPor" text,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL DEFAULT 1
);

-- Tabla: EvaluacionCategoria
CREATE TABLE IF NOT EXISTS "EvaluacionCategoria" (
    "Id" SERIAL PRIMARY KEY,
    "rangotexto" text,
    "rangonumerico" numeric NOT NULL DEFAULT 0,
    "promedioevaluacion" numeric NOT NULL DEFAULT 0,
    "nombrecategoria" text,
    "nombreaplicacion" text,
    "cuadrante" text,
    "subCuadrante" text
);

-- Tabla: EventoAuditoria
CREATE TABLE IF NOT EXISTS "EventoAuditoria" (
    "Id" BIGSERIAL PRIMARY KEY,
    "TipoEvento" text,
    "CategoriaEvento" text,
    "AccionEjecutada" text,
    "EntidadAfectada" text,
    "EntidadId" integer,
    "UsuarioId" text,
    "NombreUsuario" text,
    "RolUsuario" text,
    "FechaEvento" timestamp with time zone NOT NULL DEFAULT NOW(),
    "DireccionIP" text,
    "UserAgent" text,
    "SesionId" text,
    "ModuloSistema" text,
    "DescripcionEvento" text,
    "ValoresAnteriores" text,
    "ValoresNuevos" text,
    "MetadatosAdicionales" text,
    "NivelSeveridad" text,
    "EsEventoCritico" boolean NOT NULL DEFAULT false,
    "RequiereInvestigacion" boolean NOT NULL DEFAULT false,
    "MotivoAcceso" text,
    "AccesoAutorizado" boolean NOT NULL DEFAULT false,
    "JustificacionAcceso" text,
    "PacienteAfectado" text,
    "ContieneInformacionSensible" boolean NOT NULL DEFAULT false,
    "HashIntegridad" text,
    "FirmaDigital" text,
    "EsInmutable" boolean NOT NULL DEFAULT false,
    "OrigenEvento" text,
    "VersionAplicacion" text,
    "EventoPadreId" bigint,
    "CorrelacionId" text,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL DEFAULT 1
);

-- Tabla: ExamenFisicoPaciente
CREATE TABLE IF NOT EXISTS "ExamenFisicoPaciente" (
    "Id" SERIAL PRIMARY KEY,
    "IdPaciente" integer,
    "Pregunta" text,
    "Respuesta1" character varying(255),
    "Respuesta2" character varying(255),
    "Respuesta3" character varying(255),
    "Respuesta4" character varying(255),
    "Respuesta5" character varying(255),
    "Comentarios" character varying(1000),
    "Caracteristica" character varying(100),
    "Especialidad" character varying(100),
    "Orden" integer NOT NULL DEFAULT 0,
    "IsActive" boolean NOT NULL DEFAULT true,
    "ordengrupo" integer NOT NULL DEFAULT 0,
    "TipoPersona" text,
    "respuestaseleccionada" text
);

-- Tabla: HistoriaClinicaPaciente
CREATE TABLE IF NOT EXISTS "HistoriaClinicaPaciente" (
    "Id" SERIAL PRIMARY KEY,
    "IdPaciente" integer,
    "Fecha" timestamp with time zone NOT NULL DEFAULT NOW(),
    "Usuario" text,
    "Notas" text
);

-- Tabla: IndicadorCalidad
CREATE TABLE IF NOT EXISTS "IndicadorCalidad" (
    "Id" SERIAL PRIMARY KEY,
    "CodigoIndicador" text,
    "NombreIndicador" text,
    "Descripcion" text,
    "CategoriaIndicador" text,
    "AreaAplicacion" text,
    "TipoMedicion" text,
    "Formula" text,
    "MetaObjetivo" numeric,
    "UmbralAceptable" numeric,
    "UmbralCritico" numeric,
    "UnidadMedida" text,
    "FrecuenciaMedicion" text,
    "ResponsableIndicador" text,
    "FuenteDatos" text,
    "MetodologiaCalculo" text,
    "EstaActivo" boolean NOT NULL DEFAULT true,
    "FechaImplementacion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "FechaDiscontinuacion" timestamp with time zone,
    "EstandarReferencia" text,
    "CreadoPor" text,
    "FechaCreacion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "ModificadoPor" text,
    "FechaModificacion" timestamp with time zone,
    "TenantId" integer NOT NULL DEFAULT 1
);

-- Tabla: MedicionCalidad
CREATE TABLE IF NOT EXISTS "MedicionCalidad" (
    "Id" SERIAL PRIMARY KEY,
    "IndicadorCalidadId" integer NOT NULL,
    "FechaMedicion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "PeriodoMedicion" text,
    "ValorNumerador" numeric NOT NULL DEFAULT 0,
    "ValorDenominador" numeric NOT NULL DEFAULT 0,
    "ValorCalculado" numeric NOT NULL DEFAULT 0,
    "UnidadResultado" text,
    "EstatusResultado" text,
    "VariacionAnterior" text,
    "PorcentajeVariacion" numeric,
    "AnalisisTendencia" text,
    "AccionesRequeridas" text,
    "ResponsableAccion" text,
    "FechaAccion" timestamp with time zone,
    "ObservacionesMedicion" text,
    "MetodologiaAplicada" text,
    "FuenteDatosUtilizada" text,
    "DatoValidado" boolean NOT NULL DEFAULT false,
    "ValidadoPor" text,
    "FechaValidacion" timestamp with time zone,
    "DepartamentoResponsable" text,
    "CreadoPor" text,
    "FechaCreacion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "ModificadoPor" text,
    "FechaModificacion" timestamp with time zone,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL DEFAULT 1
);

-- Tabla: PagoSeguro (LA MAS IMPORTANTE - causa el error principal)
CREATE TABLE IF NOT EXISTS "PagoSeguro" (
    "Id" SERIAL PRIMARY KEY,
    "TenantId" integer,
    "IdAutorizacion" integer NOT NULL,
    "NoAutorizacion" character varying(50) NOT NULL,
    "IdSeguro" integer NOT NULL,
    "MontoPagado" numeric(18,2) NOT NULL,
    "FechaPago" timestamp with time zone NOT NULL,
    "ReferenciaPago" character varying(100),
    "Observaciones" text,
    "ArchivoOrigen" character varying(255),
    "UsuarioRegistro" character varying(100),
    "CreationTime" timestamp with time zone NOT NULL DEFAULT NOW(),
    "CreatorUserId" bigint,
    "LastModificationTime" timestamp with time zone,
    "LastModifierUserId" bigint,
    "IsDeleted" boolean NOT NULL DEFAULT false,
    "DeleterUserId" bigint,
    "DeletionTime" timestamp with time zone
);

-- Tabla: Preautorizacion
CREATE TABLE IF NOT EXISTS "Preautorizacion" (
    "Id" SERIAL PRIMARY KEY,
    "NumeroPreautorizacion" text,
    "PacienteId" integer NOT NULL,
    "SeguroId" integer NOT NULL,
    "CitaId" integer NOT NULL,
    "TipoServicio" text,
    "CodigoServicio" text,
    "DescripcionServicio" text,
    "FechaSolicitud" timestamp with time zone NOT NULL DEFAULT NOW(),
    "FechaAprobacion" timestamp with time zone,
    "FechaVencimiento" timestamp with time zone,
    "EstadoPreautorizacion" text,
    "MontoSolicitado" numeric NOT NULL DEFAULT 0,
    "MontoAprobado" numeric NOT NULL DEFAULT 0,
    "JustificacionMedica" text,
    "DiagnosticoPrincipal" text,
    "DiagnosticosSecundarios" text,
    "MedicoSolicitante" text,
    "ContactoSeguro" text,
    "NumeroReferenciaSeguro" text,
    "ObservacionesSeguro" text,
    "CondicionesAprobacion" text,
    "CantidadSesionesAprobadas" integer,
    "ProveedorAutorizado" text,
    "RequiereRevalidacion" boolean NOT NULL DEFAULT false,
    "FechaProximaRevalidacion" timestamp with time zone,
    "DocumentosAdjuntos" text,
    "CreadoPor" text,
    "FechaCreacion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "ModificadoPor" text,
    "FechaModificacion" timestamp with time zone,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL DEFAULT 1
);

-- Tabla: Recetario
CREATE TABLE IF NOT EXISTS "Recetario" (
    "Id" SERIAL PRIMARY KEY,
    "IdPaciente" integer,
    "Fecha" timestamp with time zone NOT NULL DEFAULT NOW(),
    "Usuario" text,
    "Notas" text
);

-- Tabla: ReclamoSeguro
CREATE TABLE IF NOT EXISTS "ReclamoSeguro" (
    "Id" SERIAL PRIMARY KEY,
    "NumeroReclamo" text,
    "PacienteId" integer NOT NULL,
    "SeguroId" integer NOT NULL,
    "CitaId" integer,
    "PreautorizacionId" integer,
    "TipoReclamo" text,
    "FechaServicio" timestamp with time zone NOT NULL,
    "FechaEnvioReclamo" timestamp with time zone NOT NULL DEFAULT NOW(),
    "EstadoReclamo" text,
    "MontoReclamado" numeric NOT NULL DEFAULT 0,
    "MontoAprobado" numeric,
    "MontoPagado" numeric,
    "MontoDeducible" numeric,
    "MontoCopago" numeric,
    "DiagnosticoPrincipal" text,
    "DiagnosticosSecundarios" text,
    "ProcedimientosRealizados" text,
    "MedicoTratante" text,
    "CentroAtencion" text,
    "NumeroFactura" text,
    "FechaRespuestaSeguro" timestamp with time zone,
    "ObservacionesSeguro" text,
    "MotivoRechazo" text,
    "NumeroAutorizacionPago" text,
    "FechaPago" timestamp with time zone,
    "FormaPago" text,
    "NumeroReferenciaPago" text,
    "RequiereDocumentacionAdicional" boolean NOT NULL DEFAULT false,
    "DocumentosFaltantes" text,
    "NumeroLote" text,
    "FormatoEnvio" text,
    "CreadoPor" text,
    "FechaCreacion" timestamp with time zone NOT NULL DEFAULT NOW(),
    "ModificadoPor" text,
    "FechaModificacion" timestamp with time zone,
    "IsActive" boolean NOT NULL DEFAULT true,
    "TenantId" integer NOT NULL DEFAULT 1
);

-- Tabla: RespuestaExamenFisico
CREATE TABLE IF NOT EXISTS "RespuestaExamenFisico" (
    "Id" SERIAL PRIMARY KEY,
    "ExamenFisicoId" integer NOT NULL,
    "Pregunta" character varying(255),
    "PacienteId" integer NOT NULL,
    "RespuestaSeleccionada" character varying(255),
    "Comentarios" character varying(1000)
);

-- Crear indice para RespuestaExamenFisico
CREATE INDEX IF NOT EXISTS "IX_RespuestaExamenFisico_ExamenFisicoId" ON "RespuestaExamenFisico" ("ExamenFisicoId");

-- Foreign key para RespuestaExamenFisico (solo si ExamenFisico existe)
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints
        WHERE constraint_name = 'FK_RespuestaExamenFisico_ExamenFisico_ExamenFisicoId'
    ) THEN
        ALTER TABLE "RespuestaExamenFisico"
        ADD CONSTRAINT "FK_RespuestaExamenFisico_ExamenFisico_ExamenFisicoId"
        FOREIGN KEY ("ExamenFisicoId") REFERENCES "ExamenFisico" ("Id") ON DELETE CASCADE;
    END IF;
END $$;

-- =============================================================================
-- PARTE 3: ACTUALIZAR HISTORIAL DE MIGRACIONES
-- =============================================================================

-- Insertar registro de migracion si no existe
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
SELECT '20251122094230_AddRiesgoLaboralFieldsToCita', '8.0.0'
WHERE NOT EXISTS (
    SELECT 1 FROM "__EFMigrationsHistory"
    WHERE "MigrationId" = '20251122094230_AddRiesgoLaboralFieldsToCita'
);

-- =============================================================================
-- FIN DEL SCRIPT
-- =============================================================================
-- Ejecutar con: psql -h localhost -p 5432 -U postgres -d BDUMFIRD -f migration_manual.sql
-- O copiar y pegar en pgAdmin Query Tool
