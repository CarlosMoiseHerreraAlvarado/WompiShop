using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;

namespace wompi.Controllers
{
    public class CampaniasController : Controller
    {
        private VentasDbContext db = new VentasDbContext();

        // GET: Campanias
        public ActionResult Index()
        {
            if (Session["UsuarioId"] == null || Session["Rol"].ToString() != "Admin")
                return RedirectToAction("Login", "Autenticacion");

            return View(db.Campanias.OrderByDescending(c => c.FechaCreacion).ToList());
        }

        // GET: Campanias/Create
        public ActionResult Create()
        {
            if (Session["UsuarioId"] == null || Session["Rol"].ToString() != "Admin")
                return RedirectToAction("Login", "Autenticacion");

            return View();
        }

        // POST: Campanias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CampaniaId,Nombre,ColorHex,ImagenUrl,Activa,FechaInicio,FechaFin")] Campania campania)
        {
            if (Session["UsuarioId"] == null || Session["Rol"].ToString() != "Admin")
                return RedirectToAction("Login", "Autenticacion");

            if (ModelState.IsValid)
            {
                campania.FechaCreacion = DateTime.Now;
                db.Campanias.Add(campania);
                db.SaveChanges();
                TempData["Success"] = "Coleccion de Oferta creada exitosamente.";
                return RedirectToAction("Index");
            }

            return View(campania);
        }

        // GET: Campanias/Edit/5
        public ActionResult Edit(int? id)
        {
            if (Session["UsuarioId"] == null || Session["Rol"].ToString() != "Admin")
                return RedirectToAction("Login", "Autenticacion");

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Campania campania = db.Campanias.Find(id);
            if (campania == null)
            {
                return HttpNotFound();
            }
            return View(campania);
        }

        // POST: Campanias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CampaniaId,Nombre,ColorHex,ImagenUrl,Activa,FechaCreacion,FechaInicio,FechaFin")] Campania campania)
        {
            if (Session["UsuarioId"] == null || Session["Rol"].ToString() != "Admin")
                return RedirectToAction("Login", "Autenticacion");

            if (ModelState.IsValid)
            {
                db.Entry(campania).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Success"] = "Coleccion de Oferta actualizada exitosamente.";
                return RedirectToAction("Index");
            }
            return View(campania);
        }

        // GET: Campanias/Delete/5
        public ActionResult Delete(int? id)
        {
            if (Session["UsuarioId"] == null || Session["Rol"].ToString() != "Admin")
                return RedirectToAction("Login", "Autenticacion");

            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Campania campania = db.Campanias.Find(id);
            if (campania == null)
            {
                return HttpNotFound();
            }
            return View(campania);
        }

        // POST: Campanias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (Session["UsuarioId"] == null || Session["Rol"].ToString() != "Admin")
                return RedirectToAction("Login", "Autenticacion");

            Campania campania = db.Campanias.Find(id);
            db.Campanias.Remove(campania);
            db.SaveChanges();
            TempData["Success"] = "Coleccion de Oferta eliminada exitosamente.";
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
