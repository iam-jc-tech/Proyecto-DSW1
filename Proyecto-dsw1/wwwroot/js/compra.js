document.addEventListener("DOMContentLoaded", function () {
    const usuario = document.body.dataset.usuario;
    const claveCarrito = `protecciontotal_carrito_${usuario || "invitado"}`;
    const form = document.getElementById("formCompra");
    const resumen = document.getElementById("resumenCompra");
    const importe = document.getElementById("importeCompra");
    const mensaje = document.getElementById("mensajeCompra");
    const boton = document.getElementById("confirmarCompra");
    const catalogo = document.body.dataset.catalogo || "/Home/Index#catalogo";
    if (!form || !resumen || !importe || !mensaje || !boton) return;
    let carrito = [];
    let procesando = false;
    let confirmado = false;
    function leerCarrito() {
        try {
            const datos = JSON.parse(localStorage.getItem(claveCarrito) || "[]");
            return Array.isArray(datos) ? datos : [];
        } catch { return []; }
    }
    function moneda(valor) { return "S/ " + Number(valor).toFixed(2); }
    function mostrarResumen() {
        if (confirmado || procesando) return;
        carrito = leerCarrito();
        if (!carrito.length) {
            boton.disabled = true;
            window.location.replace(catalogo);
            return;
        }
        resumen.replaceChildren();
        let total = 0;
        carrito.forEach(producto => {
            const subtotal = Number(producto.precio) * Number(producto.cantidad);
            total += subtotal;
            const fila = document.createElement("div");
            fila.className = "d-flex justify-content-between py-3 border-bottom";
            const nombre = document.createElement("span");
            nombre.textContent = producto.nombre + " × " + producto.cantidad;
            const precio = document.createElement("strong");
            precio.textContent = moneda(subtotal);
            fila.append(nombre, precio);
            resumen.append(fila);
        });
        importe.textContent = moneda(total);
        boton.disabled = false;
    }
    mostrarResumen();
    document.addEventListener("carritoActualizado", mostrarResumen);
    window.addEventListener("pageshow", mostrarResumen);
    window.addEventListener("storage", e => {
        if (e.key === claveCarrito || e.key === null) mostrarResumen();
    });
    form.addEventListener("submit", async function (e) {
        e.preventDefault();
        if (procesando || confirmado) return;
        mostrarResumen();
        if (!carrito.length || !form.reportValidity()) return;
        procesando = true;
        boton.disabled = true;
        boton.textContent = "Procesando pedido...";
        mensaje.textContent = "";
        const datos = new FormData(form);
        const solicitud = {
            direccion: datos.get("direccion"),
            ciudad: datos.get("ciudad"),
            referencia: datos.get("referencia") || "",
            telefono: datos.get("telefono"),
            metodoPago: datos.get("metodoPago"),
            aceptaTerminos: form.elements.aceptaTerminos.checked,
            productos: carrito.map(p => ({ id: Number(p.id), cantidad: Number(p.cantidad) }))
        };
        try {
            const respuesta = await fetch(form.action, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": datos.get("__RequestVerificationToken")
                },
                body: JSON.stringify(solicitud)
            });
            const resultado = await respuesta.json();
            if (!respuesta.ok) throw new Error(resultado.mensaje || "No se pudo registrar el pedido.");
            confirmado = true;
            try { localStorage.removeItem(claveCarrito); } catch { }
            carrito = [];
            document.dispatchEvent(new Event("pedidoConfirmado"));
            document.getElementById("pedidoNumero").textContent = resultado.numeroPedido;
            document.getElementById("pedidoMetodo").textContent = resultado.metodoPago;
            document.getElementById("pedidoTotal").textContent = moneda(resultado.total);
            document.getElementById("procesoCompra").hidden = true;
            document.getElementById("compraExitosa").hidden = false;
            window.scrollTo({ top: 0, behavior: "smooth" });
        } catch (error) {
            mensaje.style.color = "#dc2626";
            mensaje.textContent = confirmado ? "Pedido registrado. Regresa al catálogo." : error.message;
        } finally {
            procesando = false;
            boton.disabled = confirmado;
            boton.textContent = confirmado ? "Pedido confirmado" : "Confirmar pedido";
            if (!confirmado) mostrarResumen();
        }
    });
});
