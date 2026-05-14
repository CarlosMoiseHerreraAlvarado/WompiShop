using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;
using wompi.Services;

namespace wompi.Controllers
{
    public class VentasController : Controller
    {
        private readonly VentaRepository _ventaRepo = new VentaRepository();
        private readonly ClienteRepository _clienteRepo = new ClienteRepository();
        private readonly ProductoRepository _productoRepo = new ProductoRepository();
        private readonly WompiService _wompi = new WompiService();

        // GET: Ventas
        public ActionResult Index() => View(_ventaRepo.GetAll());

        // GET: Ventas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var v = _ventaRepo.GetById(id.Value);
            return v == null ? HttpNotFound() : (ActionResult)View(v);
        }

        // GET: Ventas/Create
        public ActionResult Create()
        {
            ViewBag.Clientes = new SelectList(_clienteRepo.GetAll(), "ClienteId", "Nombre");
            ViewBag.Productos = _productoRepo.GetAll().ToList();
            return View(new Venta());
        }

        // POST: Ventas/Create
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Venta venta, int[] ProductoIds, int[] Cantidades)
        {
            venta.Detalle = new List<VentaDetalleItem>();

            if (ProductoIds != null)
            {
                for (int i = 0; i < ProductoIds.Length; i++)
                {
                    var prod = _productoRepo.GetById(ProductoIds[i]);
                    if (prod != null && Cantidades[i] > 0)
                        venta.Detalle.Add(new VentaDetalleItem
                        {
                            ProductoId = prod.ProductoId,
                            PrecioUnitario = prod.Precio,
                            Cantidad = Cantidades[i]
                        });
                }
            }

            venta.Total = venta.Detalle.Sum(d => d.Subtotal);

            if (!ModelState.IsValid || !venta.Detalle.Any())
            {
                ModelState.AddModelError("", "Debe agregar al menos un producto.");
                ViewBag.Clientes = new SelectList(_clienteRepo.GetAll(), "ClienteId", "Nombre");
                ViewBag.Productos = _productoRepo.GetAll().ToList();
                return View(venta);
            }

            try
            {
                _ventaRepo.Insert(venta);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar: " + ex.Message);
                ViewBag.Clientes = new SelectList(_clienteRepo.GetAll(), "ClienteId", "Nombre");
                ViewBag.Productos = _productoRepo.GetAll().ToList();
                return View(venta);
            }
        }

        // GET: Ventas/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var v = _ventaRepo.GetById(id.Value);
            return v == null ? HttpNotFound() : (ActionResult)View(v);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                _ventaRepo.Delete(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al eliminar: " + ex.Message);
                return View("Delete", _ventaRepo.GetById(id));
            }
        }

        // =============================================
        // POST: Ventas/Pagar/5
        // Genera el enlace Wompi y redirige al cliente
        // =============================================
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Pagar(int id)
        {
            var venta = _ventaRepo.GetById(id);
            if (venta == null) return HttpNotFound();

            try
            {
                string urlRetorno = Url.Action("PagoResultado", "Ventas",
                    new { id = venta.VentaId }, Request.Url.Scheme);

                var resp = await _wompi.CrearEnlacePagoAsync(
                    identificadorComercio: $"VENTA-{venta.VentaId}",
                    monto: venta.Total,
                    nombreProducto: $"Venta #{venta.VentaId} - {venta.ClienteNombre}",
                    urlRedirect: urlRetorno
                );

                _ventaRepo.GuardarEnlaceWompi(
                    venta.VentaId, resp.IdEnlace, resp.UrlEnlace, resp.UrlQrCodeEnlace);

                return Redirect(resp.UrlEnlace);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al generar pago: " + ex.Message;
                return RedirectToAction("Details", new { id });
            }
        }

        // =============================================
        // GET: Ventas/PagoResultado/5
        // Wompi redirige aquí después del pago
        // =============================================
        public ActionResult PagoResultado(int id, bool? esAprobada, string idTransaccion)
        {
            if (esAprobada.HasValue && !string.IsNullOrEmpty(idTransaccion))
                _ventaRepo.ActualizarEstadoPago(id, idTransaccion, esAprobada.Value);

            var venta = _ventaRepo.GetById(id);
            return View(venta);
        }
    }
}