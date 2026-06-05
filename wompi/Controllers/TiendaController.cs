using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Newtonsoft.Json;
using wompi.Data;
using wompi.Models;
using wompi.Services;

namespace wompi.Controllers
{
    public class TiendaController : Controller
    {
        private readonly VentasDbContext _db = new VentasDbContext();
        private readonly WompiService _wompi = new WompiService();

        // GET: Tienda
        // Muestaria el cat�logo de productos con filtros de categoría y carrito
        public ActionResult Index(int? categoriaId, string query)
        {
            // Cargar categorías activas para el menú de filtros
            ViewBag.Categorias = _db.Categorias.Where(c => c.Activa).OrderBy(c => c.Nombre).ToList();
            ViewBag.CategoriaSeleccionada = categoriaId;
            ViewBag.Query = query;

            // Obtener productos activos
            var productosQuery = _db.Productos.Include(p => p.Categoria).Where(p => p.Activo && p.Stock > 0);

            // Filtrar por categoría
            if (categoriaId.HasValue)
            {
                productosQuery = productosQuery.Where(p => p.CategoriaId == categoriaId.Value);
            }

            // Filtrar por búsqueda de texto
            if (!string.IsNullOrWhiteSpace(query))
            {
                productosQuery = productosQuery.Where(p => p.Nombre.Contains(query) || p.Descripcion.Contains(query));
            }

            var productos = productosQuery.OrderBy(p => p.Nombre).ToList();
            return View(productos);
        }

        // GET: Tienda/Detalle/5
        // Muestra la vista dedicada del producto
        public ActionResult Detalle(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            var producto = _db.Productos.Include(p => p.Categoria).FirstOrDefault(p => p.ProductoId == id && p.Activo);
            if (producto == null)
            {
                TempData["Error"] = "El producto no existe o ya no está disponible.";
                return RedirectToAction("Index");
            }

            return View(producto);
        }

        // GET: Tienda/Ofertas
        // Muestra productos que tienen descuento activo
        public ActionResult Ofertas()
        {
            var ahora = DateTime.Now;
            var productosOferta = _db.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Campania)
                .Where(p => p.Activo && p.Stock > 0 && p.PrecioOferta.HasValue)
                .ToList()
                .Where(p => 
                    (p.CampaniaId != null && p.Campania != null && p.Campania.Activa &&
                     p.Campania.FechaInicio.HasValue && p.Campania.FechaFin.HasValue &&
                     p.Campania.FechaInicio <= ahora && p.Campania.FechaFin >= ahora) 
                    ||
                    ((p.CampaniaId == null || p.Campania == null || !p.Campania.Activa) && 
                     p.OfertaInicio.HasValue && p.OfertaFin.HasValue &&
                     p.OfertaInicio <= ahora && p.OfertaFin >= ahora)
                )
                .OrderBy(p => p.Nombre)
                .ToList();

            return View(productosOferta);
        }

        // ChildActionOnly: Solo se puede llamar internamente desde vistas (como el _Layout)
        [ChildActionOnly]
        public ActionResult MenuCategorias()
        {
            var categorias = _db.Categorias.Where(c => c.Activa).OrderBy(c => c.Nombre).ToList();
            return PartialView(categorias);
        }

        // GET: Tienda/Carrito
        // Muestaria la vista dedicada del carrito completo
        public ActionResult Carrito()
        {
            return View();
        }

        // GET: Tienda/Checkout
        // Muestaria el formulario formal para procesar el pago y captura de DTE
        public ActionResult Checkout()
        {
            return View();
        }

        // POST: Tienda/ValidarCarrito
        // Verifica qué productos del carrito siguen activos y con stock
        [HttpPost]
        public JsonResult ValidarCarrito(int[] ids)
        {
            if (ids == null || !ids.Any()) return Json(new int[0]);
            var activos = _db.Productos
                .Where(p => p.Activo && p.Stock > 0 && ids.Contains(p.ProductoId))
                .Select(p => p.ProductoId)
                .ToList();
            return Json(activos);
        }

