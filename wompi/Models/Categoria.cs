using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("categoria")]
    public class Categoria
    {
        [Key]
        [Column("categoria_id")]
        [Display(Name = "ID Categoría")]
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [StringLength(80)]
        [Column("nombre")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [StringLength(200)]
        [Column("descripcion")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [Column("activa")]
        [Display(Name = "Activa")]
        public bool Activa { get; set; } = true;

        // Relaciones
        public virtual ICollection<Producto> Productos { get; set; } = new HashSet<Producto>();
    }
}

