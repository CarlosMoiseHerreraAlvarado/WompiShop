using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("campania")]
    public class Campania
    {
        [Key]
        [Column("campania_id")]
        [Display(Name = "ID")]
        public int CampaniaId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        [Column("nombre")]
        [Display(Name = "Nombre de la Oferta")]
        public string Nombre { get; set; }

        [StringLength(7)]
        [Column("color_hex")]
        [Display(Name = "Color de Fondo (Opcional)")]
        public string ColorHex { get; set; }

        [StringLength(500)]
        [Column("imagen_url")]
        [Display(Name = "Imagen por Enlace")]
        public string ImagenUrl { get; set; }

        [Required]
        [Column("activa")]
        [Display(Name = "Activa")]
        public bool Activa { get; set; } = true;

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Column("fecha_inicio")]
        [Display(Name = "Inicio de la Campaña")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? FechaInicio { get; set; }

        [Column("fecha_fin")]
        [Display(Name = "Fin de la Campaña")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? FechaFin { get; set; }

        // Relación
        public virtual ICollection<Producto> Productos { get; set; }
    }
}
