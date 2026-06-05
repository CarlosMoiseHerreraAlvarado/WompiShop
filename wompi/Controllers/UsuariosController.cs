using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;

namespace wompi.Controllers
{
    public class UsuariosController : Controller
    {
        private VentasDbContext db = new VentasDbContext();

        // Verificar sesión y rol
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
            if (Session["UsuarioId"] == null || Session["Rol"] as string != "Admin")
            {
                filterContext.Result = new RedirectResult("~/Autenticacion/Login");
            }
        }

        // GET: Usuarios
        public ActionResult Index()
        {
            var usuarios = db.Usuarios.Include(u => u.Rol).Include(u => u.Cliente).OrderBy(u => u.NombreUsuario).ToList();
            return View(usuarios);
        }

        // GET: Usuarios/Create
        public ActionResult Create()
        {
            ViewBag.RolId = new SelectList(db.Roles.ToList(), "RolId", "Nombre");
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "NombreUsuario,Email,PasswordHash,RolId,Activo")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                if (db.Usuarios.Any(u => u.Email == usuario.Email))
                {
                    ModelState.AddModelError("Email", "El correo ya esta registrado.");
                    ViewBag.RolId = new SelectList(db.Roles.ToList(), "RolId", "Nombre", usuario.RolId);
                    return View(usuario);
                }

                usuario.PasswordHash = EncriptarClave(usuario.PasswordHash);
                usuario.FechaCreacion = DateTime.Now;
                db.Usuarios.Add(usuario);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.RolId = new SelectList(db.Roles.ToList(), "RolId", "Nombre", usuario.RolId);
            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null)
            {
                return HttpNotFound();
            }
            ViewBag.RolId = new SelectList(db.Roles.ToList(), "RolId", "Nombre", usuario.RolId);
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "UsuarioId,NombreUsuario,Email,RolId,Activo")] Usuario usuarioForm, string ClaveNueva)
        {
            // Remover validación del PasswordHash si se deja en blanco
            ModelState.Remove("PasswordHash");

            if (ModelState.IsValid)
            {
                var usuario = db.Usuarios.Find(usuarioForm.UsuarioId);
                if (usuario == null) return HttpNotFound();

                usuario.NombreUsuario = usuarioForm.NombreUsuario;
                usuario.Email = usuarioForm.Email;
                usuario.RolId = usuarioForm.RolId;
                usuario.Activo = usuarioForm.Activo;

                if (!string.IsNullOrEmpty(ClaveNueva))
                {
                    usuario.PasswordHash = EncriptarClave(ClaveNueva);
                }

                db.Entry(usuario).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.RolId = new SelectList(db.Roles.ToList(), "RolId", "Nombre", usuarioForm.RolId);
            return View(usuarioForm);
        }

        private string EncriptarClave(string clave)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(clave));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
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
