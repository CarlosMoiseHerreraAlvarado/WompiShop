using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using wompi.Data;
using wompi.Models;
using wompi.Services;

namespace wompi.Controllers
{
    [wompi.Filters.Autenticado]
    public class VentasController : Controller
    {
        private VentasDbContext _db = new VentasDbContext();
        private readonly WompiService _wompi = new WompiService();

        // GET: Ventas
        public ActionResult Index()
        {
            var ventas = _db.Ventas
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.FechaVenta)
                .ToList();
            return View(ventas);
        }

        // GET: Ventas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var v = _db.Ventas
                .Include(x => x.Cliente)
                .Include(x => x.Detalles.Select(d => d.Producto))
                .Include(x => x.DatosFiscales)
                .Include(x => x.FacturasElectronicas)
                .FirstOrDefault(x => x.VentaId == id.Value);
            return v == null ? HttpNotFound() : (ActionResult)View(v);
        }

        // GET: Ventas/Create
        public ActionResult Create()
        {
            ViewBag.Clientes = new SelectList(_db.Clientes.OrderBy(c => c.Nombre).ToList(), "ClienteId", "Nombre");
            ViewBag.Productos = _db.Productos.Where(p => p.Activo && p.Stock > 0).OrderBy(p => p.Nombre).ToList();
            return View(new Venta());
        }

        // POST: Ventas/Create
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Create(Venta venta, int[] ProductoIds, int[] Cantidades)
        {
            venta.Detalles = new List<VentaDetalle>();

            if (ProductoIds != null)
            {
                for (int i = 0; i < ProductoIds.Length; i++)
                {
                    if (Cantidades[i] > 0)
                    {
                        var prodId = ProductoIds[i];
                        var prod = _db.Productos.Find(prodId);
                        if (prod != null)
                        {
                            venta.Detalles.Add(new VentaDetalle
                            {
                                ProductoId = prod.ProductoId,
                                PrecioUnitario = prod.Precio,
                                Cantidad = Cantidades[i]
                            });
                        }
                    }
                }
            }

            venta.Total = venta.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            venta.FechaVenta = DateTime.Now;
            venta.estado = "Pendiente";

            if (!ModelState.IsValid || !venta.Detalles.Any())
            {
                ModelState.AddModelError("", "Debe seleccionar un cliente y agregar al menos un producto con cantidad v�lida.");
                ViewBag.Clientes = new SelectList(_db.Clientes.OrderBy(c => c.Nombre).ToList(), "ClienteId", "Nombre", venta.ClienteId);
                ViewBag.Productos = _db.Productos.Where(p => p.Activo && p.Stock > 0).OrderBy(p => p.Nombre).ToList();
                return View(venta);
            }

            try
            {
                _db.Ventas.Add(venta);
                _db.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar la venta: " + ex.Message);
                ViewBag.Clientes = new SelectList(_db.Clientes.OrderBy(c => c.Nombre).ToList(), "ClienteId", "Nombre", venta.ClienteId);
                ViewBag.Productos = _db.Productos.Where(p => p.Activo && p.Stock > 0).OrderBy(p => p.Nombre).ToList();
                return View(venta);
            }
        }

        // GET: Ventas/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var v = _db.Ventas
                .Include(x => x.Cliente)
                .Include(x => x.Detalles.Select(d => d.Producto))
                .FirstOrDefault(x => x.VentaId == id.Value);
            return v == null ? HttpNotFound() : (ActionResult)View(v);
        }

        // POST: Ventas/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var v = _db.Ventas.Include(x => x.Detalles).FirstOrDefault(x => x.VentaId == id);
                if (v != null)
                {
                    // Remover Detalles primero
                    _db.VentaDetalles.RemoveRange(v.Detalles);
                    _db.Ventas.Remove(v);
                    _db.SaveChanges();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al eliminar la venta: " + ex.Message);
                var v = _db.Ventas
                    .Include(x => x.Cliente)
                    .Include(x => x.Detalles.Select(d => d.Producto))
                    .FirstOrDefault(x => x.VentaId == id);
                return View("Delete", v);
            }
        }

        // =============================================
        // POST: Ventas/Pagar/5
        // Generia el enlace Wompi y redirige al cliente
        // =============================================
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Pagar(int id)
        {
            var venta = _db.Ventas.Include(v => v.Cliente).FirstOrDefault(v => v.VentaId == id);
            if (venta == null) return HttpNotFound();

            try
            {
                string urlRetorno = Url.Action("PagoResultado", "Ventas",
                    new { id = venta.VentaId }, Request.Url.Scheme);

                var resp = await _wompi.CrearEnlacePagoAsync(
                    identificadorComercio: $"VENTA-{venta.VentaId}",
                    monto: venta.Total,
                    nombreProducto: $"Venta #{venta.VentaId} - {venta.Cliente.Nombre}",
                    urlRedirect: urlRetorno
                );

                venta.WompiIdEnlace = resp.IdEnlace;
                venta.WompiUrlEnlace = resp.UrlEnlace;
                venta.WompiUrlQr = resp.UrlQrCodeEnlace;
                _db.SaveChanges();

                return Redirect(resp.UrlEnlace);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al Generar pago: " + ex.Message;
                return RedirectToAction("Details", new { id });
            }
        }

        // =============================================
        // GET: Ventas/PagoResultado/5
        // Wompi redirige aquí después del pago
        // =============================================
        public ActionResult PagoResultado(int id, bool? esAprobada, string idTransaccion)
        {
            var venta = _db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles.Select(d => d.Producto))
                .FirstOrDefault(v => v.VentaId == id);
            
            if (venta == null) return HttpNotFound();

            if (esAprobada.HasValue && !string.IsNullOrEmpty(idTransaccion) && venta.estado == "Pendiente")
            {
                venta.WompiIdTransaccion = idTransaccion;
                venta.WompiEsAprobada = esAprobada.Value;
                venta.estado = esAprobada.Value ? "Pagada" : "Cancelada";

                if (esAprobada.Value)
                {
                    // Descontar stock
                    foreach (var det in venta.Detalles)
                    {
                        var prod = _db.Productos.Find(det.ProductoId);
                        if (prod != null)
                        {
                            prod.Stock = Math.Max(0, prod.Stock - det.Cantidad);
                        }
                    }
                }
                _db.SaveChanges();
            }

            return View(venta);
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



