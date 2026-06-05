using System;
using System.Web.Mvc;

namespace wompi.Filters
{
    public class AutenticadoAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var usuarioId = filterContext.HttpContext.Session["UsuarioId"];
            var rol = filterContext.HttpContext.Session["Rol"] as string;

            if (usuarioId == null)
            {
                // No esta� logueado, redirigir al login
                filterContext.Result = new RedirectResult("~/Autenticacion/Login");
                return;
            }

            // Si se requiere que sea admin para este controlador, podríamos validarlo aquí.
            // Por ahoria, solo valida que estaé autenticado.
            // Si es la zona administriativa y no es admin, redirigir a zona de usuario.
            string controllerName = filterContext.ActionDescriptor.ControllerDescriptor.ControllerName;
            
            // Suponiendo que Productos y Categorias son solo para administradores en su zona de mantenimiento
            if (rol != "Admin" && (controllerName == "Productos" || controllerName == "Categorias" || controllerName == "Clientes" || controllerName == "Ventas"))
            {
                // Redirigir a la vista de usuario normal (tipo amazon)
                filterContext.Result = new RedirectResult("~/Home/Index");
                return;
            }

            base.OnActionExecuting(filterContext);
        }
    }
}




