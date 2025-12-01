using Abp.Localization;
using Abp.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UMFIR.Authorization.Roles;
using UMFIR.Authorization.Users;
using UMFIR.Entidades.ActivoFijo;
using UMFIR.Entidades.AntecedentePersonalNoPatologicoNs;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs;
using UMFIR.Entidades.AntecedentHeredoFamiliarNs;
using UMFIR.Entidades.AutorizacionMedicaNs;
using UMFIR.Entidades.CitaNs;
using UMFIR.Entidades.Comprobante;
using UMFIR.Entidades.ComprobanteDetalle;
using UMFIR.Entidades.ConceptoBeneficio;
using UMFIR.Entidades.ConceptoDeduccion;
using UMFIR.Entidades.ConceptoIngreso;
using UMFIR.Entidades.ConceptoISR;
using UMFIR.Entidades.ConceptoPrestamo;
using UMFIR.Entidades.CuentasPorCobrarNs;
using UMFIR.Entidades.DesarrolloPsicomotorNs;
using UMFIR.Entidades.DiagnosticoNs;
using UMFIR.Entidades.Dir_ListaValoresNs;
using UMFIR.Entidades.Empleado;
using UMFIR.Entidades.EvalucacionCategoriaNs;
using UMFIR.Entidades.ExamenFisicoNs;
using UMFIR.Entidades.GrupoActivo;
using UMFIR.Entidades.HabitosToxicoNs;
using UMFIR.Entidades.HistorialClinicoActualNs;
using UMFIR.Entidades.ListaValoresNs;
using UMFIR.Entidades.Material;
using UMFIR.Entidades.MotivoConsultaNs;
using UMFIR.Entidades.MovimientoActivo;
using UMFIR.Entidades.MovimientoMaterial;
using UMFIR.Entidades.MovimientosNomina;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.PacienteNs.Dto;
using UMFIR.Entidades.RepuestaNS;
using UMFIR.Entidades.ResumenesNomina;
using UMFIR.Entidades.SeguroNs;
using UMFIR.Entidades.ElegibilidadBeneficios;
using UMFIR.Entidades.PreautorizacionNs;
using UMFIR.Entidades.ReclamosFacturacionNs;
using UMFIR.Entidades.GestionDocumentalNs;
using UMFIR.Entidades.CalidadAseguramientoNs;
using UMFIR.Entidades.AuditoriaLogNs;
using UMFIR.Entidades.ContabilidadNs;
using UMFIR.MultiTenancy;

namespace UMFIR.EntityFrameworkCore
{
    public class UMFIRDbContext : AbpZeroDbContext<Tenant, Role, User, UMFIRDbContext>
    {


        public DbSet<ExamenFisicoPaciente> ExamenFisicoPaciente { get; set; }

        public DbSet<PagoSeguro> PagoSeguro { get; set; }
        public DbSet<ExamenFisico> ExamenFisico { get; set; }
        public DbSet<ExamenRespuesta> ExamenRespuesta { get; set; }
        public DbSet<EvaluacionCategoria> EvaluacionCategoria { get; set; }
        public DbSet<RespuestaExamenFisico> RespuestaExamenFisico { get; set; }

        public DbSet<Cita> Cita { get; set; }
        public DbSet<Paciente> Paciente { get; set; }
        public DbSet<Recetario> Recetario { get; set; }
        public DbSet<Dir_ListaValores> Dir_ListaValores { get; set; }
        public DbSet<ListaValores> ListaValores { get; set; }
        public DbSet<HistorialClinicoActual> HistorialClinicoActual { get; set; }
        // public DbSet<Seguro> Seguro { get; set; }
        public DbSet<MotivoConsulta> MotivoConsulta { get; set; }
        public DbSet<Diagnostico> Diagnostico { get; set; }
        public DbSet<AutorizacionMedica> AutorizacionMedica { get; set; }


        public DbSet<CIE10> CIE10 { get; set; }

