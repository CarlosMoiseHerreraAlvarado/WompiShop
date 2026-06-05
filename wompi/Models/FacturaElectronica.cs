using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("facturaelectronica")]
    public class FacturaElectronica
    {
        [Key]
        [Column("factura_id")]
        [Display(Name = "ID Factura DTE")]
        public int FacturaId { get; set; }

        [Required]
        [Column("venta_id")]
        [Display(Name = "Venta")]
        public int VentaId { get; set; }

        [Required]
        [StringLength(36)]
        [Column("cod_generacion")]
        [Display(Name = "Código de Generacion DTE")]
        public string CodGeneracion { get; set; }

        [Required]
        [StringLength(31)]
        [Column("num_control")]
        [Display(Name = "Número de Control DTE")]
        public string NumControl { get; set; }

        [Required]
        [StringLength(20)]
        [Column("tipo_documento")]
        [Display(Name = "Tipo Documento")]
        public string TipoDocumento { get; set; } = "Factura";

        [Required]
        [Column("fecha_emision")]
        [Display(Name = "Fecha de Emisión")]
        public DateTime FechaEmision { get; set; } = DateTime.Now;

        [Required]
        [Column("json_dte")]
        [Display(Name = "JSON Completo DTE")]
        public string JsonDte { get; set; }

        [Required]
        [StringLength(64)]
        [Column("firma_hash")]
        [Display(Name = "Firma Hash SHA-256")]
        public string FirmaHash { get; set; }

        [StringLength(40)]
        [Column("sello_recepcion")]
        [Display(Name = "Sello de Recepción")]
        public string SelloRecepcion { get; set; }

        // Relaciones
        [ForeignKey("VentaId")]
        public virtual Venta Venta { get; set; }
    }
}


