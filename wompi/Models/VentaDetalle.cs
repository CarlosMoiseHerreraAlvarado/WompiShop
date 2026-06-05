using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("ventadetalle")]
    public class VentaDetalle
    {
        [Key]
        [Column("detalle_id")]
        [Display(Name = "ID Detalle")]
        public int DetalleId { get; set; }

        [Required]
        [Column("venta_id")]
        [Display(Name = "Venta")]
        public int VentaId { get; set; }

        [Required]
        [Column("producto_id")]
        [Display(Name = "Producto")]
        public int ProductoId { get; set; }

        [Required]
        [Range(1, 9999)]
        [Column("cantidad")]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }

        [Required]
        [Column("precio_unitario")]
        [Display(Name = "Precio Unitario ($)")]
        public decimal PrecioUnitario { get; set; }

        // Mapear como base de datos calculada (DatabaseGeneratedOption.Computed)
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("subtotal")]
        [Display(Name = "Subtotal ($)")]
        public decimal Subtotal { get; private set; }

        // Relaciones
        [ForeignKey("VentaId")]
        public virtual Venta Venta { get; set; }

        [ForeignKey("ProductoId")]
        public virtual Producto Producto { get; set; }
    }
}


