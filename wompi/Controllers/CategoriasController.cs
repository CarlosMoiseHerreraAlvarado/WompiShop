using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;

namespace wompi.Controllers
{
    public class CategoriasController : Controller
    {
        private VentasDbContext db = new VentasDbContext();

        // Verificar sesión y rol
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
            if (Session["UsuarioId"] == null || Session["Rol"] as string != "Admin")
            {
                filterContext.Result = new RedirectResult("~/Admin/Login");
            }
        }

        // GET: Categorias
        public ActionResult Index()
        {
            return View(db.Categorias.OrderBy(c => c.Nombre).ToList());
        }

        // GET: Categorias/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Categorias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CategoriaId,Nombre,Descripcion,Activa")] Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                bool existe = db.Categorias.Any(c => c.Nombre.ToLower() == categoria.Nombre.ToLower());
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "Ya existe una categoria con este nombre.");
                    return View(categoria);
                }

                db.Categorias.Add(categoria);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(categoria);
        }

        // GET: Categorias/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Categoria categoria = db.Categorias.Find(id);
            if (categoria == null)
            {
                return HttpNotFound();
            }
            return View(categoria);
        }

        // POST: Categorias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CategoriaId,Nombre,Descripcion,Activa")] Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                bool existe = db.Categorias.Any(c => c.Nombre.ToLower() == categoria.Nombre.ToLower() && c.CategoriaId != categoria.CategoriaId);
                if (existe)
                {
                    ModelState.AddModelError("Nombre", "Ya existe otra categoria con este nombre.");
                    return View(categoria);
                }

                db.Entry(categoria).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(categoria);
        }

        // GET: Categorias/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Categoria categoria = db.Categorias.Find(id);
            if (categoria == null)
            {
                return HttpNotFound();
            }
            return View(categoria);
        }

        // POST: Categorias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Categoria categoria = db.Categorias.Find(id);
            
            categoria.Activa = false;
            db.Entry(categoria).State = EntityState.Modified;
            db.SaveChanges();
            return RedirectToAction("Index");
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


