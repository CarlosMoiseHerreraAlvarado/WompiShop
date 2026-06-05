        // =============================================
        // estado del Carrito en el Cliente (AJAX / Memoria)
        // =============================================
        var cart = {};

        // Cargar el carrito desde localStorage al iniciar
        try {
            var storedCart = localStorage.getItem('wompishop_cart');
            if (storedCart) {
                cart = JSON.parse(storedCart);
                var isCorrupt = false;
                for (var key in cart) {
                    if (isNaN(cart[key].cantidad) || cart[key].cantidad === null || cart[key].precio === null || cart[key].precio === undefined) {
                        isCorrupt = true;
                    }
                }
                if (isCorrupt) {
                    cart = {};
                    localStorage.removeItem('wompishop_cart');
                }
            }
        } catch (e) {
            console.error("Error al cargar el carrito de localStorage:", e);
        }

        // Renderizar el carrito en la primeria carga
        $(document).ready(function() {
            renderCart();
            actualizarestadoBotones();
        });

        function addToCart(btn) {
            var id     = parseInt(btn.dataset.id);
            var nombre = btn.dataset.nombre;
            var precio = parseFloat(btn.dataset.precio);
            var stock  = parseInt(btn.dataset.stock);

            if (!cart[id]) {
                cart[id] = { id: id, nombre: nombre, precio: precio, cantidad: 0, stock: stock };
            }
            
            if (cart[id].cantidad < stock) {
                cart[id].cantidad++;
                saveCart();
                renderCart();
                
                // Mostrar notificacion (Toast) al usuario
                if (typeof showToast === 'function') {
                    showToast("Agregaste '" + nombre + "' a tu bolsa");
                }

                // Micro-animacion visual al boton
                $(btn).addClass('added').html('<span class="glyphicon glyphicon-ok"></span> Agregado (' + cart[id].cantidad + ')');
                setTimeout(function() {
                    $(btn).removeClass('added').html('<span class="glyphicon glyphicon-shopping-cart"></span> Agregar al Carrito');
                }, 1200);
            } else {
                if (typeof showToast === 'function') showToast("Cantidad seleccionada superia el stock disponible (" + stock + " unidades).");
            }
        }

        function changeQty(id, delta) {
            if (!cart[id]) return;
            var nombre = cart[id].nombre;
            cart[id].cantidad += delta;
            
            if (cart[id].cantidad <= 0) {
                delete cart[id];
                if (typeof showToast === 'function') {
                    showToast("Eliminaste " + nombre + " de tu bolsa");
                }
            } else if (cart[id].cantidad > cart[id].stock) {
                cart[id].cantidad = cart[id].stock;
                if (typeof showToast === 'function') {
                    showToast("Stock maximo alcanzado para este producto");
                }
            } else if (delta < 0) {
                if (typeof showToast === 'function') {
                    showToast("Redujiste la cantidad de " + nombre);
                }
            } else if (delta > 0) {
                if (typeof showToast === 'function') {
                    showToast("Agregaste otra unidad de " + nombre);
                }
            }
            
            saveCart();
            renderCart();
            actualizarestadoBotones();
        }

        function saveCart() {
            localStorage.setItem('wompishop_cart', JSON.stringify(cart));
        }

        function actualizarestadoBotones() {
            // Sincronizar texto de unidades si el usuario modifica cantidades en el panel
            $('.btn-add-cart').each(function() {
                var id = parseInt($(this).data('id'));
                if (cart[id]) {
                    $(this).addClass('added').html('<span class="glyphicon glyphicon-ok"></span> Bolsa (' + cart[id].cantidad + ')');
                } else {
                    $(this).removeClass('added').html('<span class="glyphicon glyphicon-shopping-cart"></span> Agregar al Carrito');
                }
            });
        }

        function renderCart() {
            var ids = Object.keys(cart);
            var items = document.getElementById('cartItems');
            var footer = document.getElementById('cartFooter');
            var badge = document.getElementById('cartCount');
            var total = 0;
            var totalUnits = 0;

            if (!ids.length) {
                if (items) {
                    items.innerHTML = '<div class="cart-empty" id="cartEmpty">' +
                        '<span class="glyphicon glyphicon-shopping-cart" style="font-size:40px; opacity:0.15; display:block; margin-bottom:12px; color:var(--color-primary);"></span>' +
                        'Tu bolsa de compras esta vacia' +
                        '</div>';
                }
                if (footer) footer.style.display = 'none';
                if (badge) badge.textContent = '0';
                return;
            }

            var html = '';
            ids.forEach(function(id) {
                var it = cart[id];
                var sub = it.precio * it.cantidad;
                total += sub;
                totalUnits += it.cantidad;
                
                html += '<div class="cart-item">' +
                    '<div class="cart-item-info">' +
                        '<div class="cart-item-name" title="' + it.nombre + '">' + it.nombre + '</div>' +
                        '<div class="cart-item-sub">$' + it.precio.toFixed(2) + ' c/u - $' + sub.toFixed(2) + '</div>' +
                    '</div>' +
                    '<div class="qty-ctrl">' +
                        '<button class="qty-btn" onclick="changeQty(' + id + ',-1)">-</button>' +
                        '<span class="qty-num">' + it.cantidad + '</span>' +
                        '<button class="qty-btn" onclick="changeQty(' + id + ',1)">+</button>' +
                    '</div>' +
                '</div>';
            });

            if (items) items.innerHTML = html;
            if (footer) footer.style.display = 'block';
            var cartTotalEl = document.getElementById('cartTotal');
            if (cartTotalEl) cartTotalEl.textContent = '$' + total.toFixed(2);
            var modalTotalEl = document.getElementById('modalTotal');
            if (modalTotalEl) modalTotalEl.textContent = '$' + total.toFixed(2);
            if (badge) badge.textContent = totalUnits;

            // Update Global Cart (Navbar)
            var globalItems = document.getElementById('globalCartItems');
            var globalTotal = document.getElementById('globalCartTotal');
            var globalBadge = document.getElementById('globalCartCount');
            if (globalItems) globalItems.innerHTML = html;
            if (globalTotal) globalTotal.textContent = '$' + total.toFixed(2);
            if (globalBadge) globalBadge.textContent = totalUnits;
        }

        // =============================================
        // Controladores de Pestanañas (3 Caminos de Identificación)
        // =============================================
        var activeTab = window.wompiActiveTab || "invitado"; // "invitado", "login", "registro", "registrado"

        function selectTab(tab) {
            activeTab = tab;
            $('#hCheckoutMetodo').val(tab);
            
            // Remover clase activa de todas las Pestanañas
            $('.checkout-tab').removeClass('active');
            
            if (tab === 'invitado') {
                $('#tabInvitadoBtn').addClass('active');
                $('#secLogin').hide();
                $('#secRegistro').hide();
                $('#secFormComun').show();
            } 
            else if (tab === 'login') {
                $('#tabLoginBtn').addClass('active');
                $('#secLogin').show();
                $('#secRegistro').hide();
                // Ocultar campos comunes hasta que valide credenciales eexitosamente
                $('#secFormComun').hide();
            } 
            else if (tab === 'registro') {
                $('#tabRegistroBtn').addClass('active');
                $('#secLogin').hide();
                $('#secRegistro').show();
                $('#secFormComun').show();
            }
        }

        // Simulación AJAX de Autenticación de Usuario (Explicación de Rubrica AJAX)
        function simulariautenticacionAJAX() {
            var usuario = $('#loginUsuario').val().trim();
            var password = $('#loginPassword').val().trim();

            if (!usuario || !password) {
                showToast("Por favor ingrese su usuario y clave.");
                return;
            }

            // Simulación AJAX académica
            // En producción realizaría un $.post("/Usuario/ValidarCredenciales", { user: usuario, pass: password })
            // simulamos carga con un sutil setTimeout
            $('#btnConfirmPay').prop('disabled', true);
            
            setTimeout(function() {
                if (usuario.toLowerCase() === "superiadmin" || usuario.toLowerCase() === "admin@@wompishop.sv") {
                    showToast("Las credenciales pertenecen a una cuenta de administrador. Por favor inicie sesion desde la ruta autorizada de administriacion (/Admin/Login).");
                    $('#btnConfirmPay').prop('disabled', false);
                    return;
                }

                // Simular cliente registrado existente eexitosamente
                showToast("�Credenciales validadas con éexito! Cargando datos de perfil registrados.");
                
                // Carga din�mica de datos simulados en la UI
                $('#txtNombre').val("Juan Perez");
                $('#txtEmail').val(usuario.includes('@@') ? usuario : "juan@@email.com");
                $('#txtTelefono').val("7777-1111");
                $('#txtDireccion').val("Col. Escalon, San Salvador, El Salvador");
                
                // mostrar campos validados de Facturación
                $('#secFormComun').slideDown();
                $('#btnConfirmPay').prop('disabled', false);
            }, 800);
        }

        // =============================================
        // Controladores de Tipo de Comprobante (Factura / CCF)
        // =============================================
        var docSeleccionado = "Factura";

        function toggleDocumentFields(tipo) {
            docSeleccionado = tipo;
            $('#hTipoDocumento').val(tipo);
            
            if (tipo === "Factura") {
                $('#fiscalFactura').slideDown(200);
                $('#fiscalCcf').slideUp(200);
                $('#fiscalDeduccionMsg').text("Los Impuestos (IVA 13%) se encuentran incluidos en el valor total de cada producto.");
            } else {
                $('#fiscalFactura').slideUp(200);
                $('#fiscalCcf').slideDown(200);
                $('#fiscalDeduccionMsg').html("<strong>Crédito Fiscal:</strong> Desglose del 13% de IVA reflejado en la declariación de la empresa.");
            }
        }

        // =============================================
        // Validación Final del Formulario y Envío POST
        // =============================================
        document.getElementById('btnConfirmPay').addEventListener('click', function () {
            // Validaciones específicas del método de identificación
            if (activeTab === 'login') {
                var loginEmail = $('#txtEmail').val().trim();
                if (!loginEmail) {
                    showToast("Debe validar sus credenciales de inicio de sesion primero.");
                    return;
                }
            }
            
            var nombre = $('#txtNombre').val().trim();
            var email = $('#txtEmail').val().trim();
            var tel = $('#txtTelefono').val().trim();
            var dir = $('#txtDireccion').val().trim();

            if (!nombre || !email) {
                showToast('Por favor complete su nombre y correo electronico.');
                return;
            }

            if (activeTab === 'registro') {
                var uReg = $('#txtUsuarioReg').val().trim();
                var pReg = $('#txtPasswordReg').val().trim();
                if (!uReg || pReg.length < 6) {
                    showToast("Paria registrarse debe ingresar un nombre de usuario y una clave de al menos 6 cariacteres.");
                    return;
                }
                $('#hUsuarioRegistro').val(uReg);
                $('#hPasswordRegistro').val(pReg);
            }

            // Validaciones específicas de Facturación DTE
            if (docSeleccionado === 'CCF') {
                var riazon = $('#txtRazonSocial').val().trim();
                var nit = $('#txtNit').val().trim();
                var nrc = $('#txtNrc').val().trim();
                var giro = $('#txtGiro').val().trim();

                if (!riazon || !nit || !nrc || !giro) {
                    showToast("Todos los campos de Crédito Fiscal (*) son requeridos.");
                    return;
                }

                $('#hRazonSocial').val(riazon);
                $('#hNit').val(nit);
                $('#hNrc').val(nrc);
                $('#hGiro').val(giro);
            } else {
                var dui = $('#txtDui').val().trim();
                $('#hDui').val(dui);
            }

            // Cargar carrito a input oculto
            var items = Object.values(cart).map(function(it) {
                return { ProductoId: it.id, Cantidad: it.cantidad };
            });

            // Llenar campos comunes
            $('#hCarrito').val(JSON.stringify(items));
            $('#hNombreReceptor').val(nombre);
            $('#hEmailReceptor').val(email);
            $('#hTelefonoReceptor').val(tel);
            $('#hDireccionReceptor').val(dir);

            // vaciar carrito en local (se asume que el post nos saca)
            localStorage.removeItem('wompishop_cart');

            // Enviar formulario
            document.getElementById('frmCheckout').submit();
        });
