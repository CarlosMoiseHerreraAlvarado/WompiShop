using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("venta")]
    public class Venta
    {
        [Key]
        [Column("venta_id")]
        [Display(Name = "ID Venta")]
        public int VentaId { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio")]
        [Column("cliente_id")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Required]
        [Column("fecha_venta")]
        [Display(Name = "Fecha Venta")]
        public DateTime FechaVenta { get; set; } = DateTime.Now;

        [Required]
        [Column("total")]
        [Display(Name = "Total ($)")]
        public decimal Total { get; set; }

        [Required]
        [StringLength(20)]
        [Column("estado")]
        [Display(Name = "estado")]
        public string estado { get; set; } = "Pendiente";

        [Required]
        [StringLength(20)]
        [Column("tipo_documento")]
        [Display(Name = "Tipo de Documento")]
        public string TipoDocumento { get; set; } = "Factura";

        // Campos Wompi
        [Column("wompi_id_enlace")]
        [Display(Name = "Wompi ID Enlace")]
        public int? WompiIdEnlace { get; set; }

        [StringLength(500)]
        [Column("wompi_url_enlace")]
        [Display(Name = "Wompi URL Enlace")]
        public string WompiUrlEnlace { get; set; }

        [StringLength(500)]
        [Column("wompi_url_qr")]
        [Display(Name = "Wompi URL QR")]
        public string WompiUrlQr { get; set; }

        [StringLength(100)]
        [Column("wompi_id_transaccion")]
        [Display(Name = "Wompi ID Transacción")]
        public string WompiIdTransaccion { get; set; }

        [Column("wompi_es_aprobada")]
        [Display(Name = "Wompi Aprobada")]
        public bool? WompiEsAprobada { get; set; }

        // Relaciones
        [ForeignKey("ClienteId")]
        public virtual Cliente Cliente { get; set; }

        public virtual ICollection<VentaDetalle> Detalles { get; set; } = new HashSet<VentaDetalle>();
        public virtual ICollection<DatosFiscal> DatosFiscales { get; set; } = new HashSet<DatosFiscal>();
        public virtual ICollection<FacturaElectronica> FacturasElectronicas { get; set; } = new HashSet<FacturaElectronica>();
    }
}

