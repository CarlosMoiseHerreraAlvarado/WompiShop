using System;
using System.Net;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;

namespace wompi.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ProductoRepository _repo = new ProductoRepository();

        public ActionResult Index() => View(_repo.GetAll());

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = _repo.GetById(id.Value);
            return p == null ? HttpNotFound() : (ActionResult)View(p);
        }

        public ActionResult Create() => View(new Producto());

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Producto producto)
        {
            if (!ModelState.IsValid) return View(producto);
            try
            {
                _repo.Insert(producto);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                return View(producto);
            }
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = _repo.GetById(id.Value);
            return p == null ? HttpNotFound() : (ActionResult)View(p);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(Producto producto)
        {
            if (!ModelState.IsValid) return View(producto);
            try
            {
                _repo.Update(producto);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                return View(producto);
            }
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var p = _repo.GetById(id.Value);
            return p == null ? HttpNotFound() : (ActionResult)View(p);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _repo.Delete(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al eliminar: " + ex.Message);
                return View("Delete", _repo.GetById(id));
            }
        }
    }
}