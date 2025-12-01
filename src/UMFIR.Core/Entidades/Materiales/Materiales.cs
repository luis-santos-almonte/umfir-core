using Abp.Domain.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace UMFIR.Entidades.Material
{
    [Table("Materiales")]
    public class Materiales : Entity<int>
    {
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

        /// <summary>
        /// Codigo del material (alias para Id)
        /// </summary>
        [NotMapped]
        public string Codigo
        {
            get => Id.ToString();
        }
        public decimal Precio { get; set; }
        public decimal Stock { get; set; }
        public bool AplicaStock { get; set; }
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public long IDUsuario { get; set; }
    }
}
