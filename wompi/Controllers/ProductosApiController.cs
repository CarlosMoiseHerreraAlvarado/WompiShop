using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using wompi.Data;

namespace wompi.Controllers
{
    public class ProductosApiController : Controller
    {
        private readonly VentasDbContext _db = new VentasDbContext();

        // GET: api/productos
        [HttpGet]
        public ActionResult GetProductos()
        {
            try
            {
                var productos = _db.Productos
                    .Include(p => p.Categoria)
                    .Where(p => p.Activo)
                    .OrderBy(p => p.Nombre)
                    .Select(p => new
                    {
                        producto_id = p.ProductoId,
                        nombre = p.Nombre,
                        descripcion = p.Descripcion,
                        precio = p.Precio,
                        stock = p.Stock,
                        imagen_url = p.ImagenUrl,
                        activo = p.Activo,
                        categoria = p.Categoria != null ? new
                        {
                            categoria_id = p.Categoria.CategoriaId,
                            nombre = p.Categoria.Nombre
                        } : null
                    })
                    .ToList();

                return Json(new { success = true, count = productos.Count, data = productos }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al obtener el cat�logo: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}


