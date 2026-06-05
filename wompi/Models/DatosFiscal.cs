using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wompi.Models
{
    [Table("datosfiscal")]
    public class DatosFiscal
    {
        [Key]
        [Column("fiscal_id")]
        [Display(Name = "ID Datos Fiscales")]
        public int FiscalId { get; set; }

        [Required]
        [Column("venta_id")]
        [Display(Name = "Venta")]
        public int VentaId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("tipo_documento")]
        [Display(Name = "Tipo de Documento")]
        public string TipoDocumento { get; set; } = "Factura"; // 'Factura' o 'CCF'

        // Campos comunes
        [Required(ErrorMessage = "El nombre del receptor es obligatorio")]
        [StringLength(150)]
        [Column("nombre_receptor")]
        [Display(Name = "Nombre del Receptor")]
        public string NombreReceptor { get; set; }

        [Required(ErrorMessage = "El email del receptor es obligatorio")]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Correo electronico inv�lido")]
        [Column("email_receptor")]
        [Display(Name = "Email del Receptor")]
        public string EmailReceptor { get; set; }

        [StringLength(20)]
        [Column("telefono_receptor")]
        [Display(Name = "Telefono del Receptor")]
        public string TelefonoReceptor { get; set; }

        [StringLength(250)]
        [Column("direccion_receptor")]
        [Display(Name = "Direccion del Receptor")]
        public string DireccionReceptor { get; set; }

        // Campos específicos de Factura (Consumidor)
        [StringLength(12)]
        [Column("dui")]
        [Display(Name = "DUI")]
        public string Dui { get; set; }

        // Campos específicos de CCF (Empresa)
        [StringLength(200)]
        [Column("razon_social")]
        [Display(Name = "Razón Social")]
        public string RazonSocial { get; set; }

        [StringLength(20)]
        [Column("nit")]
        [Display(Name = "NIT")]
        public string Nit { get; set; }

        [StringLength(15)]
        [Column("nrc")]
        [Display(Name = "NRC")]
        public string Nrc { get; set; }

        [StringLength(200)]
        [Column("giro")]
        [Display(Name = "Giro / Actividad Económica")]
        public string Giro { get; set; }

        // C�lculos de IVA desglosados
        [Column("subtotal_sin_iva")]
        [Display(Name = "Subtotal sin IVA ($)")]
        public decimal? SubtotalSinIva { get; set; }

        [Column("iva")]
        [Display(Name = "IVA ($)")]
        public decimal? Iva { get; set; }

        [Column("total_con_iva")]
        [Display(Name = "Total con IVA ($)")]
        public decimal? TotalConIva { get; set; }

        // Relaciones
        [ForeignKey("VentaId")]
        public virtual Venta Venta { get; set; }
    }
}




