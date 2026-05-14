using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace wompi.Models
{
    public class Producto
    {
        [Display(Name = "ID")]
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [StringLength(300)]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, 99999.99, ErrorMessage = "Precio debe ser mayor a 0")]
        [Display(Name = "Precio ($)")]
        public decimal Precio { get; set; }

        [Required]
        [Range(0, 9999)]
        [Display(Name = "Stock")]
        public int Stock { get; set; }
    }
}