        /* Define a DbSet for each entity of the application */
        public DbSet<ConceptoDeducciones> ConceptoDeducciones { get; set; }
        public DbSet<ConceptoBeneficios> ConceptoBeneficios { get; set; }
        public DbSet<ConceptoISR> ConceptoISR { get; set; }
        public DbSet<ConceptoIngresos> ConceptoIngresos { get; set; }
        public DbSet<ConceptoPrestamos> ConceptoPrestamos { get; set; }
        public DbSet<Empleados> Empleados { get; set; }
        public DbSet<MovimientosNomina> MovimientosNomina { get; set; }
        public DbSet<ResumenesNomina> ResumenesNomina { get; set; }
        public DbSet<ActivosFijos> ActivosFijos { get; set; }
        public DbSet<GruposActivos> GruposActivos { get; set; }
        public DbSet<Materiales> Materiales { get; set; }
        public DbSet<MovimientosActivos> MovimientosActivos { get; set; }
        public DbSet<MovimientosMateriales> MovimientosMateriales { get; set; }
        public DbSet<Comprobantes> Comprobantes { get; set; }
        public DbSet<ComprobantesDetalles> ComprobantesDetalles { get; set; }
        public DbSet<Seguros> Seguros { get; set; }
        public DbSet<HistoriaClinicaPaciente> HistoriaClinicaPaciente { get; set; }
        public DbSet<AppDocument> AppDocuments { get; set; }

        // Nuevas entidades para microservicios ERP
        public DbSet<ElegibilidadBeneficios> ElegibilidadBeneficios { get; set; }
        public DbSet<Preautorizacion> Preautorizacion { get; set; }
        public DbSet<ReclamoSeguro> ReclamoSeguro { get; set; }
        public DbSet<CuentaPorCobrarSeguro> CuentaPorCobrarSeguro { get; set; }
        public DbSet<DocumentoMedico> DocumentoMedico { get; set; }
        public DbSet<IndicadorCalidad> IndicadorCalidad { get; set; }
        public DbSet<MedicionCalidad> MedicionCalidad { get; set; }
        public DbSet<EventoAuditoria> EventoAuditoria { get; set; }

        // Entidades de Contabilidad
        public DbSet<CuentaContable> CuentasContables { get; set; }
        public DbSet<AsientoContable> AsientosContables { get; set; }
        public DbSet<DetalleAsiento> DetallesAsiento { get; set; }
        public DbSet<PeriodoContable> PeriodosContables { get; set; }
        public DbSet<CierreContable> CierresContables { get; set; }
        public DbSet<CentroCosto> CentrosCosto { get; set; }
        public DbSet<SaldoCuenta> SaldosCuenta { get; set; }
        public DbSet<ConfiguracionContable> ConfiguracionContable { get; set; }

        public UMFIRDbContext(DbContextOptions<UMFIRDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationLanguageText>()
                .Property(p => p.Value)
                .HasMaxLength(100);

            // Configuración de Contabilidad
            ConfigurarContabilidad(modelBuilder);
        }

