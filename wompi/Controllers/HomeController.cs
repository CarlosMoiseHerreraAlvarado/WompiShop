using System;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;
using wompi.Data;

namespace wompi.Controllers
{
    public class HomeController : Controller
    {
        private VentasDbContext db = new VentasDbContext();

        public ActionResult Index()
        {
            try 
            {
                // 1. Obtener todas las categorías activas
                var categorias = db.Categorias.Where(c => c.Activa).ToList();
                ViewBag.Categorias = categorias;

                // 2. Obtener "Ofertas" reales: Productos con PrecioOferta no nulo y dentro del rango de fechas
                var ahora = DateTime.Now;
                var ofertas = db.Productos
                    .Include(p => p.Categoria)
                    .Include(p => p.Campania)
                    .Where(p => p.Activo && p.Stock > 0 && 
                        (
                            (p.PrecioOferta != null && p.OfertaInicio != null && p.OfertaFin != null && p.OfertaInicio <= ahora && p.OfertaFin >= ahora) 
                            || 
                            (p.CampaniaId != null && p.Campania.Activa && 
                                (p.Campania.FechaInicio == null || p.Campania.FechaInicio <= ahora) && 
                                (p.Campania.FechaFin == null || p.Campania.FechaFin >= ahora))
                        ))
                    .OrderByDescending(p => p.ProductoId)
                    .Take(6)
                    .ToList();

                return View(ofertas);
            } 
            catch (Exception ex) 
            {
                return Content("<pre>" + ex.ToString() + "</pre>");
            }
        }

        // Endpoint temporal para actualizar la base de datos de Supabase sin consola
        public ActionResult ActualizarBaseDatos()
        {
            try
            {
                // Agregamos las columnas si no existen.
                // En PostgreSQL, podemos intentar agregar las columnas directamente.
                string sql = @"
                    ALTER TABLE producto 
                    ADD COLUMN IF NOT EXISTS precio_oferta NUMERIC(10,2) NULL,
                    ADD COLUMN IF NOT EXISTS oferta_inicio TIMESTAMP NULL,
                    ADD COLUMN IF NOT EXISTS oferta_fin TIMESTAMP NULL;
                ";
                
                db.Database.ExecuteSqlCommand(sql);
                return Content("<h1>¡Base de datos actualizada con éxito!</h1><p>Las columnas precio_oferta, oferta_inicio y oferta_fin han sido creadas.</p><a href='/'>Volver al inicio</a>");
            }
            catch (Exception ex)
            {
                return Content("<h1>Error al actualizar la base de datos</h1><pre>" + ex.ToString() + "</pre>");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

