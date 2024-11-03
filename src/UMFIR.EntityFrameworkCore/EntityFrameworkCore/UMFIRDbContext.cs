using Microsoft.EntityFrameworkCore;
using Abp.Zero.EntityFrameworkCore;
using UMFIR.Authorization.Roles;
using UMFIR.Authorization.Users;
using UMFIR.MultiTenancy;
using Abp.Localization;
using UMFIR.Entidades.ActivoFijo;
using UMFIR.Entidades.Comprobante;
using UMFIR.Entidades.ComprobanteDetalle;
using UMFIR.Entidades.ConceptoBeneficio;
using UMFIR.Entidades.ConceptoDeduccion;
using UMFIR.Entidades.ConceptoIngreso;
using UMFIR.Entidades.ConceptoISR;
using UMFIR.Entidades.ConceptoPrestamo;
using UMFIR.Entidades.Empleado;
using UMFIR.Entidades.GrupoActivo;
using UMFIR.Entidades.Material;
using UMFIR.Entidades.MovimientoActivo;
using UMFIR.Entidades.MovimientoMaterial;
using UMFIR.Entidades.MovimientosNomina;
using UMFIR.Entidades.ResumenesNomina;
using UMFIR.Entidades.SeguroNs;
using Castle.Windsor.Diagnostics;
using UMFIR.Entidades.AntecedentePersonalNoPatologicoNs;
using UMFIR.Entidades.AntecedentePersonalPatologicoNs;
using UMFIR.Entidades.AntecedentHeredoFamiliarNs;
using UMFIR.Entidades.AutorizacionMedicaNs;
using UMFIR.Entidades.CitaNs;
using UMFIR.Entidades.DesarrolloPsicomotorNs;
using UMFIR.Entidades.DiagnosticoNs;
using UMFIR.Entidades.Dir_ListaValoresNs;
using UMFIR.Entidades.ExamenFisicoNs;
using UMFIR.Entidades.HabitosToxicoNs;
using UMFIR.Entidades.HistorialClinicoActualNs;
using UMFIR.Entidades.ListaValoresNs;
using UMFIR.Entidades.MotivoConsultaNs;
using UMFIR.Entidades.PacienteNs;
using UMFIR.Entidades.PreguntasNs;
using UMFIR.Entidades.RepuestaNS;
using UMFIR.Entidades.TemasNs;

namespace UMFIR.EntityFrameworkCore
{
    public class UMFIRDbContext : AbpZeroDbContext<Tenant, Role, User, UMFIRDbContext>
    {
        public DbSet<Cita> Cita { get; set; }
        public DbSet<Paciente> Paciente { get; set; }
        public DbSet<Dir_ListaValores> Dir_ListaValores { get; set; }
        public DbSet<ListaValores> ListaValores { get; set; }
        public DbSet<HistorialClinicoActual> HistorialClinicoActual { get; set; }
        public DbSet<Seguro> Seguro { get; set; }
        public DbSet<AntecendetePersonalPatologico> AntecendetePersonalPatologico { get; set; }
        public DbSet<AntecendetePersonalNoPatologico> AntecendetePersonalNoPatologico { get; set; }
        public DbSet<AntecedenteFamiliar> AntecedenteFamiliar { get; set; }
        public DbSet<MotivoConsulta> MotivoConsulta { get; set; }
        public DbSet<HabitosToxico> HabitosToxico { get; set; }
        public DbSet<Diagnostico> Diagnostico { get; set; }
        public DbSet<DesarrolloPsicomotor> DesarrolloPsicomotor { get; set; }
        public DbSet<AutorizacionMedica> AutorizacionMedica { get; set; }
        public DbSet<Tema> Tema { get; set; }
        public DbSet<Pregunta> Pregunta { get; set; }
        public DbSet<Respuesta> Respuesta { get; set; }
        public DbSet<ExamenFisico> ExamenFisico { get; set; }
        public DbSet<ExamenRespuesta> ExamenRespuesta { get; set; }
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
        }
    }
}
