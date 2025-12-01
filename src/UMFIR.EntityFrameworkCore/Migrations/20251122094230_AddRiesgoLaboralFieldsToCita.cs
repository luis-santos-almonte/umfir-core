using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace UMFIR.Migrations
{
    /// <inheritdoc />
    public partial class AddRiesgoLaboralFieldsToCita : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExamenRespuesta_ExamenFisico_ExamenFisicoId",
                table: "ExamenRespuesta");

            migrationBuilder.DropTable(
                name: "AntecedenteFamiliar");

            migrationBuilder.DropTable(
                name: "AntecendetePersonalNoPatologico");

            migrationBuilder.DropTable(
                name: "AntecendetePersonalPatologico");

            migrationBuilder.DropTable(
                name: "DesarrolloPsicomotor");

            migrationBuilder.DropTable(
                name: "HabitosToxico");

            migrationBuilder.DropTable(
                name: "Respuesta");

            migrationBuilder.DropTable(
                name: "Seguro");

            migrationBuilder.DropTable(
                name: "Pregunta");

            migrationBuilder.DropTable(
                name: "Tema");

            migrationBuilder.DropIndex(
                name: "IX_ExamenRespuesta_ExamenFisicoId",
                table: "ExamenRespuesta");

            migrationBuilder.DropColumn(
                name: "ExamenFisicoId",
                table: "ExamenRespuesta");

            migrationBuilder.DropColumn(
                name: "CantTerapia",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "MontoEfectivo",
                table: "Cita");

            migrationBuilder.RenameColumn(
                name: "IdPregunta",
                table: "ExamenFisico",
                newName: "ordengrupo");

            migrationBuilder.RenameColumn(
                name: "IdPaciente",
                table: "ExamenFisico",
                newName: "Orden");

            migrationBuilder.RenameColumn(
                name: "Nss",
                table: "Cita",
                newName: "nss");

            migrationBuilder.RenameColumn(
                name: "IdSeguro",
                table: "Cita",
                newName: "idSeguro");

            migrationBuilder.RenameColumn(
                name: "IdPaciente",
                table: "Cita",
                newName: "idPaciente");

            migrationBuilder.RenameColumn(
                name: "noreferencia",
                table: "Cita",
                newName: "Minuto");

            migrationBuilder.RenameColumn(
                name: "dias",
                table: "Cita",
                newName: "identificacion");

            migrationBuilder.RenameColumn(
                name: "MotivoCita",
                table: "Cita",
                newName: "UserTerapista");

            migrationBuilder.RenameColumn(
                name: "MontoTotal",
                table: "Cita",
                newName: "Hora");

            migrationBuilder.RenameColumn(
                name: "AutorizacionMed",
                table: "Cita",
                newName: "ObservTerapia");

            migrationBuilder.AddColumn<int>(
                name: "PagoDiferencia",
                table: "Seguros",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "esRiesgoLaboral",
                table: "Seguros",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ActualizadoPor",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ciudad",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoPostal",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactoEmergenciaNombre",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactoEmergenciaRelacion",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactoEmergenciaTelefono",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CorreoAlternativo",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmpleadorActual",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstadoCivil",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaUltimaActualizacion",
                table: "Paciente",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdiomaPreferido",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LugarNacimiento",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Nacionalidad",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservacionesEspeciales",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ocupacion",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Pais",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferenciasComunicacion",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Provincia",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiereAsistenciaEspecial",
                table: "Paciente",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RequiereTraductor",
                table: "Paciente",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TelefonoAlternativo",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TieneDiscapacidad",
                table: "Paciente",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TipoDiscapacidad",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "numeroInternoHabilitado",
                table: "Paciente",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Pregunta",
                table: "ExamenFisico",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Caracteristica",
                table: "ExamenFisico",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comentarios",
                table: "ExamenFisico",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Especialidad",
                table: "ExamenFisico",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ExamenFisico",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Respuesta1",
                table: "ExamenFisico",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Respuesta2",
                table: "ExamenFisico",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Respuesta3",
                table: "ExamenFisico",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Respuesta4",
                table: "ExamenFisico",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Respuesta5",
                table: "ExamenFisico",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoPersona",
                table: "ExamenFisico",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "respuestaseleccionada",
                table: "ExamenFisico",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cargo",
                table: "Empleados",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Departamento",
                table: "Empleados",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EsExentoISR",
                table: "Empleados",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "EstadoCivil",
                table: "Empleados",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaFinContrato",
                table: "Empleados",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaNacimiento",
                table: "Empleados",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroCuentaBanco",
                table: "Empleados",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroHijos",
                table: "Empleados",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "NumeroSeguroSocial",
                table: "Empleados",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SalarioMinimoAplicable",
                table: "Empleados",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sector",
                table: "Empleados",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoContrato",
                table: "Empleados",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HistEnf_Act_Texto",
                table: "Diagnostico",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IndMovDificultaMarcha",
                table: "Diagnostico",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IndMovDolor",
                table: "Diagnostico",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IndMovEdema",
                table: "Diagnostico",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IndMovFaltaMovilidad",
                table: "Diagnostico",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IndMovTrastornoDesarrollo",
                table: "Diagnostico",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TerapiaOcupacional",
                table: "Diagnostico",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserTerapista",
                table: "Diagnostico",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AplicaTopeTSS",
                table: "ConceptoDeducciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CategoriaDeduccion",
                table: "ConceptoDeducciones",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoDGII",
                table: "ConceptoDeducciones",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodigoTSS",
                table: "ConceptoDeducciones",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EsAporteAFP",
                table: "ConceptoDeducciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EsAporteINFOTEP",
                table: "ConceptoDeducciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EsAporteSFS",
                table: "ConceptoDeducciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EsAporteSRL",
                table: "ConceptoDeducciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "OrdenPrioridad",
                table: "ConceptoDeducciones",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeMaximoDescuento",
                table: "ConceptoDeducciones",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PorcentajeRiesgoSRL",
                table: "ConceptoDeducciones",
                type: "numeric",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiereAutorizacion",
                table: "ConceptoDeducciones",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "TipoTSS",
                table: "ConceptoDeducciones",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TipoCita",
                table: "Cita",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Cita",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "nss",
                table: "Cita",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NombreApellido",
                table: "Cita",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "MontoSeguro",
                table: "Cita",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "idSeguro",
                table: "Cita",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "idPaciente",
                table: "Cita",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<bool>(
                name: "AutorizadoPorSRL",
                table: "Cita",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescripcionEventoLaboral",
                table: "Cita",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Direccion",
                table: "Cita",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmpleadorNombre",
                table: "Cita",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmpleadorRNC",
                table: "Cita",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EsRiesgoLaboral",
                table: "Cita",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Cita",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCierre",
                table: "Cita",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaEventoLaboral",
                table: "Cita",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdSeguroRiesgoLaboral",
                table: "Cita",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumAutorizacion",
                table: "Cita",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumDiagTerapia",
                table: "Cita",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumMovContab",
                table: "Cita",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroEventoLaboral",
                table: "Cita",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservCita",
                table: "Cita",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "monto",
                table: "Cita",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "AutorizacionMedica",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdSeguro",
                table: "AutorizacionMedica",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IndSel",
                table: "AutorizacionMedica",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Lote",
                table: "AutorizacionMedica",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ncf",
                table: "AutorizacionMedica",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "autorizadoPorSRL",
                table: "AutorizacionMedica",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "descripcionEvento",
                table: "AutorizacionMedica",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "empleadorNombre",
                table: "AutorizacionMedica",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "empleadorRNC",
                table: "AutorizacionMedica",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "esEventoLaboral",
                table: "AutorizacionMedica",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "fechaEvento",
                table: "AutorizacionMedica",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "idSeguroCobertura",
                table: "AutorizacionMedica",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "numeroEventoLaboral",
                table: "AutorizacionMedica",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "tipoEvento",
                table: "AutorizacionMedica",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AppDocuments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TenantId = table.Column<int>(type: "integer", nullable: true),
                    ModuleName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Identifier = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FilePath = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    MimeType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Category = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    UploadDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Tags = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    RelatedEntityId = table.Column<int>(type: "integer", nullable: true),
                    RelatedEntityType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppDocuments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CIE10",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CIE10", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CuentaPorCobrarSeguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ReclamoSeguroId = table.Column<int>(type: "integer", nullable: false),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    SeguroId = table.Column<int>(type: "integer", nullable: false),
                    NumeroFactura = table.Column<string>(type: "text", nullable: true),
                    FechaFactura = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaVencimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MontoOriginal = table.Column<decimal>(type: "numeric", nullable: false),
                    MontoAdeudado = table.Column<decimal>(type: "numeric", nullable: false),
                    MontoPagado = table.Column<decimal>(type: "numeric", nullable: false),
                    EstadoCuenta = table.Column<string>(type: "text", nullable: true),
                    DiasVencimiento = table.Column<int>(type: "integer", nullable: false),
                    RangoAntiguedad = table.Column<string>(type: "text", nullable: true),
                    TipoPagador = table.Column<string>(type: "text", nullable: true),
                    ContactoCobranza = table.Column<string>(type: "text", nullable: true),
                    UltimaGestionCobranza = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    AccionCobranza = table.Column<string>(type: "text", nullable: true),
                    ObservacionesCobranza = table.Column<string>(type: "text", nullable: true),
                    EnProcesoLegal = table.Column<bool>(type: "boolean", nullable: false),
                    AgenciaCobranza = table.Column<string>(type: "text", nullable: true),
                    ComisionCobranza = table.Column<decimal>(type: "numeric", nullable: true),
                    RequiereAtencionEspecial = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CuentaPorCobrarSeguro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DocumentoMedico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CodigoDocumento = table.Column<string>(type: "text", nullable: true),
                    PacienteId = table.Column<int>(type: "integer", nullable: true),
                    CitaId = table.Column<int>(type: "integer", nullable: true),
                    ReclamoSeguroId = table.Column<int>(type: "integer", nullable: true),
                    TipoDocumento = table.Column<string>(type: "text", nullable: true),
                    Categoria = table.Column<string>(type: "text", nullable: true),
                    Titulo = table.Column<string>(type: "text", nullable: true),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    RutaArchivo = table.Column<string>(type: "text", nullable: true),
                    NombreArchivo = table.Column<string>(type: "text", nullable: true),
                    ExtensionArchivo = table.Column<string>(type: "text", nullable: true),
                    TamanoArchivo = table.Column<long>(type: "bigint", nullable: false),
                    MimeType = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaDocumento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    MedicoResponsable = table.Column<string>(type: "text", nullable: true),
                    NivelConfidencialidad = table.Column<string>(type: "text", nullable: true),
                    RequiereAutorizacion = table.Column<bool>(type: "boolean", nullable: false),
                    AutorizadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaAutorizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EstadoDocumento = table.Column<string>(type: "text", nullable: true),
                    EsFirmadoDigitalmente = table.Column<bool>(type: "boolean", nullable: false),
                    FirmaDigital = table.Column<string>(type: "text", nullable: true),
                    ChecksumDocumento = table.Column<string>(type: "text", nullable: true),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    DocumentoPadreId = table.Column<int>(type: "integer", nullable: true),
                    Etiquetas = table.Column<string>(type: "text", nullable: true),
                    MetadatosAdicionales = table.Column<string>(type: "text", nullable: true),
                    FechaRetencion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PoliticaRetencion = table.Column<string>(type: "text", nullable: true),
                    EsArchivado = table.Column<bool>(type: "boolean", nullable: false),
                    FechaArchivado = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UbicacionFisica = table.Column<string>(type: "text", nullable: true),
                    CodigoBarras = table.Column<string>(type: "text", nullable: true),
                    QRCode = table.Column<string>(type: "text", nullable: true),
                    IndiceTexto = table.Column<string>(type: "text", nullable: true),
                    FechaUltimoAcceso = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ContadorAccesos = table.Column<int>(type: "integer", nullable: false),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentoMedico", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ElegibilidadBeneficios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    SeguroId = table.Column<int>(type: "integer", nullable: false),
                    NumeroPoliza = table.Column<string>(type: "text", nullable: true),
                    FechaVerificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EstadoElegibilidad = table.Column<string>(type: "text", nullable: true),
                    MontoCobertura = table.Column<decimal>(type: "numeric", nullable: false),
                    MontoDeducible = table.Column<decimal>(type: "numeric", nullable: false),
                    MontoCopagoConsulta = table.Column<decimal>(type: "numeric", nullable: false),
                    MontoCopagoMedicamentos = table.Column<decimal>(type: "numeric", nullable: false),
                    PlanCobertura = table.Column<string>(type: "text", nullable: true),
                    FechaInicioCobertura = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFinCobertura = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TipoAfiliacion = table.Column<string>(type: "text", nullable: true),
                    GrupoBeneficiario = table.Column<string>(type: "text", nullable: true),
                    ServiciosCubiertos = table.Column<string>(type: "text", nullable: true),
                    LimitacionesEspeciales = table.Column<string>(type: "text", nullable: true),
                    ObservacionesElegibilidad = table.Column<string>(type: "text", nullable: true),
                    RequierePreautorizacion = table.Column<bool>(type: "boolean", nullable: false),
                    ProveedorPreferido = table.Column<string>(type: "text", nullable: true),
                    FechaUltimaActualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ActualizadoPor = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElegibilidadBeneficios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EvaluacionCategoria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    rangotexto = table.Column<string>(type: "text", nullable: true),
                    rangonumerico = table.Column<decimal>(type: "numeric", nullable: false),
                    promedioevaluacion = table.Column<decimal>(type: "numeric", nullable: false),
                    nombrecategoria = table.Column<string>(type: "text", nullable: true),
                    nombreaplicacion = table.Column<string>(type: "text", nullable: true),
                    cuadrante = table.Column<string>(type: "text", nullable: true),
                    subCuadrante = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluacionCategoria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventoAuditoria",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TipoEvento = table.Column<string>(type: "text", nullable: true),
                    CategoriaEvento = table.Column<string>(type: "text", nullable: true),
                    AccionEjecutada = table.Column<string>(type: "text", nullable: true),
                    EntidadAfectada = table.Column<string>(type: "text", nullable: true),
                    EntidadId = table.Column<int>(type: "integer", nullable: true),
                    UsuarioId = table.Column<string>(type: "text", nullable: true),
                    NombreUsuario = table.Column<string>(type: "text", nullable: true),
                    RolUsuario = table.Column<string>(type: "text", nullable: true),
                    FechaEvento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DireccionIP = table.Column<string>(type: "text", nullable: true),
                    UserAgent = table.Column<string>(type: "text", nullable: true),
                    SesionId = table.Column<string>(type: "text", nullable: true),
                    ModuloSistema = table.Column<string>(type: "text", nullable: true),
                    DescripcionEvento = table.Column<string>(type: "text", nullable: true),
                    ValoresAnteriores = table.Column<string>(type: "text", nullable: true),
                    ValoresNuevos = table.Column<string>(type: "text", nullable: true),
                    MetadatosAdicionales = table.Column<string>(type: "text", nullable: true),
                    NivelSeveridad = table.Column<string>(type: "text", nullable: true),
                    EsEventoCritico = table.Column<bool>(type: "boolean", nullable: false),
                    RequiereInvestigacion = table.Column<bool>(type: "boolean", nullable: false),
                    MotivoAcceso = table.Column<string>(type: "text", nullable: true),
                    AccesoAutorizado = table.Column<bool>(type: "boolean", nullable: false),
                    JustificacionAcceso = table.Column<string>(type: "text", nullable: true),
                    PacienteAfectado = table.Column<string>(type: "text", nullable: true),
                    ContieneInformacionSensible = table.Column<bool>(type: "boolean", nullable: false),
                    HashIntegridad = table.Column<string>(type: "text", nullable: true),
                    FirmaDigital = table.Column<string>(type: "text", nullable: true),
                    EsInmutable = table.Column<bool>(type: "boolean", nullable: false),
                    OrigenEvento = table.Column<string>(type: "text", nullable: true),
                    VersionAplicacion = table.Column<string>(type: "text", nullable: true),
                    EventoPadreId = table.Column<long>(type: "bigint", nullable: true),
                    CorrelacionId = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventoAuditoria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamenFisicoPaciente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdPaciente = table.Column<int>(type: "integer", nullable: true),
                    Pregunta = table.Column<string>(type: "text", nullable: true),
                    Respuesta1 = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Respuesta2 = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Respuesta3 = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Respuesta4 = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Respuesta5 = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Comentarios = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Caracteristica = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Especialidad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    ordengrupo = table.Column<int>(type: "integer", nullable: false),
                    TipoPersona = table.Column<string>(type: "text", nullable: true),
                    respuestaseleccionada = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamenFisicoPaciente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HistoriaClinicaPaciente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdPaciente = table.Column<int>(type: "integer", nullable: true),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Usuario = table.Column<string>(type: "text", nullable: true),
                    Notas = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoriaClinicaPaciente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IndicadorCalidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CodigoIndicador = table.Column<string>(type: "text", nullable: true),
                    NombreIndicador = table.Column<string>(type: "text", nullable: true),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    CategoriaIndicador = table.Column<string>(type: "text", nullable: true),
                    AreaAplicacion = table.Column<string>(type: "text", nullable: true),
                    TipoMedicion = table.Column<string>(type: "text", nullable: true),
                    Formula = table.Column<string>(type: "text", nullable: true),
                    MetaObjetivo = table.Column<decimal>(type: "numeric", nullable: true),
                    UmbralAceptable = table.Column<decimal>(type: "numeric", nullable: true),
                    UmbralCritico = table.Column<decimal>(type: "numeric", nullable: true),
                    UnidadMedida = table.Column<string>(type: "text", nullable: true),
                    FrecuenciaMedicion = table.Column<string>(type: "text", nullable: true),
                    ResponsableIndicador = table.Column<string>(type: "text", nullable: true),
                    FuenteDatos = table.Column<string>(type: "text", nullable: true),
                    MetodologiaCalculo = table.Column<string>(type: "text", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false),
                    FechaImplementacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaDiscontinuacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EstandarReferencia = table.Column<string>(type: "text", nullable: true),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicadorCalidad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MedicionCalidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IndicadorCalidadId = table.Column<int>(type: "integer", nullable: false),
                    FechaMedicion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PeriodoMedicion = table.Column<string>(type: "text", nullable: true),
                    ValorNumerador = table.Column<decimal>(type: "numeric", nullable: false),
                    ValorDenominador = table.Column<decimal>(type: "numeric", nullable: false),
                    ValorCalculado = table.Column<decimal>(type: "numeric", nullable: false),
                    UnidadResultado = table.Column<string>(type: "text", nullable: true),
                    EstatusResultado = table.Column<string>(type: "text", nullable: true),
                    VariacionAnterior = table.Column<string>(type: "text", nullable: true),
                    PorcentajeVariacion = table.Column<decimal>(type: "numeric", nullable: true),
                    AnalisisTendencia = table.Column<string>(type: "text", nullable: true),
                    AccionesRequeridas = table.Column<string>(type: "text", nullable: true),
                    ResponsableAccion = table.Column<string>(type: "text", nullable: true),
                    FechaAccion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ObservacionesMedicion = table.Column<string>(type: "text", nullable: true),
                    MetodologiaAplicada = table.Column<string>(type: "text", nullable: true),
                    FuenteDatosUtilizada = table.Column<string>(type: "text", nullable: true),
                    DatoValidado = table.Column<bool>(type: "boolean", nullable: false),
                    ValidadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaValidacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DepartamentoResponsable = table.Column<string>(type: "text", nullable: true),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicionCalidad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PagoSeguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TenantId = table.Column<int>(type: "integer", nullable: true),
                    IdAutorizacion = table.Column<int>(type: "integer", nullable: false),
                    NoAutorizacion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IdSeguro = table.Column<int>(type: "integer", nullable: false),
                    MontoPagado = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    FechaPago = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ReferenciaPago = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Observaciones = table.Column<string>(type: "text", nullable: true),
                    ArchivoOrigen = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    UsuarioRegistro = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true),
                    DeletionTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PagoSeguro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Preautorizacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NumeroPreautorizacion = table.Column<string>(type: "text", nullable: true),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    SeguroId = table.Column<int>(type: "integer", nullable: false),
                    CitaId = table.Column<int>(type: "integer", nullable: false),
                    TipoServicio = table.Column<string>(type: "text", nullable: true),
                    CodigoServicio = table.Column<string>(type: "text", nullable: true),
                    DescripcionServicio = table.Column<string>(type: "text", nullable: true),
                    FechaSolicitud = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaAprobacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaVencimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EstadoPreautorizacion = table.Column<string>(type: "text", nullable: true),
                    MontoSolicitado = table.Column<decimal>(type: "numeric", nullable: false),
                    MontoAprobado = table.Column<decimal>(type: "numeric", nullable: false),
                    JustificacionMedica = table.Column<string>(type: "text", nullable: true),
                    DiagnosticoPrincipal = table.Column<string>(type: "text", nullable: true),
                    DiagnosticosSecundarios = table.Column<string>(type: "text", nullable: true),
                    MedicoSolicitante = table.Column<string>(type: "text", nullable: true),
                    ContactoSeguro = table.Column<string>(type: "text", nullable: true),
                    NumeroReferenciaSeguro = table.Column<string>(type: "text", nullable: true),
                    ObservacionesSeguro = table.Column<string>(type: "text", nullable: true),
                    CondicionesAprobacion = table.Column<string>(type: "text", nullable: true),
                    CantidadSesionesAprobadas = table.Column<int>(type: "integer", nullable: true),
                    ProveedorAutorizado = table.Column<string>(type: "text", nullable: true),
                    RequiereRevalidacion = table.Column<bool>(type: "boolean", nullable: false),
                    FechaProximaRevalidacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DocumentosAdjuntos = table.Column<string>(type: "text", nullable: true),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Preautorizacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recetario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdPaciente = table.Column<int>(type: "integer", nullable: true),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Usuario = table.Column<string>(type: "text", nullable: true),
                    Notas = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recetario", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReclamoSeguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NumeroReclamo = table.Column<string>(type: "text", nullable: true),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    SeguroId = table.Column<int>(type: "integer", nullable: false),
                    CitaId = table.Column<int>(type: "integer", nullable: true),
                    PreautorizacionId = table.Column<int>(type: "integer", nullable: true),
                    TipoReclamo = table.Column<string>(type: "text", nullable: true),
                    FechaServicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaEnvioReclamo = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EstadoReclamo = table.Column<string>(type: "text", nullable: true),
                    MontoReclamado = table.Column<decimal>(type: "numeric", nullable: false),
                    MontoAprobado = table.Column<decimal>(type: "numeric", nullable: true),
                    MontoPagado = table.Column<decimal>(type: "numeric", nullable: true),
                    MontoDeducible = table.Column<decimal>(type: "numeric", nullable: true),
                    MontoCopago = table.Column<decimal>(type: "numeric", nullable: true),
                    DiagnosticoPrincipal = table.Column<string>(type: "text", nullable: true),
                    DiagnosticosSecundarios = table.Column<string>(type: "text", nullable: true),
                    ProcedimientosRealizados = table.Column<string>(type: "text", nullable: true),
                    MedicoTratante = table.Column<string>(type: "text", nullable: true),
                    CentroAtencion = table.Column<string>(type: "text", nullable: true),
                    NumeroFactura = table.Column<string>(type: "text", nullable: true),
                    FechaRespuestaSeguro = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ObservacionesSeguro = table.Column<string>(type: "text", nullable: true),
                    MotivoRechazo = table.Column<string>(type: "text", nullable: true),
                    NumeroAutorizacionPago = table.Column<string>(type: "text", nullable: true),
                    FechaPago = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FormaPago = table.Column<string>(type: "text", nullable: true),
                    NumeroReferenciaPago = table.Column<string>(type: "text", nullable: true),
                    RequiereDocumentacionAdicional = table.Column<bool>(type: "boolean", nullable: false),
                    DocumentosFaltantes = table.Column<string>(type: "text", nullable: true),
                    NumeroLote = table.Column<string>(type: "text", nullable: true),
                    FormatoEnvio = table.Column<string>(type: "text", nullable: true),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReclamoSeguro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RespuestaExamenFisico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ExamenFisicoId = table.Column<int>(type: "integer", nullable: false),
                    Pregunta = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    RespuestaSeleccionada = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Comentarios = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RespuestaExamenFisico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RespuestaExamenFisico_ExamenFisico_ExamenFisicoId",
                        column: x => x.ExamenFisicoId,
                        principalTable: "ExamenFisico",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RespuestaExamenFisico_ExamenFisicoId",
                table: "RespuestaExamenFisico",
                column: "ExamenFisicoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppDocuments");

            migrationBuilder.DropTable(
                name: "CIE10");

            migrationBuilder.DropTable(
                name: "CuentaPorCobrarSeguro");

            migrationBuilder.DropTable(
                name: "DocumentoMedico");

            migrationBuilder.DropTable(
                name: "ElegibilidadBeneficios");

            migrationBuilder.DropTable(
                name: "EvaluacionCategoria");

            migrationBuilder.DropTable(
                name: "EventoAuditoria");

            migrationBuilder.DropTable(
                name: "ExamenFisicoPaciente");

            migrationBuilder.DropTable(
                name: "HistoriaClinicaPaciente");

            migrationBuilder.DropTable(
                name: "IndicadorCalidad");

            migrationBuilder.DropTable(
                name: "MedicionCalidad");

            migrationBuilder.DropTable(
                name: "PagoSeguro");

            migrationBuilder.DropTable(
                name: "Preautorizacion");

            migrationBuilder.DropTable(
                name: "Recetario");

            migrationBuilder.DropTable(
                name: "ReclamoSeguro");

            migrationBuilder.DropTable(
                name: "RespuestaExamenFisico");

            migrationBuilder.DropColumn(
                name: "PagoDiferencia",
                table: "Seguros");

            migrationBuilder.DropColumn(
                name: "esRiesgoLaboral",
                table: "Seguros");

            migrationBuilder.DropColumn(
                name: "ActualizadoPor",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "Ciudad",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "CodigoPostal",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "ContactoEmergenciaNombre",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "ContactoEmergenciaRelacion",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "ContactoEmergenciaTelefono",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "CorreoAlternativo",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "EmpleadorActual",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "EstadoCivil",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "FechaUltimaActualizacion",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "IdiomaPreferido",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "LugarNacimiento",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "Nacionalidad",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "ObservacionesEspeciales",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "Ocupacion",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "Pais",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "PreferenciasComunicacion",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "Provincia",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "RequiereAsistenciaEspecial",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "RequiereTraductor",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "TelefonoAlternativo",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "TieneDiscapacidad",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "TipoDiscapacidad",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "numeroInternoHabilitado",
                table: "Paciente");

            migrationBuilder.DropColumn(
                name: "Caracteristica",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "Comentarios",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "Especialidad",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "Respuesta1",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "Respuesta2",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "Respuesta3",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "Respuesta4",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "Respuesta5",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "TipoPersona",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "respuestaseleccionada",
                table: "ExamenFisico");

            migrationBuilder.DropColumn(
                name: "Cargo",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "Departamento",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "EsExentoISR",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "EstadoCivil",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "FechaFinContrato",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "FechaNacimiento",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "NumeroCuentaBanco",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "NumeroHijos",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "NumeroSeguroSocial",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "SalarioMinimoAplicable",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "Sector",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "TipoContrato",
                table: "Empleados");

            migrationBuilder.DropColumn(
                name: "HistEnf_Act_Texto",
                table: "Diagnostico");

            migrationBuilder.DropColumn(
                name: "IndMovDificultaMarcha",
                table: "Diagnostico");

            migrationBuilder.DropColumn(
                name: "IndMovDolor",
                table: "Diagnostico");

            migrationBuilder.DropColumn(
                name: "IndMovEdema",
                table: "Diagnostico");

            migrationBuilder.DropColumn(
                name: "IndMovFaltaMovilidad",
                table: "Diagnostico");

            migrationBuilder.DropColumn(
                name: "IndMovTrastornoDesarrollo",
                table: "Diagnostico");

            migrationBuilder.DropColumn(
                name: "TerapiaOcupacional",
                table: "Diagnostico");

            migrationBuilder.DropColumn(
                name: "UserTerapista",
                table: "Diagnostico");

            migrationBuilder.DropColumn(
                name: "AplicaTopeTSS",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "CategoriaDeduccion",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "CodigoDGII",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "CodigoTSS",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "EsAporteAFP",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "EsAporteINFOTEP",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "EsAporteSFS",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "EsAporteSRL",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "OrdenPrioridad",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "PorcentajeMaximoDescuento",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "PorcentajeRiesgoSRL",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "RequiereAutorizacion",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "TipoTSS",
                table: "ConceptoDeducciones");

            migrationBuilder.DropColumn(
                name: "AutorizadoPorSRL",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "DescripcionEventoLaboral",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "Direccion",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "EmpleadorNombre",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "EmpleadorRNC",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "EsRiesgoLaboral",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "FechaCierre",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "FechaEventoLaboral",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "IdSeguroRiesgoLaboral",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "NumAutorizacion",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "NumDiagTerapia",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "NumMovContab",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "NumeroEventoLaboral",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "ObservCita",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "monto",
                table: "Cita");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "IdSeguro",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "IndSel",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "Lote",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "Ncf",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "autorizadoPorSRL",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "descripcionEvento",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "empleadorNombre",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "empleadorRNC",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "esEventoLaboral",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "fechaEvento",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "idSeguroCobertura",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "numeroEventoLaboral",
                table: "AutorizacionMedica");

            migrationBuilder.DropColumn(
                name: "tipoEvento",
                table: "AutorizacionMedica");

            migrationBuilder.RenameColumn(
                name: "ordengrupo",
                table: "ExamenFisico",
                newName: "IdPregunta");

            migrationBuilder.RenameColumn(
                name: "Orden",
                table: "ExamenFisico",
                newName: "IdPaciente");

            migrationBuilder.RenameColumn(
                name: "nss",
                table: "Cita",
                newName: "Nss");

            migrationBuilder.RenameColumn(
                name: "idSeguro",
                table: "Cita",
                newName: "IdSeguro");

            migrationBuilder.RenameColumn(
                name: "idPaciente",
                table: "Cita",
                newName: "IdPaciente");

            migrationBuilder.RenameColumn(
                name: "identificacion",
                table: "Cita",
                newName: "dias");

            migrationBuilder.RenameColumn(
                name: "UserTerapista",
                table: "Cita",
                newName: "MotivoCita");

            migrationBuilder.RenameColumn(
                name: "ObservTerapia",
                table: "Cita",
                newName: "AutorizacionMed");

            migrationBuilder.RenameColumn(
                name: "Minuto",
                table: "Cita",
                newName: "noreferencia");

            migrationBuilder.RenameColumn(
                name: "Hora",
                table: "Cita",
                newName: "MontoTotal");

            migrationBuilder.AddColumn<int>(
                name: "ExamenFisicoId",
                table: "ExamenRespuesta",
                type: "integer",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Pregunta",
                table: "ExamenFisico",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Nss",
                table: "Cita",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdSeguro",
                table: "Cita",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdPaciente",
                table: "Cita",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TipoCita",
                table: "Cita",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Telefono",
                table: "Cita",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NombreApellido",
                table: "Cita",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<int>(
                name: "MontoSeguro",
                table: "Cita",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CantTerapia",
                table: "Cita",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MontoEfectivo",
                table: "Cita",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "AntecedenteFamiliar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Hermanos = table.Column<string>(type: "text", nullable: true),
                    Hijos = table.Column<string>(type: "text", nullable: true),
                    IdPaciente = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Madre = table.Column<string>(type: "text", nullable: true),
                    Padre = table.Column<string>(type: "text", nullable: true),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AntecedenteFamiliar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AntecendetePersonalNoPatologico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Alergias = table.Column<string>(type: "text", nullable: true),
                    Cirugia = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IdPaciente = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    Transfuciones = table.Column<string>(type: "text", nullable: true),
                    Trauma = table.Column<string>(type: "text", nullable: true),
                    UserName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AntecendetePersonalNoPatologico", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AntecendetePersonalPatologico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Adolecencia = table.Column<string>(type: "text", nullable: true),
                    Adultez = table.Column<string>(type: "text", nullable: true),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IdPaciente = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Ninez = table.Column<string>(type: "text", nullable: true),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AntecendetePersonalPatologico", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DesarrolloPsicomotor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DesarrBipedestacion = table.Column<string>(type: "text", nullable: true),
                    DesarrBisilabo = table.Column<string>(type: "text", nullable: true),
                    DesarrControlCefalico = table.Column<string>(type: "text", nullable: true),
                    DesarrControlTronco = table.Column<string>(type: "text", nullable: true),
                    DesarrCuatroPuntos = table.Column<string>(type: "text", nullable: true),
                    DesarrDeambulacionIndependiente = table.Column<string>(type: "text", nullable: true),
                    DesarrDeambulacionasistida = table.Column<string>(type: "text", nullable: true),
                    DesarrGateo = table.Column<string>(type: "text", nullable: true),
                    DesarrRolos = table.Column<string>(type: "text", nullable: true),
                    DesarrSedestacion = table.Column<string>(type: "text", nullable: true),
                    DesarrSonrisaSocial = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IdPaciente = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DesarrolloPsicomotor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HabitosToxico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Cantidad = table.Column<int>(type: "integer", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    HabitoToxico = table.Column<string>(type: "text", nullable: true),
                    IdPaciente = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    TipoHabitoTexico = table.Column<string>(type: "text", nullable: true),
                    UserName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HabitosToxico", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Seguro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Contacto = table.Column<string>(type: "text", nullable: true),
                    Correo = table.Column<string>(type: "text", nullable: true),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    Direccion = table.Column<string>(type: "text", nullable: true),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    RNC = table.Column<string>(type: "text", nullable: true),
                    Telefono = table.Column<string>(type: "text", nullable: true),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seguro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tema",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    NombreTema = table.Column<string>(type: "text", nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    TenantId = table.Column<int>(type: "integer", nullable: false),
                    UserName = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tema", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pregunta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    PreguntaTexto = table.Column<string>(type: "text", nullable: false),
                    TemaId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pregunta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pregunta_Tema_TemaId",
                        column: x => x.TemaId,
                        principalTable: "Tema",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Respuesta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    Orden = table.Column<int>(type: "integer", nullable: false),
                    PreguntaId = table.Column<int>(type: "integer", nullable: false),
                    RespuestaTexto = table.Column<string>(type: "text", nullable: false),
                    TipoDato = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Respuesta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Respuesta_Pregunta_PreguntaId",
                        column: x => x.PreguntaId,
                        principalTable: "Pregunta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExamenRespuesta_ExamenFisicoId",
                table: "ExamenRespuesta",
                column: "ExamenFisicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pregunta_TemaId",
                table: "Pregunta",
                column: "TemaId");

            migrationBuilder.CreateIndex(
                name: "IX_Respuesta_PreguntaId",
                table: "Respuesta",
                column: "PreguntaId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExamenRespuesta_ExamenFisico_ExamenFisicoId",
                table: "ExamenRespuesta",
                column: "ExamenFisicoId",
                principalTable: "ExamenFisico",
                principalColumn: "Id");
        }
    }
}
