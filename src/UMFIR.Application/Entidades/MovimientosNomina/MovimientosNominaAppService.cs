using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Collections.Extensions;
using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Abp.EntityFrameworkCore.Repositories;
using Abp.Extensions;
using Abp.IdentityFramework;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UMFIR.Authorization;
using UMFIR.Entidades.ConceptoBeneficio;
using UMFIR.Entidades.ConceptoDeduccion;
using UMFIR.Entidades.ConceptoIngreso;
using UMFIR.Entidades.ConceptoPrestamo;
using UMFIR.Entidades.Empleado;
using UMFIR.Entidades.Empleado.Dto;
using UMFIR.Entidades.MovimientosNomina.Dto;

namespace UMFIR.Entidades.MovimientosNomina
{
    [AbpAuthorize]
    //[AbpAuthorize(PermissionNames.Pages_MovimientosNomina)]
    public class MovimientosNominaAppService :
        AsyncCrudAppService<MovimientosNomina, MovimientosNominaDto, int, PagedMovimientosNominaResultRequestDto,
            MovimientosNominaDto, MovimientosNominaDto>, IMovimientosNominaAppService
    {
        private readonly IRepository<MovimientosNomina, int> _movimientosNominaRepository;
        private readonly IRepository<Empleados, int> _empleadosRepository;
        private readonly IRepository<ConceptoIngresos, int> _conceptoIngresosRepository;
        private readonly IRepository<ConceptoDeducciones, int> _conceptoDeduccionesRepository;
        private readonly IRepository<ConceptoBeneficios, int> _conceptoBeneficiosRepository;
        private readonly IRepository<ConceptoPrestamos, int> _conceptoPrestamosRepository;
        private readonly IRepository<ConceptoISR.ConceptoISR, int> _conceptoISRRepository;
        private readonly IRepository<ResumenesNomina.ResumenesNomina, int> _resumenesNominaRepository;
        private readonly IAbpSession _abpSession;
        private readonly LogInManager _logInManager;

        public MovimientosNominaAppService(
            IRepository<MovimientosNomina, int> movimientosNominasRepository,
            IRepository<Empleados, int> empleadosRepository,
            IRepository<ConceptoIngresos, int> conceptoIngresosRepository,
            IRepository<ConceptoDeducciones, int> conceptoDeduccionesRepository,
            IRepository<ConceptoBeneficios, int> conceptoBeneficiosRepository,
            IRepository<ConceptoPrestamos, int> conceptoPrestamosRepository,
            IRepository<ConceptoISR.ConceptoISR, int> conceptoISRRepository,
            IRepository<ResumenesNomina.ResumenesNomina, int> resumenesNominaRepository,
            IAbpSession abpSession,
            LogInManager logInManager) : base(movimientosNominasRepository)
        {
            _movimientosNominaRepository = movimientosNominasRepository;
            _empleadosRepository = empleadosRepository;
            _conceptoIngresosRepository = conceptoIngresosRepository;
            _conceptoDeduccionesRepository = conceptoDeduccionesRepository;
            _conceptoBeneficiosRepository = conceptoBeneficiosRepository;
            _conceptoPrestamosRepository = conceptoPrestamosRepository;
            _conceptoISRRepository = conceptoISRRepository;
            _resumenesNominaRepository = resumenesNominaRepository;
            _abpSession = abpSession;
            _logInManager = logInManager;
        }

        public override async Task<MovimientosNominaDto> CreateAsync(MovimientosNominaDto input)
        {
            CheckCreatePermission();
            var movimientosNomina = ObjectMapper.Map<MovimientosNomina>(input);

            movimientosNomina.IDEmpleado = input.IDEmpleado;
            movimientosNomina.IDConceptoIngreso = input.IDConceptoIngreso;
            movimientosNomina.IDConceptoDeduccion = input.IDConceptoDeduccion;
            movimientosNomina.IDConceptoBeneficio = input.IDConceptoBeneficio;
            movimientosNomina.IDConceptoISR = input.IDConceptoISR;
            movimientosNomina.IDConceptoPrestamo = input.IDConceptoPrestamo;
            movimientosNomina.Fecha = input.Fecha;
            movimientosNomina.Monto = input.Monto;
            movimientosNomina.Porcentaje = input.Porcentaje;
            movimientosNomina.IsActive = input.IsActive;
            movimientosNomina.Estado = "Pendiente";

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(MovimientosNomina), input.Id);
            }

            movimientosNomina.TenantId = _abpSession.TenantId.Value;
            movimientosNomina.CreatedAt = DateTime.Now;
            movimientosNomina.UpdatedAt = DateTime.Now;

