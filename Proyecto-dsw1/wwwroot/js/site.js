
document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // CONFIGURACIÓN
    // ==========================================

    const usuario = document.body.dataset.usuario;
    const claveCarrito = `protecciontotal_carrito_${usuario || "invitado"}`;

    const contador = document.getElementById("contadorCarrito");
    const contenido = document.getElementById("contenidoCarrito");
    const total = document.getElementById("totalCarrito");
    const notificacion = document.getElementById("tiendaNotificacion");

    let carrito = [];
    let temporizador;

    if (usuario) {
        try {
            const datos = JSON.parse(
                localStorage.getItem(claveCarrito) || "[]"
            );

            carrito = Array.isArray(datos) ? datos : [];
        } catch {
            carrito = [];
        }
    }

    // ==========================================
    // FORMATO DE MONEDA
    // ==========================================

    function moneda(valor) {
        return "S/ " + Number(valor).toFixed(2);
    }

    // ==========================================
    // NOTIFICACIONES
    // ==========================================

    function mostrarNotificacion(mensaje, tipo = "exito") {

        if (!notificacion) return;

        clearTimeout(temporizador);

        notificacion.textContent = mensaje;
        notificacion.className =
            "tienda-notificacion visible " + tipo;

        temporizador = setTimeout(() => {
            notificacion.classList.remove("visible");
        }, 3000);
    }

    // ==========================================
    // GUARDAR CARRITO
    // ==========================================

    function guardarCarrito() {

        if (usuario) {
            try {
                localStorage.setItem(
                    claveCarrito,
                    JSON.stringify(carrito)
                );
            } catch {
                mostrarNotificacion(
                    "No se pudo guardar el carrito.",
                    "error"
                );
            }
        }

        renderizarCarrito();
        document.dispatchEvent(new Event("carritoActualizado"));
    }

    // ==========================================
    // CREAR ELEMENTOS
    // ==========================================

    function crearElemento(etiqueta, clase, texto) {

        const elemento = document.createElement(etiqueta);

        if (clase) elemento.className = clase;

        if (texto !== undefined) {
            elemento.textContent = texto;
        }

        return elemento;
    }

    // ==========================================
    // MOSTRAR CARRITO
    // ==========================================

    function renderizarCarrito() {

        const cantidad = carrito.reduce(
            (suma, p) => suma + p.cantidad, 0
        );

        const subtotal = carrito.reduce(
            (suma, p) => suma + p.precio * p.cantidad, 0
        );

        if (contador) contador.textContent = cantidad;
        if (total) total.textContent = moneda(subtotal);

        const acciones = document.getElementById("accionesCarrito");
        const explorar = document.getElementById("explorarCarrito");
        if (acciones) acciones.style.display = carrito.length ? "" : "none";
        if (explorar) explorar.style.display = carrito.length ? "none" : "block";
        if (!contenido) return;

        contenido.replaceChildren();

        if (carrito.length === 0) {

            const vacio = crearElemento(
                "div", "carrito-vacio"
            );

            vacio.append(
                crearElemento("div", "carrito-vacio-icono", "🛒"),
                crearElemento("h5", "", "Tu carrito está vacío"),
                crearElemento(
                    "p", "",
                    "Explora nuestro catálogo y agrega tus productos favoritos."
                )
            );

            contenido.append(vacio);
            return;
        }

        carrito.forEach(producto => {

            const tarjeta = crearElemento(
                "div", "carrito-producto"
            );

            const imagen = crearElemento(
                "img", "carrito-imagen"
            );

            imagen.src = producto.imagen ||
                "/images/sin-imagen.svg";

            imagen.alt = producto.nombre;

            imagen.addEventListener("error", function () {
                this.src = "/images/sin-imagen.svg";
            }, { once: true });

            const informacion = crearElemento(
                "div", "carrito-informacion"
            );

            const nombre = crearElemento(
                "h6", "", producto.nombre
            );

            const precio = crearElemento(
                "strong", "carrito-precio",
                moneda(producto.precio)
            );

            const controles = crearElemento(
                "div", "carrito-controles"
            );

            const menos = crearElemento(
                "button", "carrito-cantidad-btn", "−"
            );

            menos.type = "button";
            menos.setAttribute("aria-label", "Disminuir cantidad");

            menos.addEventListener("click", () => {
                cambiarCantidad(producto.id, -1);
            });

            const unidades = crearElemento(
                "span", "carrito-unidades",
                producto.cantidad
            );

            const mas = crearElemento(
                "button", "carrito-cantidad-btn", "+"
            );

            mas.type = "button";
            mas.setAttribute("aria-label", "Aumentar cantidad");

            mas.addEventListener("click", () => {
                cambiarCantidad(producto.id, 1);
            });

            const eliminar = crearElemento(
                "button", "carrito-eliminar", "Eliminar"
            );

            eliminar.type = "button";

            eliminar.addEventListener("click", () => {
                eliminarProducto(producto.id);
            });

            controles.append(menos, unidades, mas);

            informacion.append(
                nombre,
                precio,
                controles,
                eliminar
            );

            tarjeta.append(imagen, informacion);

            contenido.append(tarjeta);
        });
    }

    // ==========================================
    // AGREGAR PRODUCTOS
    // ==========================================

    document.querySelectorAll(".agregar-carrito")
        .forEach(boton => {

            boton.addEventListener("click", function () {

                if (!usuario) return;

                const tarjeta = this.closest(".tienda-producto");

                // Solo productos convencionales del catálogo.
                if (!tarjeta ||
                    tarjeta.dataset.compraPermitida !== "true") {

                    mostrarNotificacion(
                        "Este artículo no está disponible para el carrito.",
                        "error"
                    );

                    return;
                }

                const id = Number(this.dataset.id);
                const nombre = this.dataset.nombre;
                const precio = Number(this.dataset.precio);
                const stock = Number(this.dataset.stock);

                const imagen = tarjeta.querySelector("img")
                    ?.getAttribute("src");

                if (!Number.isInteger(id) || id <= 0 ||
                    !Number.isFinite(precio) || precio <= 0 ||
                    !Number.isInteger(stock) || stock <= 0) {

                    mostrarNotificacion(
                        "Producto no disponible.",
                        "error"
                    );

                    return;
                }

                const existente = carrito.find(
                    p => p.id === id
                );

                if (existente) {

                    existente.stock = stock;
                    existente.precio = precio;

                    if (existente.cantidad >= stock) {

                        mostrarNotificacion(
                            "Alcanzaste el stock disponible.",
                            "error"
                        );

                        return;
                    }

                    existente.cantidad++;

                } else {

                    carrito.push({
                        id,
                        nombre,
                        precio,
                        stock,
                        imagen,
                        cantidad: 1
                    });
                }

                guardarCarrito();

                mostrarNotificacion(
                    "✓ " + nombre + " agregado al carrito."
                );

                this.classList.add("producto-agregado");

                setTimeout(() => {
                    this.classList.remove("producto-agregado");
                }, 500);
            });
        });

    // ==========================================
    // CAMBIAR CANTIDAD
    // ==========================================

    function cambiarCantidad(id, cambio) {

        const producto = carrito.find(p => p.id === id);

        if (!producto) return;

        const nuevaCantidad = producto.cantidad + cambio;

        if (nuevaCantidad > producto.stock) {

            mostrarNotificacion(
                "No hay más unidades disponibles.",
                "error"
            );

            return;
        }

        if (nuevaCantidad <= 0) {
            eliminarProducto(id);
            return;
        }

        producto.cantidad = nuevaCantidad;

        guardarCarrito();
    }

    // ==========================================
    // ELIMINAR PRODUCTO
    // ==========================================

    function eliminarProducto(id) {

        carrito = carrito.filter(p => p.id !== id);

        guardarCarrito();

        mostrarNotificacion("Producto eliminado.");
    }

    // ==========================================
    // VACIAR CARRITO
    // ==========================================

    document.getElementById("vaciarCarrito")
        ?.addEventListener("click", function () {

            if (carrito.length === 0) return;

            if (confirm("¿Deseas vaciar tu carrito?")) {

                carrito = [];

                guardarCarrito();

                mostrarNotificacion("Carrito vaciado.");
            }
        });

    // ==========================================
    // FILTROS DEL CATÁLOGO
    // ==========================================

    const buscador = document.getElementById("buscarProducto");
    const filtro = document.getElementById("filtroCategoria");
    const productos = document.querySelectorAll(".tienda-producto");

    function normalizar(texto) {
        return String(texto || "")
            .toLowerCase()
            .normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "");
    }

    function filtrarProductos() {

        const texto = normalizar(buscador?.value);
        const categoria = filtro?.value || "todos";

        let encontrados = 0;

        productos.forEach(producto => {

            const nombre = normalizar(producto.dataset.nombre);
            const sku = normalizar(producto.dataset.sku);

            const coincideTexto =
                nombre.includes(texto) ||
                sku.includes(texto);

            const coincideCategoria =
                categoria === "todos" ||
                producto.dataset.categoria === categoria;

            const visible =
                coincideTexto && coincideCategoria;

            producto.hidden = !visible;
            producto.style.display = visible ? "" : "none";

            if (visible) encontrados++;
        });

        const resultado = document.getElementById(
            "cantidadResultados"
        );

        if (resultado) {
            resultado.textContent =
                encontrados + " productos encontrados";
        }

        const vacio = document.getElementById("sinResultados");

        if (vacio) vacio.hidden = encontrados !== 0;
    }

    buscador?.addEventListener("input", filtrarProductos);
    filtro?.addEventListener("change", filtrarProductos);

    document.querySelectorAll("[data-filtro]")
        .forEach(boton => {

            boton.addEventListener("click", function () {

                if (filtro) filtro.value = this.dataset.filtro;

                if (buscador) buscador.value = "";

                filtrarProductos();

                document.getElementById("catalogo")
                    ?.scrollIntoView({ behavior: "smooth" });
            });
        });

    document.getElementById("limpiarFiltros")
        ?.addEventListener("click", function () {

            if (buscador) buscador.value = "";
            if (filtro) filtro.value = "todos";

            filtrarProductos();
        });

    // ==========================================
    // IMÁGENES NO DISPONIBLES
    // ==========================================

    document.querySelectorAll(".imagen-catalogo")
        .forEach(imagen => {

            function reemplazar() {
                imagen.src = "/images/sin-imagen.svg";
            }

            imagen.addEventListener(
                "error", reemplazar, { once: true }
            );

            if (imagen.complete && imagen.naturalWidth === 0) {
                reemplazar();
            }
        });

    // ==========================================
    // ANIMACIONES AL DESPLAZARSE
    // ==========================================

    const elementos = document.querySelectorAll(".revelar");

    if ("IntersectionObserver" in window) {

        const observador = new IntersectionObserver(
            entradas => {

                entradas.forEach(entrada => {

                    if (entrada.isIntersecting) {

                        entrada.target.classList.add("visible");

                        observador.unobserve(entrada.target);
                    }
                });
            },
            { threshold: 0.08 }
        );

        elementos.forEach(elemento => {
            observador.observe(elemento);
        });

    } else {

        elementos.forEach(elemento => {
            elemento.classList.add("visible");
        });
    }

    // ==========================================
    // INICIALIZAR
    // ==========================================

    document.addEventListener("pedidoConfirmado", () => {
        carrito = [];
        renderizarCarrito();
    });
    document.getElementById("explorarCarrito")?.addEventListener("click", () => {
        const panel = document.getElementById("panelCarrito");
        if (panel && window.bootstrap) bootstrap.Offcanvas.getInstance(panel)?.hide();
    });
    renderizarCarrito();

});
