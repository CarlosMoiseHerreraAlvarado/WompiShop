using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("producto")]
    public class Producto
    {
        [Key]
        [Column("producto_id")]
        [Display(Name = "ID")]
        public int ProductoId { get; set; }

        [Column("categoria_id")]
        [Display(Name = "Categoría")]
        public int? CategoriaId { get; set; }

        [Column("campania_id")]
        [Display(Name = "Campaña Especial (Opcional)")]
        public int? CampaniaId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        [Column("nombre")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [StringLength(300)]
        [Column("descripcion")]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, 99999.99, ErrorMessage = "Precio debe ser mayor a 0")]
        [Column("precio")]
        [Display(Name = "Precio ($)")]
        public decimal Precio { get; set; }

        [Required]
        [Range(0, 9999)]
        [Column("stock")]
        [Display(Name = "Stock")]
        public int Stock { get; set; }

        [StringLength(500)]
        [Column("imagen_url")]
        [Display(Name = "Imagen")]
        public string ImagenUrl { get; set; }

        [Required]
        [Column("activo")]
        [Display(Name = "Activo")]
        public bool Activo { get; set; } = true;

        [Range(0.01, 99999.99, ErrorMessage = "El precio de oferta debe ser mayor a 0")]
        [Column("precio_oferta")]
        [Display(Name = "Precio de Oferta ($)")]
        public decimal? PrecioOferta { get; set; }

        [Column("oferta_inicio")]
        [Display(Name = "Inicio de Oferta")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? OfertaInicio { get; set; }

        [Column("oferta_fin")]
        [Display(Name = "Fin de Oferta")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? OfertaFin { get; set; }

        // Relaciones
        [ForeignKey("CategoriaId")]
        public virtual Categoria Categoria { get; set; }

        [ForeignKey("CampaniaId")]
        public virtual Campania Campania { get; set; }
    }
}