        private void ConfigurarContabilidad(ModelBuilder modelBuilder)
        {
            // CuentaContable - Configuración de índices
            modelBuilder.Entity<CuentaContable>(entity =>
            {
                entity.HasIndex(e => e.Codigo).HasDatabaseName("IX_CuentasContables_Codigo");
                entity.HasIndex(e => e.TipoCuenta).HasDatabaseName("IX_CuentasContables_TipoCuenta");
                entity.HasIndex(e => new { e.TenantId, e.Codigo }).IsUnique().HasDatabaseName("IX_CuentasContables_Tenant_Codigo");

                // Relación jerárquica
                entity.HasOne(e => e.CuentaPadre)
                    .WithMany(e => e.CuentasHijas)
                    .HasForeignKey(e => e.CuentaPadreId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // AsientoContable - Configuración de índices
            modelBuilder.Entity<AsientoContable>(entity =>
            {
                entity.HasIndex(e => e.NumeroAsiento).HasDatabaseName("IX_AsientosContables_Numero");
                entity.HasIndex(e => e.FechaAsiento).HasDatabaseName("IX_AsientosContables_Fecha");
                entity.HasIndex(e => e.Estado).HasDatabaseName("IX_AsientosContables_Estado");
                entity.HasIndex(e => e.OrigenModulo).HasDatabaseName("IX_AsientosContables_OrigenModulo");
                entity.HasIndex(e => new { e.TenantId, e.NumeroAsiento }).IsUnique().HasDatabaseName("IX_AsientosContables_Tenant_Numero");

                entity.HasOne(e => e.PeriodoContable)
                    .WithMany(e => e.Asientos)
                    .HasForeignKey(e => e.PeriodoContableId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // DetalleAsiento - Configuración de relaciones
            modelBuilder.Entity<DetalleAsiento>(entity =>
            {
                entity.HasIndex(e => e.AsientoContableId).HasDatabaseName("IX_DetallesAsiento_AsientoId");
                entity.HasIndex(e => e.CuentaContableId).HasDatabaseName("IX_DetallesAsiento_CuentaId");

                entity.HasOne(e => e.AsientoContable)
                    .WithMany(e => e.Detalles)
                    .HasForeignKey(e => e.AsientoContableId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.CuentaContable)
                    .WithMany(e => e.DetallesAsiento)
                    .HasForeignKey(e => e.CuentaContableId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.CentroCosto)
                    .WithMany(e => e.DetallesAsiento)
                    .HasForeignKey(e => e.CentroCostoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // PeriodoContable - Configuración de índices
            modelBuilder.Entity<PeriodoContable>(entity =>
            {
                entity.HasIndex(e => new { e.Anio, e.Mes }).HasDatabaseName("IX_PeriodosContables_AnioMes");
                entity.HasIndex(e => new { e.TenantId, e.Anio, e.Mes }).IsUnique().HasDatabaseName("IX_PeriodosContables_Tenant_AnioMes");
            });

            // CierreContable - Configuración
            modelBuilder.Entity<CierreContable>(entity =>
            {
                entity.HasOne(e => e.PeriodoContable)
                    .WithMany(e => e.Cierres)
                    .HasForeignKey(e => e.PeriodoContableId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AsientoCierre)
                    .WithMany()
                    .HasForeignKey(e => e.AsientoCierreId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AsientoApertura)
                    .WithMany()
                    .HasForeignKey(e => e.AsientoAperturaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // SaldoCuenta - Configuración
            modelBuilder.Entity<SaldoCuenta>(entity =>
            {
                entity.HasIndex(e => new { e.CuentaContableId, e.PeriodoContableId }).IsUnique().HasDatabaseName("IX_SaldosCuenta_Cuenta_Periodo");

                entity.HasOne(e => e.CuentaContable)
                    .WithMany(e => e.Saldos)
                    .HasForeignKey(e => e.CuentaContableId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.PeriodoContable)
                    .WithMany(e => e.Saldos)
                    .HasForeignKey(e => e.PeriodoContableId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // CentroCosto - Configuración jerárquica
            modelBuilder.Entity<CentroCosto>(entity =>
            {
                entity.HasIndex(e => e.Codigo).HasDatabaseName("IX_CentrosCosto_Codigo");

                entity.HasOne(e => e.CentroCostoPadre)
                    .WithMany(e => e.CentrosCostoHijos)
                    .HasForeignKey(e => e.CentroCostoPadreId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ConfiguracionContable - Configuración
            modelBuilder.Entity<ConfiguracionContable>(entity =>
            {
                entity.HasIndex(e => new { e.TenantId, e.Clave }).IsUnique().HasDatabaseName("IX_ConfiguracionContable_Tenant_Clave");
            });
        }
    }
}
