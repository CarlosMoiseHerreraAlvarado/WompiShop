using System;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;
using wompi.Filters;
using wompi.Helpers;

namespace wompi.Controllers
{
    [Autenticado]
    public class ProductosController : Controller
    {
        private readonly VentasDbContext _db = new VentasDbContext();

        // GET: Productos
        public ActionResult Index()
        {
            // Cargar productos con sus respectivas categorías
            var productos = _db.Productos
                .Include(p => p.Categoria)
                .OrderBy(p => p.ProductoId)
                .ToList();
            return View(productos);
        }

        // GET: Productos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = _db.Productos
                .Include(c => c.Categoria)
                .FirstOrDefault(x => x.ProductoId == id.Value);
            return p == null ? HttpNotFound() : (ActionResult)View(p);
        }

        // GET: Productos/Create
        public ActionResult Create()
        {
            ViewBag.CategoriaId = new SelectList(_db.Categorias.Where(c => c.Activa).ToList(), "CategoriaId", "Nombre");
            ViewBag.CampaniaId = new SelectList(_db.Campanias.Where(c => c.Activa).ToList(), "CampaniaId", "Nombre");
            return View(new Producto());
        }

        // POST: Productos/Create
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoriaId = new SelectList(_db.Categorias.Where(c => c.Activa).ToList(), "CategoriaId", "Nombre", producto.CategoriaId);
                ViewBag.CampaniaId = new SelectList(_db.Campanias.Where(c => c.Activa).ToList(), "CampaniaId", "Nombre", producto.CampaniaId);
                return View(producto);
            }
            try
            {
                _db.Productos.Add(producto);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar el producto: " + ex.Message);
                ViewBag.CategoriaId = new SelectList(_db.Categorias.Where(c => c.Activa).ToList(), "CategoriaId", "Nombre", producto.CategoriaId);
                ViewBag.CampaniaId = new SelectList(_db.Campanias.Where(c => c.Activa).ToList(), "CampaniaId", "Nombre", producto.CampaniaId);
                return View(producto);
            }
        }

        // GET: Productos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = _db.Productos.Find(id.Value);
            if (p == null) return HttpNotFound();
            ViewBag.CategoriaId = new SelectList(_db.Categorias.Where(c => c.Activa).ToList(), "CategoriaId", "Nombre", p.CategoriaId);
            ViewBag.CampaniaId = new SelectList(_db.Campanias.Where(c => c.Activa).ToList(), "CampaniaId", "Nombre", p.CampaniaId);
            return View(p);
        }

        // POST: Productos/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CategoriaId = new SelectList(_db.Categorias.Where(c => c.Activa).ToList(), "CategoriaId", "Nombre", producto.CategoriaId);
                ViewBag.CampaniaId = new SelectList(_db.Campanias.Where(c => c.Activa).ToList(), "CampaniaId", "Nombre", producto.CampaniaId);
                return View(producto);
            }
            try
            {
                _db.Entry(producto).State = EntityState.Modified;
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar el producto: " + ex.Message);
                ViewBag.CategoriaId = new SelectList(_db.Categorias.Where(c => c.Activa).ToList(), "CategoriaId", "Nombre", producto.CategoriaId);
                ViewBag.CampaniaId = new SelectList(_db.Campanias.Where(c => c.Activa).ToList(), "CampaniaId", "Nombre", producto.CampaniaId);
                return View(producto);
            }
        }

        // GET: Productos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = _db.Productos
                .Include(c => c.Categoria)
                .FirstOrDefault(x => x.ProductoId == id.Value);
            return p == null ? HttpNotFound() : (ActionResult)View(p);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var p = _db.Productos.Find(id);
                if (p != null)
                {
                    p.Activo = false;
                    _db.Entry(p).State = EntityState.Modified;
                    _db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al eliminar el producto: " + ex.Message);
                var p = _db.Productos.Include(x => x.Categoria).FirstOrDefault(x => x.ProductoId == id);
                return View("Delete", p);
            }
        }

        // ====== VISTAS DE REPORTES ======

        public ActionResult ReporteSimple()
        {
            return View();
        }

        public ActionResult Reporteparametrizado()
        {
            return View();
        }

        // Se eliminaron los métodos de Crystal Reports por incompatibilidad con VS 2026.

        // Endpoint AJAX para llenar el select del reporte parametrizado
        public JsonResult GetCategorias()
        {
            var cats = _db.Categorias
                .Where(c => c.Activa)
                .Select(c => c.Nombre)
                .ToList();
            return Json(new { resultado = cats }, JsonRequestBehavior.AllowGet);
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



