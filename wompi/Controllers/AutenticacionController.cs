using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Mvc;
using wompi.Models;
using wompi.Data;

namespace wompi.Controllers
{
    public class AutenticacionController : Controller
    {
        private VentasDbContext db = new VentasDbContext();

        // GET: Autenticacion/Login
        public ActionResult Login()
        {
            // Si ya esta� logueado, redirigir
            if (Session["UsuarioId"] != null)
            {
                if ((string)Session["Rol"] == "Admin")
                    return RedirectToAction("Index", "Productos");
                else
                    return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Autenticacion/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string correo, string clave)
        {
            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(clave))
            {
                ViewBag.Error = "Debe ingresar correo y clave.";
                return View();
            }

            string claveHash = EncriptarClave(clave);
            var usuario = db.Usuarios.FirstOrDefault(u => u.Email == correo && u.PasswordHash == claveHash);

            if (usuario != null)
            {
                if (usuario.Activo == false)
                {
                    ViewBag.Error = "Cuenta inactiva. Contacte al administrador.";
                    return View();
                }

                // Guardar en sesión
                Session["UsuarioId"] = usuario.UsuarioId;
                Session["UsuarioNombre"] = usuario.NombreUsuario;
                
                // Buscar rol
                var rol = db.Roles.FirstOrDefault(r => r.RolId == usuario.RolId);
                Session["Rol"] = rol != null ? rol.Nombre : "Cliente";

                // ReDireccion tipo Amazon (Admin a panel, Cliente a home)
                if ((string)Session["Rol"] == "Admin")
                {
                    return RedirectToAction("Index", "Productos");
                }
                else
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "Correo o clave incorrectos.";
            return View();
        }

        // POST: Autenticacion/Registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registro(string nombre, string correo, string clave, string confirmarClave)
        {
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(clave))
            {
                ViewBag.RegistroError = "Todos los campos son obligatorios.";
                return View("Login");
            }

            if (clave != confirmarClave)
            {
                ViewBag.RegistroError = "Las claves no coinciden.";
                return View("Login");
            }

            if (db.Usuarios.Any(u => u.Email == correo))
            {
                ViewBag.RegistroError = "El correo ya esta� registrado.";
                return View("Login");
            }

            // Asignar rol Cliente (id_rol = 2) por defecto si existe
            int idRolCliente = 2; 
            var rolCliente = db.Roles.FirstOrDefault(r => r.Nombre == "Cliente");
            if (rolCliente != null)
            {
                idRolCliente = rolCliente.RolId;
            }

            var nuevoUsuario = new Usuario
            {
                NombreUsuario = nombre,
                Email = correo,
                PasswordHash = EncriptarClave(clave),
                RolId = idRolCliente,
                Activo = true,
                FechaCreacion = DateTime.Now
            };

            db.Usuarios.Add(nuevoUsuario);
            db.SaveChanges();

            // Auto-login después de registro
            Session["UsuarioId"] = nuevoUsuario.UsuarioId;
            Session["UsuarioNombre"] = nuevoUsuario.NombreUsuario;
            Session["Rol"] = "Cliente";

            return RedirectToAction("Index", "Home");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        public ActionResult SeedAdmin()
        {
            try
            {
                // Crear rol Admin si no existe
                var rolAdmin = db.Roles.FirstOrDefault(r => r.Nombre == "Admin");
                if (rolAdmin == null)
                {
                    rolAdmin = new Rol { Nombre = "Admin" };
                    db.Roles.Add(rolAdmin);
                }

                // Crear rol Cliente si no existe
                var rolCliente = db.Roles.FirstOrDefault(r => r.Nombre == "Cliente");
                if (rolCliente == null)
                {
                    rolCliente = new Rol { Nombre = "Cliente" };
                    db.Roles.Add(rolCliente);
                }
                db.SaveChanges();

                // Crear usuario Admin
                string correoAdmin = "admin@wompi.com";
                if (!db.Usuarios.Any(u => u.Email == correoAdmin))
                {
                    var nuevoAdmin = new Usuario
                    {
                        NombreUsuario = "administrador",
                        Email = correoAdmin,
                        PasswordHash = EncriptarClave("admin123"), // Contraseña por defecto
                        RolId = rolAdmin.RolId,
                        Activo = true,
                        FechaCreacion = DateTime.Now
                    };
                    db.Usuarios.Add(nuevoAdmin);
                    db.SaveChanges();
                    return Content("�Usuario Admin creado con éexito! Correo: admin@wompi.com | Clave: admin123. Ya puedes regresar a iniciar sesión.");
                }

                return Content("El usuario Admin ya existe. Correo: admin@wompi.com | Clave: admin123");
            }
            catch(Exception ex)
            {
                return Content("Error al crear admin: " + ex.Message);
            }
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



