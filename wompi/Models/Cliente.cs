using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("cliente")]
    public class Cliente
    {
        [Key]
        [Column("cliente_id")]
        [Display(Name = "ID Cliente")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        [Column("nombre")]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Correo electronico inv�lido")]
        [Column("email")]
        [Display(Name = "Correo electronico")]
        public string Email { get; set; }

        [StringLength(20)]
        [Column("telefono")]
        [Display(Name = "Telefono")]
        public string Telefono { get; set; }

        [StringLength(200)]
        [Column("direccion")]
        [Display(Name = "Direccion")]
        public string Direccion { get; set; }

        [Required]
        [Column("fecha_registro")]
        [Display(Name = "Fecha Registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones
        public virtual ICollection<Usuario> Usuarios { get; set; } = new HashSet<Usuario>();
        public virtual ICollection<Venta> Ventas { get; set; } = new HashSet<Venta>();
    }
}

