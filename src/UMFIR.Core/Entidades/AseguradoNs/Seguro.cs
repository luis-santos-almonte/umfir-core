using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.SeguroNs
{
    [Table("Seguro")]
    public class Seguro : Entity<int>
    {
        public string RNC { get; set; }

        public string Descripcion { get; set; }
        public string Contacto { get; set; }

        public string Telefono { get; set; }


        public string Correo { get; set; }
        public string Direccion { get; set; }

        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public DateTime Fecha { get; set; }
        public string UserName { get; set; }
        public bool esRiesgoLaboral { get; set; }
    }
}
