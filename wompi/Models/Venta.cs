using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace wompi.Models
{
    public class Venta
    {
        [Display(Name = "ID Venta")]
        public int VentaId { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio")]
        [Display(Name = "Cliente")]
        public int ClienteId { get; set; }

        [Display(Name = "Cliente")]
        public string ClienteNombre { get; set; }

        [Display(Name = "Fecha")]
        public DateTime FechaVenta { get; set; }

        [Display(Name = "Total ($)")]
        public decimal Total { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; }

        // Campos Wompi
        public int? WompiIdEnlace { get; set; }
        public string WompiUrlEnlace { get; set; }
        public string WompiUrlQr { get; set; }
        public string WompiIdTransaccion { get; set; }
        public bool? WompiEsAprobada { get; set; }

        public List<VentaDetalleItem> Detalle { get; set; } = new List<VentaDetalleItem>();
    }

    public class VentaDetalleItem
    {
        public int ProductoId { get; set; }
        public string ProductoNombre { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}