using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("rol")]
    public class Rol
    {
        [Key]
        [Column("rol_id")]
        [Display(Name = "ID Rol")]
        public int RolId { get; set; }

        [Required(ErrorMessage = "El nombre del rol es obligatorio")]
        [StringLength(30)]
        [Column("nombre")]
        [Display(Name = "Nombre Rol")]
        public string Nombre { get; set; }

        [StringLength(200)]
        [Column("descripcion")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        // Relaciones
        public virtual ICollection<Usuario> Usuarios { get; set; } = new HashSet<Usuario>();
    }
}

