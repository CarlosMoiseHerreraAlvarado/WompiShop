using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;

namespace wompi.Controllers
{
    [wompi.Filters.Autenticado]
    public class ClientesController : Controller
    {
        private readonly VentasDbContext _db = new VentasDbContext();

        // GET: Clientes
        public ActionResult Index()
        {
            var clientes = _db.Clientes.OrderBy(c => c.Nombre).ToList();
            return View(clientes);
        }

        // GET: Clientes/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = _db.Clientes.Find(id.Value);
            return c == null ? HttpNotFound() : (ActionResult)View(c);
        }

        // GET: Clientes/Create
        public ActionResult Create() => View(new Cliente());

        // POST: Clientes/Create
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Cliente cliente)
        {
            if (!ModelState.IsValid) return View(cliente);
            try
            {
                cliente.FechaRegistro = DateTime.Now;
                _db.Clientes.Add(cliente);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar el cliente: " + ex.Message);
                return View(cliente);
            }
        }

        // GET: Clientes/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = _db.Clientes.Find(id.Value);
            return c == null ? HttpNotFound() : (ActionResult)View(c);
        }

        // POST: Clientes/Edit/5
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(Cliente cliente)
        {
            if (!ModelState.IsValid) return View(cliente);
            try
            {
                _db.Entry(cliente).State = EntityState.Modified;
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar el cliente: " + ex.Message);
                return View(cliente);
            }
        }

        // GET: Clientes/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = _db.Clientes.Find(id.Value);
            return c == null ? HttpNotFound() : (ActionResult)View(c);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var c = _db.Clientes.Find(id);
                if (c != null)
                {
                    _db.Clientes.Remove(c);
                    _db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al eliminar el cliente: " + ex.Message);
                var c = _db.Clientes.Find(id);
                return View("Delete", c);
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