            var result = await _movimientosNominaRepository.InsertAsync(movimientosNomina);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(result);
        }

        public async Task<bool> AsignarConceptos(List<MovimientosNominaDto> inputs, bool isUpdate, DateTime? fecha)
        {
            try
            {
                CheckCreatePermission();
                List<MovimientosNomina> movimientos = new List<MovimientosNomina>();
                Empleados empleado = (await _empleadosRepository.GetAsync(inputs[0].IDEmpleado));
                int regularidadPago = empleado.RegularidadPago;

                decimal salarioBruto = empleado.Salario;
                decimal salarioNeto = 0,
                    montoDeducciones = 0,
                    montoBeneficios = 0,
                    ingresos = salarioBruto,
                    ingresosTSS = salarioBruto,
                    montoPrestamos = 0,
                    montoISR = 0;

                foreach (var input in inputs)
                {
                    MovimientosNomina movimientoNomina = ObjectMapper.Map<MovimientosNomina>(input);

                    movimientoNomina.IDResumenNomina = input.IDResumenNomina;
                    movimientoNomina.IDEmpleado = input.IDEmpleado;
                    movimientoNomina.IDConceptoIngreso = input.IDConceptoIngreso;
                    movimientoNomina.IDConceptoDeduccion = input.IDConceptoDeduccion;
                    movimientoNomina.IDConceptoBeneficio = input.IDConceptoBeneficio;
                    movimientoNomina.IDConceptoISR = input.IDConceptoISR;
                    movimientoNomina.IDConceptoPrestamo = input.IDConceptoPrestamo;
                    movimientoNomina.Fecha = input.Fecha;
                    movimientoNomina.Monto = input.Monto;
                    movimientoNomina.Porcentaje = input.Porcentaje;
                    movimientoNomina.IsActive = input.IsActive;
                    movimientoNomina.Estado = "Pendiente";

                    if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
                    {
                        throw new EntityNotFoundException(typeof(MovimientosNomina), input.Id);
                    }

                    movimientoNomina.TenantId = _abpSession.TenantId.Value;
                    movimientoNomina.CreatedAt = DateTime.Now;
                    movimientoNomina.UpdatedAt = DateTime.Now;

                    if (movimientoNomina.IDConceptoIngreso != 0)
                    {
                        ConceptoIngresos conceptoIngreso =
                            _conceptoIngresosRepository.Get(movimientoNomina.IDConceptoIngreso);

                        if (conceptoIngreso.AplicaAlSalario && movimientoNomina.Porcentaje > 0)
                        {
                            decimal importe = movimientoNomina.Empleado.Salario * (movimientoNomina.Porcentaje / 100) +
                                              movimientoNomina.Monto;

                            if (conceptoIngreso.AplicaTSS)
                            {
                                ingresosTSS += importe;
                                ingresos += importe;
                                movimientoNomina.Importe = importe;
                            }
                            else
                            {
                                ingresos += importe;
                                movimientoNomina.Importe = importe;
                            }
                        }
                        else
                        {
                            decimal importe = 0;
                            if (movimientoNomina.Porcentaje > 0)
                            {
                                importe = movimientoNomina.Monto * (movimientoNomina.Porcentaje / 100);
                            }
                            else
                            {
                                importe = movimientoNomina.Monto;
                            }

                            if (conceptoIngreso.AplicaTSS)
                            {
                                ingresosTSS += importe;
                                ingresos += importe;
                                movimientoNomina.Importe = importe;
                            }
                            else
                            {
                                ingresos += importe;
                                movimientoNomina.Importe = importe;
                            }
                        }

                        movimientos.Add(movimientoNomina);
                        continue;
                    }

                    if (movimientoNomina.IDConceptoDeduccion != 0)
                    {
                        ConceptoDeducciones conceptoDeduccion =
                            await _conceptoDeduccionesRepository.GetAsync(movimientoNomina.IDConceptoDeduccion);

                        movimientoNomina.Importe =
                            movimientoNomina.Monto + (ingresosTSS * (conceptoDeduccion.Porcentaje / 100));

                        montoDeducciones += movimientoNomina.Importe;
                        movimientos.Add(movimientoNomina);
                        continue;
                    }

                    if (movimientoNomina.IDConceptoBeneficio != 0)
                    {
                        ConceptoBeneficios conceptoBeneficio =
                            await _conceptoBeneficiosRepository.GetAsync(movimientoNomina.IDConceptoBeneficio);

                        movimientoNomina.Importe = movimientoNomina.Monto +
                                                   (ingresosTSS * (conceptoBeneficio.Porcentaje / 100));

                        montoBeneficios += movimientoNomina.Importe;
                        movimientos.Add(movimientoNomina);
                        continue;
                    }

                    var isr = await CalcularISR(ingresos - montoDeducciones, regularidadPago);
                    if (isr[0] > 0)
                    {
                        ConceptoISR.ConceptoISR conceptoIsr =
                            await _conceptoISRRepository.GetAsync(int.Parse(isr[1].ToString()));

                        movimientoNomina.IDConceptoISR = conceptoIsr.Id;
                        movimientoNomina.Porcentaje = conceptoIsr.Porcentaje;
                        movimientoNomina.Importe = isr[0];

                        movimientos.Add(movimientoNomina);
                        continue;
                    }

                    if (movimientoNomina.IDConceptoPrestamo != 0)
                    {
                        ConceptoPrestamos conceptoPrestamo =
                            await _conceptoPrestamosRepository.GetAsync(movimientoNomina.IDConceptoPrestamo);

                        if (conceptoPrestamo.DespuesImpuestos)
                        {
                            movimientoNomina.Importe = movimientoNomina.Monto +
                                                       (salarioNeto * (movimientoNomina.Porcentaje / 100));
                            montoPrestamos += movimientoNomina.Importe;
                        }
                        else
                        {
                            movimientoNomina.Importe = movimientoNomina.Monto +
                                                       (salarioBruto * (movimientoNomina.Porcentaje / 100));
                            montoPrestamos += movimientoNomina.Importe;
                        }

                        movimientoNomina.Importe = movimientoNomina.Monto +
                                                   (ingresosTSS * (conceptoPrestamo.PorcentajeCuota / 100));

                        montoDeducciones += movimientoNomina.Importe;
                        movimientos.Add(movimientoNomina);
                    }
                }

                var isrResult = await CalcularISR(ingresos - montoDeducciones, regularidadPago);

                montoISR = isrResult[0];
                salarioNeto += ingresos -
                               (montoDeducciones + montoISR);

                ResumenesNomina.ResumenesNomina resumenNomina = new ResumenesNomina.ResumenesNomina();
                resumenNomina.Fecha = (DateTime)(fecha != null ? fecha : DateTime.Now);
                resumenNomina.IDEmpleado = inputs[0].IDEmpleado;
                resumenNomina.MontoIngresos = ingresos;
                resumenNomina.MontoIngresosTSS = ingresosTSS;
                resumenNomina.MontoDeducciones = montoDeducciones;
                resumenNomina.MontoBeneficios = montoBeneficios;
                resumenNomina.MontoPrestamos = montoPrestamos;
                resumenNomina.MontoISR = montoISR;
                resumenNomina.Estado = "Pendiente";
                resumenNomina.IsActive = true;

                if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
                {
                    throw new EntityNotFoundException(typeof(ResumenesNomina.ResumenesNomina), resumenNomina.Id);
                }

                resumenNomina.TenantId = _abpSession.TenantId.Value;
                resumenNomina.UpdatedAt = DateTime.Now;

                var resumenDelEmpleado = _resumenesNominaRepository.GetAll().AsNoTracking().Where(x =>
                        x.IDEmpleado.Equals(empleado.Id) && x.Estado.Equals("Pendiente") && x.IsActive)
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .SingleOrDefault();

                if (isUpdate)
                {
                    if (resumenDelEmpleado != null)
                    {
                        await _movimientosNominaRepository.InsertRangeAsync(movimientos);
                    }
                    else
                    {
                        movimientos.ForEach(async movimiento =>
                        {
                            await _movimientosNominaRepository.UpdateAsync(movimiento);
                        });

                        await CurrentUnitOfWork.SaveChangesAsync();

                        resumenDelEmpleado = await RefrescarResumen(movimientos[0].IDResumenNomina);
                    }
                }

                if (!isUpdate)
                {
                    if (resumenDelEmpleado != null)
                    {
                        movimientos.ForEach(x => x.IDResumenNomina = resumenDelEmpleado.Id);
                        movimientos.ForEach(async movimiento =>
                            await _movimientosNominaRepository.InsertAsync(movimiento));

                        await CurrentUnitOfWork.SaveChangesAsync();

                        resumenDelEmpleado = await RefrescarResumen(resumenDelEmpleado.Id);
                    }
                    else
                    {
                        resumenNomina.CreatedAt = DateTime.Now;
                        var id = await _resumenesNominaRepository.InsertAndGetIdAsync(resumenNomina);
                        movimientos.ForEach(movimiento => movimiento.IDResumenNomina = id);
                        await _movimientosNominaRepository.InsertRangeAsync(movimientos);
                    }
                }

                await CurrentUnitOfWork.SaveChangesAsync();

                return (true);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        public async Task<bool> IniciarNomina(string regularidadPago, DateTime? fecha)
        {
            try
            {
                CheckCreatePermission();
                DateOnly currentDate = DateOnly.FromDateTime(DateTime.Now);

                List<Empleados> empleados = _empleadosRepository.GetAll().Where(x => x.IsActive.Equals(true))
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .WhereIf(regularidadPago == "Quincenal", p => p.RegularidadPago == 24)
                    .WhereIf(regularidadPago == "Mensual", p => p.RegularidadPago == 12)
                    .WhereIf(regularidadPago == "Anual", p => p.RegularidadPago == 1)
                    .ToList();

                List<ConceptoIngresos> conceptoIngresos = _conceptoIngresosRepository.GetAll().Where(x => x.IsActive && x.EsFijo)
                    .Where(x=> currentDate >= x.Inicio && currentDate<= x.Fin)
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList(); 

                List<ConceptoDeducciones> conceptoDeducciones = _conceptoDeduccionesRepository.GetAll().Where(x => x.IsActive && x.EsFijo)
                    .Where(x => currentDate >= x.Inicio && currentDate <= x.Fin)
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                List<ConceptoBeneficios> conceptoBeneficios = _conceptoBeneficiosRepository.GetAll().Where(x => x.IsActive && x.EsFijo)
                    .Where(x => currentDate >= x.Inicio && currentDate <= x.Fin)
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                List<ConceptoPrestamos> conceptoPrestamos = _conceptoPrestamosRepository.GetAll().Where(x => x.IsActive && x.EsFijo)
                    .Where(x => currentDate >= x.Inicio && currentDate <= x.Fin)
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                foreach (var empleado in empleados)
                {
                    List<MovimientosNomina> movimientos = new List<MovimientosNomina>();

                    conceptoIngresos.ForEach(concepto =>
                    {
                        MovimientosNomina movimiento = new MovimientosNomina();
                        movimiento.IDEmpleado = empleado.Id;
                        movimiento.IDConceptoIngreso = concepto.Id;
                        movimiento.Fecha = (DateTime)(fecha != null ? fecha : DateTime.Now);
                        movimiento.Monto = concepto.Monto;
                        movimiento.Porcentaje = concepto.Porcentaje;
                        if (concepto.AplicaAlSalario)
                        {
                            movimiento.Importe = empleado.Salario * (concepto.Porcentaje / 100) + concepto.Monto;
                        }
                        else
                        {
                            movimiento.Importe = concepto.Monto * (concepto.Porcentaje / 100);
                        }
                        movimiento.IsActive = true;
                        movimiento.Estado = "Pendiente";

                        movimientos.Add(movimiento);
                    });

                    conceptoDeducciones.ForEach(concepto =>
                    {
                        MovimientosNomina movimiento = new MovimientosNomina();
                        movimiento.IDEmpleado = empleado.Id;
                        movimiento.IDConceptoDeduccion = concepto.Id;
                        movimiento.Fecha = (DateTime)(fecha != null ? fecha : DateTime.Now);
                        movimiento.Monto = concepto.Monto;
                        movimiento.Porcentaje = concepto.Porcentaje;
                        if (concepto.AplicaAlSalario)
                        {
                            movimiento.Importe = empleado.Salario * (concepto.Porcentaje / 100) + concepto.Monto;
                        }
                        else
                        {
                            movimiento.Importe = concepto.Monto * (concepto.Porcentaje / 100);
                        }
                        movimiento.IsActive = true;
                        movimiento.Estado = "Pendiente";

                        movimientos.Add(movimiento);
                    });

                    conceptoBeneficios.ForEach(concepto =>
                    {
                        MovimientosNomina movimiento = new MovimientosNomina();
                        movimiento.IDEmpleado = empleado.Id;
                        movimiento.IDConceptoBeneficio = concepto.Id;
                        movimiento.Fecha = (DateTime)(fecha != null ? fecha : DateTime.Now);
                        movimiento.Monto = concepto.Monto;
                        movimiento.Porcentaje = concepto.Porcentaje;
                        if (concepto.AplicaAlSalario)
                        {
                            movimiento.Importe = empleado.Salario * (concepto.Porcentaje / 100) + concepto.Monto;
                        }
                        else
                        {
                            movimiento.Importe = concepto.Monto * (concepto.Porcentaje / 100);
                        }
                        movimiento.IsActive = true;
                        movimiento.Estado = "Pendiente";

                        movimientos.Add(movimiento);
                    });

                    conceptoPrestamos.ForEach(concepto =>
                    {
                        MovimientosNomina movimiento = new MovimientosNomina();
                        movimiento.IDEmpleado = empleado.Id;
                        movimiento.IDConceptoPrestamo = concepto.Id;
                        movimiento.Fecha = (DateTime)(fecha != null ? fecha : DateTime.Now);
                        movimiento.Monto = concepto.MontoCuota;
                        movimiento.Porcentaje = concepto.PorcentajeCuota;
                        if (concepto.AplicaAlSalario)
                        {
                            movimiento.Importe = empleado.Salario * (concepto.PorcentajeCuota / 100) + concepto.MontoCuota;
                        }
                        else
                        {
                            movimiento.Importe = concepto.MontoCuota * (concepto.PorcentajeCuota / 100);
                        }
                        movimiento.IsActive = true;
                        movimiento.Estado = "Pendiente";

                        movimientos.Add(movimiento);
                    });

                    List<MovimientosNominaDto> movimientosNominaDtos = ObjectMapper.Map<List<MovimientosNominaDto>>(movimientos);
                    await AsignarConceptos(movimientosNominaDtos, false, fecha);
                }

                return (true);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        protected async Task<decimal[]> CalcularISR(decimal salarioBruto, int regularidadPago)
        {
            try
            {
                decimal isr = 0;
                decimal salario = salarioBruto * 12, excedente = 0;
                

                ConceptoISR.ConceptoISR conceptoISR = await _conceptoISRRepository.GetAll().AsNoTracking()
                    .Where(x => x.IsActive && x.FechaVencimiento > DateOnly.FromDateTime(DateTime.Now))
                    .Where(x => x.MontoMinimo <= salario && x.MontoMaximo >= salario)
                    .SingleOrDefaultAsync();

                if (conceptoISR is null)
                {
                    throw new EntityNotFoundException(typeof(ConceptoISR.ConceptoISR), 0);
                }

                excedente = salario - conceptoISR.MontoMinimo;

                if(excedente > 0)
                {
                    isr = (excedente * conceptoISR.Porcentaje) / 100;
                    isr += conceptoISR.MontoFijo;
                }

                isr = Math.Round((isr / regularidadPago), 2);

                return [isr, conceptoISR.Id];
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public async Task<bool> GenerarNomina()
        {
            try
            {
                List<Empleados> empleados = _empleadosRepository.GetAll().Where(x=>x.IsActive.Equals(true))
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                foreach (Empleados empleado in empleados)
                {
                    var movimientos = _movimientosNominaRepository.GetAll().AsNoTracking()
                        .Where(x => x.IsActive && x.IDEmpleado.Equals(empleado.Id) && x.Estado.Equals("Pendiente"))
                        .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                        .ToList();

                    movimientos.ForEach(async movimiento =>
                    {
                        movimiento.Estado = "Aplicado";
                        await _movimientosNominaRepository.UpdateAsync(movimiento);
                    });

                    var resumen = _resumenesNominaRepository.GetAll().Where(x =>
                            x.IsActive && x.IDEmpleado.Equals(empleado.Id) && x.Estado.Equals("Pendiente"))
                        .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                        .SingleOrDefault();

                    if (resumen != null)
                    {
                        resumen.Estado = "Aplicado";
                    }

                    await _resumenesNominaRepository.UpdateAsync(resumen);
                }

                await CurrentUnitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        public async Task<bool> ValidarNomina()
        {
            try
            {
                int resumenesPendientes = _resumenesNominaRepository.GetAll().AsNoTracking()
                    .Where(x => x.IsActive && x.Estado.Equals("Pendiente"))
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .Count();

                if (resumenesPendientes > 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        public async Task<bool> CancelarNomina()
        {
            try
            {
                var movimientos = _movimientosNominaRepository.GetAll()
                    .Where(x => x.Estado == "Pendiente" && x.IsActive)
                    .Where(x => x.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                var resumenes = _resumenesNominaRepository.GetAll()
                    .Where(x => x.Estado == "Pendiente" && x.IsActive)
                    .Where(x => x.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                movimientos.ForEach(async movimiento => await _movimientosNominaRepository.DeleteAsync(movimiento));
                resumenes.ForEach(async resumen => await _resumenesNominaRepository.DeleteAsync(resumen));

                await CurrentUnitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        protected async Task<ResumenesNomina.ResumenesNomina> RefrescarResumen(int idResumen)
        {
            try
            {
                List<MovimientosNomina> movimientos = _movimientosNominaRepository.GetAll().AsNoTracking()
                    .Where(x => x.IDResumenNomina.Equals(idResumen) && x.IsActive)
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                //movimientos.AddRange(movimientosRecienAgregados);

                Empleados empleado = (await _empleadosRepository.GetAsync(movimientos[0].IDEmpleado));
                int regularidadPago = empleado.RegularidadPago;

                decimal salarioBruto = empleado.Salario;
                decimal salarioNeto = 0,
                    montoDeducciones = 0,
                    montoBeneficios = 0,
                    ingresos = salarioBruto,
                    ingresosTSS = salarioBruto,
                    montoPrestamos = 0,
                    montoISR = 0;


                foreach (var movimientoNomina in movimientos)
                {
                    if (movimientoNomina.IDConceptoIngreso != 0)
                    {

                        ConceptoIngresos conceptoIngreso =
                            await _conceptoIngresosRepository.GetAsync(movimientoNomina.IDConceptoIngreso);

                        if (conceptoIngreso.AplicaAlSalario && movimientoNomina.Porcentaje > 0)
                        {
                            decimal importe = movimientoNomina.Empleado.Salario * (movimientoNomina.Porcentaje / 100) +
                                              movimientoNomina.Monto;

                            if (conceptoIngreso.AplicaTSS)
                            {
                                ingresosTSS += importe;
                                ingresos += importe;
                                movimientoNomina.Importe = importe;
                            }
                            else
                            {
                                ingresos += importe;
                                movimientoNomina.Importe = importe;
                            }
                        }
                        else
                        {
                            decimal importe = 0;
                            if (movimientoNomina.Porcentaje > 0)
                            {
                                importe = movimientoNomina.Monto * (movimientoNomina.Porcentaje / 100);
                            }
                            else
                            {
                                importe = movimientoNomina.Monto;
                            }

                            if (conceptoIngreso.AplicaTSS)
                            {
                                ingresosTSS += importe;
                                ingresos += importe;
                                movimientoNomina.Importe = importe;
                            }
                            else
                            {
                                ingresos += importe;
                                movimientoNomina.Importe = importe;
                            }
                        }
                    }
                }

                movimientos = movimientos.Where(x => x.IDConceptoIngreso == 0).ToList();

                foreach (var movimientoNomina in movimientos)
                {
                    if (movimientoNomina.IDConceptoDeduccion != 0)
                    {
                        ConceptoDeducciones conceptoDeduccion =
                            await _conceptoDeduccionesRepository.GetAsync(movimientoNomina.IDConceptoDeduccion);

                        movimientoNomina.Importe =
                            movimientoNomina.Monto + (ingresosTSS * (conceptoDeduccion.Porcentaje / 100));

                        montoDeducciones += movimientoNomina.Importe;

                        continue;
                    }

                    if (movimientoNomina.IDConceptoBeneficio != 0)
                    {
                        ConceptoBeneficios conceptoBeneficio =
                            await _conceptoBeneficiosRepository.GetAsync(movimientoNomina.IDConceptoBeneficio);

                        movimientoNomina.Importe = movimientoNomina.Monto +
                                                   (ingresosTSS * (conceptoBeneficio.Porcentaje / 100));

                        montoBeneficios += movimientoNomina.Importe;

                        continue;
                    }

                    var isr = await CalcularISR(ingresos - montoDeducciones, regularidadPago);
                    if (isr[0] > 0)
                    {
                        ConceptoISR.ConceptoISR conceptoIsr =
                            await _conceptoISRRepository.GetAsync(int.Parse(isr[1].ToString()));

                        movimientoNomina.IDConceptoISR = conceptoIsr.Id;
                        movimientoNomina.Porcentaje = conceptoIsr.Porcentaje;
                        movimientoNomina.Importe = isr[0];

                        montoISR = movimientoNomina.Importe;

                        continue;
                    }

                    if (movimientoNomina.IDConceptoPrestamo != 0)
                    {
                        ConceptoPrestamos conceptoPrestamo =
                            await _conceptoPrestamosRepository.GetAsync(movimientoNomina.IDConceptoPrestamo);

                        if (conceptoPrestamo.DespuesImpuestos)
                        {
                            movimientoNomina.Importe = movimientoNomina.Monto +
                                                       (salarioNeto * (movimientoNomina.Porcentaje / 100));
                            montoPrestamos += movimientoNomina.Importe;
                        }
                        else
                        {
                            movimientoNomina.Importe = movimientoNomina.Monto +
                                                       (salarioBruto * (movimientoNomina.Porcentaje / 100));
                            montoPrestamos += movimientoNomina.Importe;
                        }

                        movimientoNomina.Importe = movimientoNomina.Monto +
                                                   (ingresosTSS * (conceptoPrestamo.PorcentajeCuota / 100));

                        montoDeducciones += movimientoNomina.Importe;
                    }
                }

                var resumenNomina = await _resumenesNominaRepository.GetAsync(idResumen);
                resumenNomina.MontoIngresos = ingresos;
                resumenNomina.MontoIngresosTSS = ingresosTSS;
                resumenNomina.MontoDeducciones = montoDeducciones;
                resumenNomina.MontoBeneficios = montoBeneficios;
                resumenNomina.MontoPrestamos = montoPrestamos;
                resumenNomina.MontoISR = montoISR;

                await _resumenesNominaRepository.UpdateAsync(resumenNomina);

                await CurrentUnitOfWork.SaveChangesAsync();

                return resumenNomina;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public override async Task<MovimientosNominaDto> UpdateAsync(MovimientosNominaDto input)
        {
            CheckUpdatePermission();
            var MovimientosNomina = await _movimientosNominaRepository.GetAsync(input.Id);
            MapToEntity(input, MovimientosNomina);

            await CurrentUnitOfWork.SaveChangesAsync();
            return MapToEntityDto(MovimientosNomina);
        }

        public override Task<PagedResultDto<MovimientosNominaDto>> GetAllAsync(PagedMovimientosNominaResultRequestDto input)
        {
            if (input.Keyword == null || input.Keyword == "null")
            {
                input.Keyword = "";
            }

            try
            {
                int id;
                var query = _movimientosNominaRepository.GetAll().AsNoTracking()
                    .WhereIf(!input.Keyword.IsNullOrWhiteSpace(), x =>
                        x.Empleado.Nombres.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.Apellidos.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.Telefono.ToLower().Contains(input.Keyword.ToLower())
                        || x.Empleado.DNI.ToLower().Contains(input.Keyword.ToLower())
                        || (int.TryParse(input.Keyword, out id) && x.Id == id)
                    )
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .OrderByDescending(x => x.Id)
                    .ToList();

                List<MovimientosNomina> lista = query
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToList();

                var result =
                    new PagedResultDto<MovimientosNominaDto>(query.Count(), ObjectMapper.Map<List<MovimientosNominaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MovimientosNominaDto>(0, new List<MovimientosNominaDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<MovimientosNominaDto>> GetAllPendientesByEmpleado(int idEmpleado)
        {
            //if (input.Keyword == null || input.Keyword == "null")
            //{
            //    input.Keyword = "";
            //}

            try
            {
                int id;
                var query = _movimientosNominaRepository.GetAll().AsNoTracking()
                    .Where(x => x.IDEmpleado.Equals(idEmpleado) && x.Estado.Equals("Pendiente"))
                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                List<MovimientosNomina> lista = query
                    //.Skip(input.SkipCount)
                    //.Take(input.MaxResultCount)
                    .OrderByDescending(x => x.Id)
                    .ToList();

                var result =
                    new PagedResultDto<MovimientosNominaDto>(query.Count(), ObjectMapper.Map<List<MovimientosNominaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MovimientosNominaDto>(0, new List<MovimientosNominaDto>());
                return Task.FromResult(result);
            }
        }

        public Task<PagedResultDto<MovimientosNominaDto>> GetMovimientosPendientesConConcepto(int idEmpleado)
        {
            //if (input.Keyword == null || input.Keyword == "null")
            //{
            //    input.Keyword = "";
            //}

            try
            {
                int id;
                //var query = _movimientosNominaRepository.GetAll()
                //    .Where(x => x.IDEmpleado.Equals(idEmpleado) && x.Estado.Equals("Pendiente"))
                //    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                //    .ToList();

                var query = (from movimientos in _movimientosNominaRepository.GetAll().AsNoTracking()

                                 // LEFT JOIN con ConceptoIngresos
                             join conceptoIngreso in _conceptoIngresosRepository.GetAll()
                             on movimientos.IDConceptoIngreso equals conceptoIngreso.Id into ingresoGroup
                             from conceptoIngreso in ingresoGroup.DefaultIfEmpty()

                                 // LEFT JOIN con ConceptoDeducciones
                             join conceptoDeduccion in _conceptoDeduccionesRepository.GetAll()
                             on movimientos.IDConceptoDeduccion equals conceptoDeduccion.Id into deduccionGroup
                             from conceptoDeduccion in deduccionGroup.DefaultIfEmpty()

                                 // LEFT JOIN con ConceptoBeneficios
                             join conceptoBeneficio in _conceptoBeneficiosRepository.GetAll()
                             on movimientos.IDConceptoBeneficio equals conceptoBeneficio.Id into beneficioGroup
                             from conceptoBeneficio in beneficioGroup.DefaultIfEmpty()

                                 // LEFT JOIN con ConceptoPrestamos
                             join conceptoPrestamo in _conceptoPrestamosRepository.GetAll()
                             on movimientos.IDConceptoPrestamo equals conceptoPrestamo.Id into prestamoGroup
                             from conceptoPrestamo in prestamoGroup.DefaultIfEmpty()

                                 // LEFT JOIN con ConceptoISR
                             join conceptoISR in _conceptoISRRepository.GetAll()
                             on movimientos.IDConceptoISR equals conceptoISR.Id into isrGroup
                             from conceptoISR in isrGroup.DefaultIfEmpty()

                             where movimientos.IDEmpleado.Equals(idEmpleado) && movimientos.Estado.Equals("Pendiente")
                             select new MovimientosNomina
                             {
                                 Id = movimientos.Id,
                                 IDEmpleado = movimientos.IDEmpleado,
                                 IDConceptoIngreso = movimientos.IDConceptoIngreso,
                                 IDConceptoDeduccion = movimientos.IDConceptoDeduccion,
                                 IDConceptoBeneficio = movimientos.IDConceptoBeneficio,
                                 IDConceptoISR = movimientos.IDConceptoISR,
                                 IDConceptoPrestamo = movimientos.IDConceptoPrestamo,
                                 Fecha = movimientos.Fecha,
                                 Monto = movimientos.Monto,
                                 Importe = movimientos.Importe,
                                 Porcentaje = movimientos.Porcentaje,
                                 IsActive = movimientos.IsActive,
                                 Estado = movimientos.Estado,
                                 TenantId = movimientos.TenantId,
                                 UpdatedAt = movimientos.UpdatedAt,
                                 ConceptoIngreso = conceptoIngreso,
                                 ConceptoDeduccion = conceptoDeduccion,
                                 ConceptoBeneficio = conceptoBeneficio,
                                 ConceptoPrestamo = conceptoPrestamo,
                                 ConceptoISR = conceptoISR
                             }).ToList();

                List <MovimientosNomina> lista = query
                    //.Skip(input.SkipCount)
                    //.Take(input.MaxResultCount)
                    .OrderBy(x => x.Id)
                    .ToList();

                var result =
                    new PagedResultDto<MovimientosNominaDto>(query.Count(), ObjectMapper.Map<List<MovimientosNominaDto>>(lista));

                return Task.FromResult(result);
            }
            catch (Exception e)
            {
                var result = new PagedResultDto<MovimientosNominaDto>(0, new List<MovimientosNominaDto>());
                return Task.FromResult(result);
            }
        }

        protected override void MapToEntity(MovimientosNominaDto updateInput, MovimientosNomina entity)
        {
            // Manually mapped since TenantDto contains non-editable properties too.
            entity.IDEmpleado = updateInput.IDEmpleado;
            entity.IDConceptoIngreso = updateInput.IDConceptoIngreso;
            entity.IDConceptoDeduccion = updateInput.IDConceptoDeduccion;
            entity.IDConceptoBeneficio = updateInput.IDConceptoBeneficio;
            entity.IDConceptoISR = updateInput.IDConceptoISR;
            entity.IDConceptoPrestamo = updateInput.IDConceptoPrestamo;
            entity.Fecha = updateInput.Fecha;
            entity.Monto = updateInput.Monto;
            entity.Porcentaje = updateInput.Porcentaje;
            entity.IsActive = updateInput.IsActive;
            entity.Estado = updateInput.Estado;

            if (_abpSession.TenantId == null || _abpSession.TenantId.Value.Equals(null))
            {
                throw new EntityNotFoundException(typeof(MovimientosNomina), updateInput.Id);
            }

            entity.TenantId = _abpSession.TenantId.Value;
            entity.UpdatedAt = DateTime.Now;
        }

        public override async Task DeleteAsync(EntityDto<int> input)
        {
            CheckDeletePermission();
            try
            {
                var movimientoNomina = await _movimientosNominaRepository.GetAsync(input.Id);

                await _movimientosNominaRepository.DeleteAsync(movimientoNomina);

                await CurrentUnitOfWork.SaveChangesAsync();

                var movimientos = _movimientosNominaRepository.GetAll().AsNoTracking()
                    .Where(x =>
                        x.IDEmpleado.Equals(movimientoNomina.IDEmpleado) && x.Estado.Equals("Pendiente"))

                    .WhereIf(_abpSession.TenantId != null, p => p.TenantId.Equals(_abpSession.TenantId))
                    .ToList();

                await RefrescarResumen(movimientoNomina.IDResumenNomina);

                await CurrentUnitOfWork.SaveChangesAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        private void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