        // POST: Tienda/Checkout
        // Recibe el carrito, tipo de identificación, tipo de documento fiscal, datos de Facturación, y redirige a Wompi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(
            string carritoJson,
            string checkoutMetodo, // "login", "registro", "invitado"
            string tipoDocumento,  // "Factura", "CCF"
            // Datos comunes
            string nombreReceptor,
            string emailReceptor,
            string telefonoReceptor,
            string direccionReceptor,
            // Datos Factura
            string dui,
            // Datos CCF
            string RazonSocial,
            string nit,
            string nrc,
            string giro,
            // Credenciales para registro
            string passwordRegistro,
            string usuarioRegistro,
            bool simularPago = false)
        {
            // 1. Validar entradas b�sicas
            if (string.IsNullOrWhiteSpace(carritoJson))
            {
                TempData["Error"] = "El carrito de compras esta� vacío.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(nombreReceptor) || string.IsNullOrWhiteSpace(emailReceptor))
            {
                TempData["Error"] = "El nombre y el correo electronico del receptor son obligatorios.";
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
                TempData["Error"] = "La estructura del carrito de compras es inv�lida.";
                return RedirectToAction("Index");
            }

            if (items == null || !items.Any())
            {
                TempData["Error"] = "El carrito de compras esta� vacío.";
                return RedirectToAction("Index");
            }

            // Iniciar Transacción de base de datos
            using (var dbContextTransaction = _db.Database.BeginTransaction())
            {
                try
                {
                    // 3. Resolver Cliente según la identificación elegida
                    Cliente cliente = null;

                    if (checkoutMetodo == "registro")
                    {
                        if (string.IsNullOrWhiteSpace(usuarioRegistro) || string.IsNullOrWhiteSpace(passwordRegistro))
                        {
                            TempData["Error"] = "Nombre de usuario y Contraseña son requeridos para registrarse.";
                            return RedirectToAction("Index");
                        }

                        // Verificar si el usuario ya existe
                        var existeUsuario = _db.Usuarios.Any(u => u.NombreUsuario.ToLower() == usuarioRegistro.ToLower() || u.Email.ToLower() == emailReceptor.ToLower());
                        if (existeUsuario)
                        {
                            TempData["Error"] = "El nombre de usuario o correo electronico ya esta�n registrados.";
                            return RedirectToAction("Index");
                        }

                        // Crear Cliente
                        cliente = new Cliente
                        {
                            Nombre = nombreReceptor,
                            Email = emailReceptor,
                            Telefono = telefonoReceptor,
                            Direccion = direccionReceptor,
                            FechaRegistro = DateTime.Now
                        };
                        _db.Clientes.Add(cliente);
                        _db.SaveChanges(); // Guardar para obtener ClienteId

                        // Crear Usuario asociado (Rol 1: Cliente)
                        // para este entorno académico simulamos la Contraseña (el script SQL usa BCrypt, aquí se puede usar Hash simple o persistencia directa)
                        // para total compatibilidad simulamos hashing seguro
                        var usuario = new Usuario
                        {
                            RolId = 2, // 2 = Rol Cliente por defecto en el sistema
                            ClienteId = cliente.ClienteId,
                            NombreUsuario = usuarioRegistro,
                            Email = emailReceptor,
                            PasswordHash = GenerarHashSha256(passwordRegistro),
                            Activo = true,
                            FechaCreacion = DateTime.Now
                        };
                        _db.Usuarios.Add(usuario);
                        _db.SaveChanges();
                    }
                    else if (checkoutMetodo == "login")
                    {
                        // Intentar buscar cliente existente por el email ingresado
                        cliente = _db.Clientes.FirstOrDefault(c => c.Email.ToLower() == emailReceptor.ToLower());
                        if (cliente == null)
                        {
                            // Si no existe, lo tratamos como invitado o nuevo cliente
                            cliente = new Cliente
                            {
                                Nombre = nombreReceptor,
                                Email = emailReceptor,
                                Telefono = telefonoReceptor,
                                Direccion = direccionReceptor,
                                FechaRegistro = DateTime.Now
                            };
                            _db.Clientes.Add(cliente);
                            _db.SaveChanges();
                        }
                    }
                    else // "invitado"
                    {
                        // Buscar si el cliente ya ha comprado antes para evitar duplicidad, o registrar uno nuevo
                        cliente = _db.Clientes.FirstOrDefault(c => c.Email.ToLower() == emailReceptor.ToLower());
                        if (cliente == null)
                        {
                            cliente = new Cliente
                            {
                                Nombre = nombreReceptor,
                                Email = emailReceptor,
                                Telefono = telefonoReceptor,
                                Direccion = direccionReceptor,
                                FechaRegistro = DateTime.Now
                            };
                            _db.Clientes.Add(cliente);
                            _db.SaveChanges();
                        }
                    }

                    // 4. Crear la Venta y validar inventario
                    var venta = new Venta
                    {
                        ClienteId = cliente.ClienteId,
                        FechaVenta = DateTime.Now,
                        estado = "Pendiente",
                        TipoDocumento = tipoDocumento,
                        Total = 0
                    };
                    _db.Ventas.Add(venta);
                    _db.SaveChanges(); // Obtener venta_id

                    decimal totalVenta = 0;

                    foreach (var item in items)
                    {
                        var producto = _db.Productos.Find(item.ProductoId);
                        if (producto == null)
                        {
                            throw new Exception($"El producto con ID {item.ProductoId} no existe.");
                        }

                        if (!producto.Activo)
                        {
                            throw new Exception($"El producto '{producto.Nombre}' ha sido deshabilitado y ya no esta disponible.");
                        }

                        if (producto.Stock < item.Cantidad)
                        {
                            throw new Exception($"Stock insuficiente para '{producto.Nombre}'. Disponible: {producto.Stock}.");
                        }

                        // Verificar si el producto está en oferta en este momento
                        var ahora = DateTime.Now;
                        bool isOffer = producto.PrecioOferta.HasValue && producto.OfertaInicio.HasValue && producto.OfertaFin.HasValue && producto.OfertaInicio.Value <= ahora && producto.OfertaFin.Value >= ahora;
                        decimal precioActual = isOffer ? producto.PrecioOferta.Value : producto.Precio;

                        var detalle = new VentaDetalle
                        {
                            VentaId = venta.VentaId,
                            ProductoId = producto.ProductoId,
                            Cantidad = item.Cantidad,
                            PrecioUnitario = precioActual
                        };
                        _db.VentaDetalles.Add(detalle);
                        
                        totalVenta += item.Cantidad * precioActual;
                    }

                    venta.Total = totalVenta;
                    _db.SaveChanges();

                    // 5. Crear Datos Fiscales de la Transacción
                    var datosFiscal = new DatosFiscal
                    {
                        VentaId = venta.VentaId,
                        TipoDocumento = tipoDocumento,
                        NombreReceptor = nombreReceptor,
                        EmailReceptor = emailReceptor,
                        TelefonoReceptor = telefonoReceptor,
                        DireccionReceptor = direccionReceptor
                    };

                    if (tipoDocumento == "CCF")
                    {
                        datosFiscal.RazonSocial = RazonSocial;
                        datosFiscal.Nit = nit;
                        datosFiscal.Nrc = nrc;
                        datosFiscal.Giro = giro;

                        // Desglosar IVA (13%)
                        datosFiscal.TotalConIva = totalVenta;
                        datosFiscal.SubtotalSinIva = Math.Round(totalVenta / 1.13m, 2);
                        datosFiscal.Iva = totalVenta - datosFiscal.SubtotalSinIva;
                    }
                    else
                    {
                        datosFiscal.Dui = dui;
                        // Consumidor final tiene IVA incluido
                        datosFiscal.TotalConIva = totalVenta;
                        datosFiscal.SubtotalSinIva = totalVenta;
                        datosFiscal.Iva = 0;
                    }

                    _db.DatosFiscales.Add(datosFiscal);
                    _db.SaveChanges();

                    // Confirmar cambios iniciales en la base de datos
                    dbContextTransaction.Commit();

                    // 6. Generar Enlace Wompi o Simular
                    if (simularPago)
                    {
                        // En modo simulación, redirigimos directamente a la confirmación asumiendo éxito
                        return RedirectToAction("Confirmacion", "Tienda", new { id = venta.VentaId, esAprobada = true, idTransaccion = "SIMULADO-" + Guid.NewGuid().ToString().Substring(0, 8) });
                    }

                    string urlRetorno = Url.Action("Confirmacion", "Tienda",
                        new { id = venta.VentaId }, Request.Url.Scheme);

                    var resp = await _wompi.CrearEnlacePagoAsync(
                        identificadorComercio: $"WOMPISHOP-{venta.VentaId}",
                        monto: venta.Total,
                        nombreProducto: $"Orden #{venta.VentaId} - Wompi Shop",
                        urlRedirect: urlRetorno
                    );

                    // Guardar datos del enlace de pago en la Venta de forma aislada
                    using (var dbGuardarEnlace = new VentasDbContext())
                    {
                        var vUpdate = dbGuardarEnlace.Ventas.Find(venta.VentaId);
                        if (vUpdate != null)
                        {
                            vUpdate.WompiIdEnlace = resp.IdEnlace;
                            vUpdate.WompiUrlEnlace = resp.UrlEnlace;
                            vUpdate.WompiUrlQr = resp.UrlQrCodeEnlace;
                            dbGuardarEnlace.SaveChanges();
                        }
                    }

                    // 7. Redirigir a la pasarela de Wompi
                    return Redirect(resp.UrlEnlace);
                }
                catch (Exception ex)
                {
                    if (dbContextTransaction.UnderlyingTransaction.Connection != null)
                    {
                        dbContextTransaction.Rollback();
                    }
                    string innerMsg = ex.InnerException != null ? (ex.InnerException.InnerException != null ? ex.InnerException.InnerException.Message : ex.InnerException.Message) : "";
                    TempData["Error"] = "Error al procesar el checkout: " + ex.Message + (string.IsNullOrEmpty(innerMsg) ? "" : " | Inner: " + innerMsg);
                    return RedirectToAction("Index");
                }
            }
        }

        // GET: Tienda/Confirmacion/5
        // Wompi redirige de vuelta a esta acción trias completar o cancelar el pago
        public ActionResult Confirmacion(int id, bool? esAprobada, string idTransaccion)
        {
            var venta = _db.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles.Select(d => d.Producto))
                .Include(v => v.DatosFiscales)
                .Include(v => v.FacturasElectronicas)
                .FirstOrDefault(v => v.VentaId == id);

            if (venta == null) return HttpNotFound();

            // Si viene el estado del pago desde Wompi
            if (esAprobada.HasValue && !string.IsNullOrEmpty(idTransaccion) && venta.estado == "Pendiente")
            {
                using (var dbTx = _db.Database.BeginTransaction())
                {
                    try
                    {
                        venta.WompiIdTransaccion = idTransaccion;
                        venta.WompiEsAprobada = esAprobada.Value;

                        if (esAprobada.Value)
                        {
                            venta.estado = "Pagada";

                            // 1. Descontar stock físicamente en la base de datos
                            foreach (var detalle in venta.Detalles)
                            {
                                var prod = _db.Productos.Find(detalle.ProductoId);
                                if (prod != null)
                                {
                                    if (prod.Stock < detalle.Cantidad)
                                    {
                                        throw new Exception($"Stock insuficiente para descontar: '{prod.Nombre}'.");
                                    }
                                    prod.Stock -= detalle.Cantidad;
                                }
                            }

                            var datosFiscal = venta.DatosFiscales.FirstOrDefault();

                            // 2. Generar Factura Electrónica (DTE) Simulado
                            if (!venta.FacturasElectronicas.Any())
                            {
                                // Crear estructura JSON DTE
                                var dteData = new
                                {
                                    documento = venta.TipoDocumento,
                                    emisor = new
                                    {
                                        nit = "0614-250592-101-5",
                                        nrc = "25684-2",
                                        nombre = "Wompi Shop S.A. de C.V.",
                                        direccion = "San Salvador, El Salvador"
                                    },
                                    receptor = new
                                    {
                                        nombre = datosFiscal?.NombreReceptor,
                                        email = datosFiscal?.EmailReceptor,
                                        dui = datosFiscal?.Dui,
                                        RazonSocial = datosFiscal?.RazonSocial,
                                        nit = datosFiscal?.Nit,
                                        nrc = datosFiscal?.Nrc
                                    },
                                    Transaccion = new
                                    {
                                        ventaId = venta.VentaId,
                                        total = venta.Total,
                                        iva = datosFiscal?.Iva,
                                        subtotal = datosFiscal?.SubtotalSinIva,
                                        wompiTransaccionId = idTransaccion
                                    },
                                    items = venta.Detalles.Select(d => new
                                    {
                                        producto = d.Producto.Nombre,
                                        cantidad = d.Cantidad,
                                        precio = d.PrecioUnitario,
                                        subtotal = d.Cantidad * d.PrecioUnitario
                                    }).ToList(),
                                    fecha = DateTime.Now
                                };

                                string jsonDte = JsonConvert.SerializeObject(dteData, Formatting.Indented);
                                string codGeneracion = Guid.NewGuid().ToString().ToUpper();
                                string numControl = $"DTE-31-0001-{venta.VentaId:D8}";

                                // Generar firma digital Hash SHA-256
                                string firmaHash = GenerarHashSha256(jsonDte + codGeneracion);

                                var FacturaElectronica = new FacturaElectronica
                                {
                                    VentaId = venta.VentaId,
                                    CodGeneracion = codGeneracion,
                                    NumControl = numControl,
                                    TipoDocumento = venta.TipoDocumento,
                                    FechaEmision = DateTime.Now,
                                    JsonDte = jsonDte,
                                    FirmaHash = firmaHash,
                                    SelloRecepcion = $"SELLO-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}"
                                };

                                _db.FacturasElectronicas.Add(FacturaElectronica);
                                venta.FacturasElectronicas.Add(FacturaElectronica);
                            }
                        }
                        else
                        {
                            venta.estado = "Cancelada";
                        }

                        _db.SaveChanges();
                        dbTx.Commit();

                        // 3. Generar PDF y enviar correo en segundo plano si fue exitosa
                        if (venta.estado == "Pagada")
                        {
                            var dFiscal = venta.DatosFiscales.FirstOrDefault();
                            if (dFiscal != null && !string.IsNullOrEmpty(dFiscal.EmailReceptor))
                            {
                                var rptPath = Server.MapPath("~/Rpts/Factura.rpt");
                                var ventaId = venta.VentaId;
                                var email = dFiscal.EmailReceptor;
                                var nombre = dFiscal.NombreReceptor;
                                
                                try {
                                    System.IO.File.WriteAllText(@"C:\CorreosPrueba\debug.txt", $"Entrando a generar correo. Venta: {ventaId}, Email: {email}");
                                } catch (Exception debugEx) {
                                    System.Diagnostics.Debug.WriteLine(debugEx.Message);
                                }

                                System.Web.Hosting.HostingEnvironment.QueueBackgroundWorkItem(async ct => {
                                    try {
                                        var emailSvc = new wompi.Services.EmailService();
                                        System.IO.Stream pdfStream = null;
                                        try {
                                            using (var facturaCtrl = new wompi.Controllers.FacturaController())
                                            {
                                                pdfStream = facturaCtrl.GenerarPdfEnMemoria(ventaId, rptPath);
                                            }
                                        } catch (Exception exCr) {
                                            System.IO.File.WriteAllText(@"C:\CorreosPrueba\error_crystal.txt", "Error Crystal Reports: " + exCr.ToString());
                                        }
                                        
                                        await emailSvc.EnviarFacturaAsync(email, nombre, ventaId, pdfStream);
                                    } catch(Exception e) {
                                        System.IO.File.WriteAllText(@"C:\CorreosPrueba\error_email.txt", "Error Email: " + e.ToString());
                                    }
                                });
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        dbTx.Rollback();
                        TempData["Error"] = "Error al confirmar la Transacción fiscal: " + ex.Message;
                    }
                }
            }

            return View(venta);
        }


        private string GenerarHashSha256(string texto)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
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

    public class CarritoItemDto
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}







