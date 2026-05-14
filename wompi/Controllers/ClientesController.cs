using System;
using System.Net;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;

namespace wompi.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ClienteRepository _repo = new ClienteRepository();

        public ActionResult Index() => View(_repo.GetAll());

        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = _repo.GetById(id.Value);
            return c == null ? HttpNotFound() : (ActionResult)View(c);
        }

        public ActionResult Create() => View(new Cliente());

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Cliente cliente)
        {
            if (!ModelState.IsValid) return View(cliente);
            try
            {
                _repo.Insert(cliente);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                return View(cliente);
            }
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = _repo.GetById(id.Value);
            return c == null ? HttpNotFound() : (ActionResult)View(c);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Edit(Cliente cliente)
        {
            if (!ModelState.IsValid) return View(cliente);
            try
            {
                _repo.Update(cliente);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                return View(cliente);
            }
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var c = _repo.GetById(id.Value);
            return c == null ? HttpNotFound() : (ActionResult)View(c);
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