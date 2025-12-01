using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.SeguroNs
{
    [Table("Seguros")]
    public class Seguros : Entity<int>
    {
        public string RNC { get; set; }

        public string Descripcion { get; set; }

        /// <summary>
        /// Alias para Descripcion (compatibilidad)
        /// </summary>
        [NotMapped]
        public string Nombre
        {
            get => Descripcion;
            set => Descripcion = value;
        }
        public string Contacto { get; set; }

        public string Telefono { get; set; }


        public string Correo { get; set; }
        public string Direccion { get; set; }

        public int TenantId { get; set; }
        public bool IsActive { get; set; }

        public DateTime Fecha { get; set; }
        public string UserName { get; set; }
        public int PagoDiferencia { get; set; }
        public bool esRiesgoLaboral { get; set; }

    }
}
