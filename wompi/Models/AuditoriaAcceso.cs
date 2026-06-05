using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("auditoriaacceso")]
    public class AuditoriaAcceso
    {
        [Key]
        [Column("log_id")]
        [Display(Name = "ID Log")]
        public int LogId { get; set; }

        [Column("usuario_id")]
        [Display(Name = "Usuario")]
        public int? UsuarioId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("accion")]
        [Display(Name = "Acción")]
        public string Accion { get; set; }

        [StringLength(500)]
        [Column("detalle")]
        [Display(Name = "Detalle")]
        public string Detalle { get; set; }

        [Required]
        [Column("fecha")]
        [Display(Name = "Fecha Registro")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [StringLength(45)]
        [Column("direccion_ip")]
        [Display(Name = "Direccion IP")]
        public string DireccionIP { get; set; }

        // Relaciones
        [ForeignKey("UsuarioId")]
        public virtual Usuario Usuario { get; set; }
    }
}


