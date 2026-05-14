using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using wompi.Data;
using wompi.Models;
using wompi.Services;

namespace Ventas.Controllers
{
    public class TiendaController : Controller
    {
        private readonly ProductoRepository _productoRepo = new ProductoRepository();
        private readonly VentaRepository _ventaRepo = new VentaRepository();
        private readonly ClienteRepository _clienteRepo = new ClienteRepository();
        private readonly WompiService _wompi = new WompiService();

        // GET: Tienda
        // Muestra todos los productos con el carrito
        public ActionResult Index()
        {
            var productos = _productoRepo.GetAll()
                            .Where(p => p.Stock > 0)
                            .ToList();
            return View(productos);
        }

        // POST: Tienda/Checkout
        // Recibe el carrito en JSON, crea la venta y redirige a Wompi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(string carritoJson, string clienteNombre, string clienteEmail)
        {
            // 1. Validar cliente (crear si no existe)
            if (string.IsNullOrWhiteSpace(clienteNombre) || string.IsNullOrWhiteSpace(clienteEmail))
            {
                TempData["Error"] = "Nombre y correo son obligatorios.";
                return RedirectToAction("Index");
            }

            // 2. Deserializar carrito
            List<CarritoItemDto> items;
            try
            {
                items = JsonConvert.DeserializeObject<List<CarritoItemDto>>(carritoJson);
            }
            catch
            {
                TempData["Error"] = "Carrito inválido.";
                return RedirectToAction("Index");
            }

            if (items == null || !items.Any())
            {
                TempData["Error"] = "El carrito está vacío.";
                return RedirectToAction("Index");
            }

            try
            {
                // 3. Buscar o crear cliente
                var clientes = _clienteRepo.GetAll().ToList();
                var cliente = clientes.FirstOrDefault(c =>
                   string.Equals(c.Email, clienteEmail, StringComparison.OrdinalIgnoreCase));

                int clienteId;
                if (cliente == null)
                {
                    clienteId = _clienteRepo.Insert(new Cliente
                    {
                        Nombre = clienteNombre,
                        Email = clienteEmail,
                        Telefono = null,
                        Direccion = null
                    });
                }
                else
                {
                    clienteId = cliente.ClienteId;
                }

                // 4. Construir la venta con detalle
                var venta = new Venta { ClienteId = clienteId, Detalle = new List<VentaDetalleItem>() };

                foreach (var item in items)
                {
                    var prod = _productoRepo.GetById(item.ProductoId);
                    if (prod == null || prod.Stock < item.Cantidad)
                    {
                        TempData["Error"] = $"Stock insuficiente para '{prod?.Nombre ?? "producto"}'.";
                        return RedirectToAction("Index");
                    }

                    venta.Detalle.Add(new VentaDetalleItem
                    {
                        ProductoId = prod.ProductoId,
                        ProductoNombre = prod.Nombre,
                        PrecioUnitario = prod.Precio,
                        Cantidad = item.Cantidad
                    });
                }

                venta.Total = venta.Detalle.Sum(d => d.Subtotal);

                // 5. Insertar venta
                int ventaId = _ventaRepo.Insert(venta);

                // 6. Generar enlace Wompi
                string urlRetorno = Url.Action("Confirmacion", "Tienda",
                    new { id = ventaId }, Request.Url.Scheme);

                var resp = await _wompi.CrearEnlacePagoAsync(
                    identificadorComercio: $"TIENDA-{ventaId}",
                    monto: venta.Total,
                    nombreProducto: $"Pedido #{ventaId}",
                    urlRedirect: urlRetorno
                );

                _ventaRepo.GuardarEnlaceWompi(ventaId, resp.IdEnlace, resp.UrlEnlace, resp.UrlQrCodeEnlace);

                // 7. Redirigir al pago
                return Redirect(resp.UrlEnlace);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error al procesar el pedido: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // GET: Tienda/Confirmacion/5
        // Wompi redirige aquí después del pago
        public ActionResult Confirmacion(int id, bool? esAprobada, string idTransaccion)
        {
            if (esAprobada.HasValue && !string.IsNullOrEmpty(idTransaccion))
                _ventaRepo.ActualizarEstadoPago(id, idTransaccion, esAprobada.Value);

            var venta = _ventaRepo.GetById(id);
            return View(venta);
        }
    }

    // DTO simple para deserializar el carrito JSON del POST
    public class CarritoItemDto
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}