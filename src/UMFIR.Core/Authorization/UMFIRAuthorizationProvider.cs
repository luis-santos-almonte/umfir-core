using Abp.Authorization;
using Abp.Localization;
using Abp.MultiTenancy;

namespace UMFIR.Authorization
{
    public class UMFIRAuthorizationProvider : AuthorizationProvider
    {
        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            context.CreatePermission(PermissionNames.Pages_Users, L("Users"));
            context.CreatePermission(PermissionNames.Pages_Users_Activation, L("UsersActivation"));
            context.CreatePermission(PermissionNames.Pages_Roles, L("Roles"));
            context.CreatePermission(PermissionNames.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);

             
            context.CreatePermission(PermissionNames.Pages_Pacientes, L("Pacientes"));
            context.CreatePermission(PermissionNames.Pages_AntecedenteFamiliar, L("AntecedenteFamiliar"));
            context.CreatePermission(PermissionNames.Pages_AntecedentePersonalNoPatologico, L("AntecedentePersonalNoPatologico"));
            context.CreatePermission(PermissionNames.Pages_AntecedentePersonalPatologico, L("AntecedentePersonalPatologico"));
            context.CreatePermission(PermissionNames.Pages_AutorizacionMedica, L("AutorizacionMedica"));
            context.CreatePermission(PermissionNames.Pages_DesarrolloPsicomotor, L("DesarrolloPsicomotor"));
            context.CreatePermission(PermissionNames.Pages_Diagnostico, L("Diagnostico"));
            context.CreatePermission(PermissionNames.Pages_DirListaValores, L("DirListaValores"));
            context.CreatePermission(PermissionNames.Pages_ListaValores, L("ListaValores"));
            context.CreatePermission(PermissionNames.Pages_ExamenFisico, L("ExamenFisico"));
            context.CreatePermission(PermissionNames.Pages_MotivoConsulta, L("MotivoConsulta"));
            context.CreatePermission(PermissionNames.Pages_HabitosToxico, L("HabitosToxico"));
            context.CreatePermission(PermissionNames.Pages_Tema, L("Tema"));
            context.CreatePermission(PermissionNames.Pages_Citas, L("Citas"));
            context.CreatePermission(PermissionNames.Pages_Seguros, L("Seguros"));
            context.CreatePermission(PermissionNames.Pages_HistorialClinicoActual, L("HistorialClinicoActual"));

            context.CreatePermission(PermissionNames.Pages_Beneficios, L("Beneficios"));

            context.CreatePermission(PermissionNames.Pages_Ingresos, L("Ingresos"));
         context.CreatePermission(PermissionNames.Pages_Deducciones, L("Deducciones"));
         context.CreatePermission(PermissionNames.Pages_ISR, L("ISR"));
         context.CreatePermission(PermissionNames.Pages_Prestamos, L("Prestamos"));
            context.CreatePermission(PermissionNames.Pages_Comprobantes, L("Comprobantes"));
         context.CreatePermission(PermissionNames.Pages_ComprobanteDetalles, L("ComprobanteDetalles"));
         context.CreatePermission(PermissionNames.Pages_ActivosFijos, L("ActivosFijos"));
         context.CreatePermission(PermissionNames.Pages_Empleados, L("Empleados"));
         context.CreatePermission(PermissionNames.Pages_GruposActivos, L("GruposActivos"));
         context.CreatePermission(PermissionNames.Pages_Materiales, L("Materiales"));
         context.CreatePermission(PermissionNames.Pages_MovimientosActivos, L("MovimientosActivos"));
         context.CreatePermission(PermissionNames.Pages_MovimientosMateriales, L("MovimientosMateriales"));
         context.CreatePermission(PermissionNames.Pages_MovimientosNomina, L("MovimientosNomina"));
            context.CreatePermission(PermissionNames.Pages_ResumenesNomina, L("ResumenesNomina"));
    }

        private static ILocalizableString L(string name)
        {
            return new LocalizableString(name, UMFIRConsts.LocalizationSourceName);
        }
    }
}
