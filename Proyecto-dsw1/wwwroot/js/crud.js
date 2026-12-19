// =====================================================================
//  crud.js  -  Funciones reutilizables para consumir la API REST
//  (api/categorias, api/productos, ...) desde las vistas del área Admin.
// =====================================================================
const Crud = (() => {

    // ---------- utilidades ----------
    const escapar = (v) => String(v ?? '')
        .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;').replace(/'/g, '&#39;');

    // La API devuelve JSON en camelCase (Id -> id, RolId -> rolId).
    // Buscamos la propiedad sin importar mayúsculas/minúsculas.
    const leer = (obj, campo) => {
        if (!obj) return undefined;
        const clave = Object.keys(obj).find(k => k.toLowerCase() === campo.toLowerCase());
        return clave ? obj[clave] : undefined;
    };

    const formatos = {
        texto: v => escapar(v),
        moneda: v => (v === null || v === undefined || v === '') ? '' : 'S/ ' + Number(v).toFixed(2),
        fecha: v => v ? new Date(v).toLocaleDateString('es-PE') : '',
        fechaHora: v => v ? new Date(v).toLocaleString('es-PE') : '',
        bool: v => v ? '<span class="badge bg-success">Sí</span>' : '<span class="badge bg-secondary">No</span>',
        imagen: v => {
            const url = String(v ?? '').trim();

            const valida = /^https?:\/\//i.test(url)
                || url.startsWith('/images/');

            const src = valida
                ? url
                : '/images/sin-imagen.svg';

            return `
        <img src="${escapar(src)}"
             alt="Imagen del producto"
             loading="lazy"
             onerror="this.onerror=null;this.src='/images/sin-imagen.svg';"
             style="width:75px;
                    height:75px;
                    object-fit:contain;
                    background:#f8fafc;
                    padding:5px;
                    border:1px solid #e2e8f0;
                    border-radius:12px;">
    `;
        },
        estado: v => {
            const colores = {
                pendiente: 'warning', pagado: 'primary', aprobado: 'success', enviado: 'info',
                entregado: 'success', cancelado: 'danger', rechazado: 'danger', reembolsado: 'secondary'
            };
            const c = colores[String(v ?? '').toLowerCase()] || 'secondary';
            return `<span class="badge bg-${c}">${escapar(v)}</span>`;
        }
    };

    async function pedir(url, opciones = {}) {

        const token = document.querySelector(
            'meta[name="csrf-token"]'
        )?.content || document.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        const metodo = (opciones.method || 'GET')
            .toUpperCase();

        const headers = new Headers(opciones.headers || {});

        headers.set('Content-Type', 'application/json');
        headers.set('Accept', 'application/json');

        if (token && !['GET', 'HEAD', 'OPTIONS'].includes(metodo)) {
            headers.set('RequestVerificationToken', token);
        }

        const resp = await fetch(url, {
            ...opciones,
            headers: headers,
            credentials: 'same-origin'
        });

        let cuerpo = null;

        const texto = await resp.text();

        if (texto) {
            try {
                cuerpo = JSON.parse(texto);
            } catch {
                cuerpo = texto;
            }
        }

        if (!resp.ok || resp.redirected) {

            const error = new Error(
                resp.redirected
                    ? 'Acceso denegado o sesión expirada.'
                    : mensajeError(resp.status, cuerpo)
            );

            error.status = resp.status;
            error.cuerpo = cuerpo;

            throw error;
        }

        return cuerpo;
    }

    function mensajeError(status, cuerpo) {
        if (cuerpo && typeof cuerpo === 'object') {
            if (cuerpo.mensaje) return cuerpo.mensaje;
            if (cuerpo.errors) return 'Revisa los datos del formulario.';
            if (cuerpo.title) return cuerpo.title;
        }
        if (status === 404) return 'Registro no encontrado.';
        if (status >= 500) return 'Error en el servidor. Si estás eliminando, puede que el registro tenga datos relacionados.';
        return 'Ocurrió un error (' + status + ').';
    }

    function alerta(contenedor, mensaje, tipo = 'danger') {
        const div = typeof contenedor === 'string' ? document.querySelector(contenedor) : contenedor;
        if (!div) return;
        div.innerHTML = `<div class="alert alert-${tipo} alert-dismissible fade show" role="alert">
            ${escapar(mensaje)}
            <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Cerrar"></button></div>`;
    }

    // ---------- catálogos (para mostrar nombres en lugar de IDs) ----------
    const cache = {};
    async function catalogo(api) {
        if (!cache[api]) cache[api] = pedir(api).catch(() => []);
        return cache[api];
    }
    const textoDe = (item, texto) => typeof texto === 'function' ? texto(item) : leer(item, texto);

    async function resolverLookup(valor, lookup) {
        const lista = await catalogo(lookup.api);
        const item = lista.find(x => String(leer(x, 'id')) === String(valor));
        return item ? escapar(textoDe(item, lookup.texto)) : escapar(valor);
    }

    // ---------- INDEX: listado ----------
    async function index(cfg) {
        const tbody = document.querySelector(cfg.tabla + ' tbody');
        const buscador = document.querySelector(cfg.buscador || '#txtBuscar');
        const colspan = cfg.columnas.length + 1;

        // Mensaje enviado desde Create / Edit / Delete
        const msg = new URLSearchParams(location.search).get('msg');
        if (msg) alerta('#mensajes', msg, 'success');

        tbody.innerHTML = `<tr><td colspan="${colspan}" class="text-center text-muted">Cargando...</td></tr>`;

        try {
            const registros = await pedir(cfg.api);
            if (!registros || registros.length === 0) {
                tbody.innerHTML = `<tr><td colspan="${colspan}" class="text-center text-muted">No hay registros.</td></tr>`;
                return;
            }

            const filas = [];
            for (const r of registros) {
                const id = leer(r, 'id');
                let celdas = '';
                for (const col of cfg.columnas) {
                    const valor = leer(r, col.campo);
                    const html = col.lookup
                        ? await resolverLookup(valor, col.lookup)
                        : (formatos[col.tipo || 'texto'])(valor);
                    celdas += `<td>${html}</td>`;
                }
                celdas += `<td class="text-end text-nowrap">
                    <a class="btn btn-sm btn-outline-info" href="${cfg.base}/Details/${id}">Ver</a>
                    ${cfg.sinEditar ? '' : `<a class="btn btn-sm btn-outline-warning" href="${cfg.base}/Edit/${id}">Editar</a>`}
                    <a class="btn btn-sm btn-outline-danger" href="${cfg.base}/Delete/${id}">Eliminar</a>
                </td>`;
                filas.push(`<tr>${celdas}</tr>`);
            }
            tbody.innerHTML = filas.join('');

            const total = document.querySelector('#totalRegistros');
            if (total) total.textContent = registros.length;
        } catch (e) {
            tbody.innerHTML = `<tr><td colspan="${colspan}" class="text-center text-danger">${escapar(e.message)}</td></tr>`;
        }

        // Filtro rápido en la tabla
        if (buscador) {
            buscador.addEventListener('input', () => {
                const q = buscador.value.toLowerCase();
                tbody.querySelectorAll('tr').forEach(tr => {
                    tr.style.display = tr.textContent.toLowerCase().includes(q) ? '' : 'none';
                });
            });
        }
    }

    // ---------- selects de llaves foráneas ----------
    async function cargarSelect(form, s) {
        const select = form.querySelector(`[name="${s.nombre}"]`);
        if (!select) return;
        const lista = await catalogo(s.api);
        select.dataset.opciones = JSON.stringify(lista);
        llenarOpciones(select, lista, s);

        if (s.dependeDe) {
            const padre = form.querySelector(`[name="${s.dependeDe}"]`);
            padre.addEventListener('change', () => llenarOpciones(select, lista, s, padre.value));
        }
    }

    function llenarOpciones(select, lista, s, filtro) {
        const actual = select.value || select.dataset.valor || '';
        let items = lista;
        if (s.dependeDe && filtro) items = lista.filter(x => String(leer(x, s.campoFiltro)) === String(filtro));
        select.innerHTML = '<option value="">-- Seleccione --</option>' +
            items.map(x => `<option value="${leer(x, 'id')}">${escapar(textoDe(x, s.texto))}</option>`).join('');
        if (items.some(x => String(leer(x, 'id')) === actual)) select.value = actual;
    }

    // ---------- formulario -> objeto JSON ----------
    function serializar(form) {
        const datos = {};
        for (const el of form.elements) {
            if (!el.name || el.disabled || el.name === '__RequestVerificationToken') continue;
            if (el.type === 'hidden' && form.querySelector(`input[type="checkbox"][name="${el.name}"]`)) continue;

            if (el.type === 'checkbox') { datos[el.name] = el.checked; continue; }

            let valor = el.value;
            if (el.type === 'text' || el.type === 'textarea' || el.tagName === 'TEXTAREA') valor = valor.trim();

            const esNumero = el.type === 'number' || el.tagName === 'SELECT' || el.type === 'hidden';
            if (esNumero && valor !== '' && /^-?\d+(\.\d+)?$/.test(valor)) valor = Number(valor);
            else if (valor === '' && (esNumero || el.hasAttribute('data-vacio-null'))) valor = null;

            datos[el.name] = valor;
        }
        return datos;
    }

    // ---------- objeto JSON -> formulario ----------
    function rellenar(form, datos) {
        for (const el of form.elements) {
            if (!el.name || el.name === '__RequestVerificationToken') continue;
            if (el.type === 'password') continue;
            const valor = leer(datos, el.name);
            if (valor === undefined || valor === null) continue;

            if (el.type === 'checkbox') el.checked = !!valor;
            else if (el.type === 'hidden' && form.querySelector(`input[type="checkbox"][name="${el.name}"]`)) continue;
            else if (el.type === 'date') el.value = String(valor).substring(0, 10);
            else if (el.type === 'datetime-local') el.value = String(valor).substring(0, 16);
            else el.value = valor;

            el.dispatchEvent(new Event('change'));
        }
    }

    function mostrarErroresServidor(form, cuerpo) {
        if (!cuerpo || !cuerpo.errors) return;
        const lista = [];
        for (const [clave, mensajes] of Object.entries(cuerpo.errors)) {
            const campo = clave.replace(/^\$\./, '');
            const span = [...form.querySelectorAll('[data-valmsg-for]')]
                .find(s => s.getAttribute('data-valmsg-for').toLowerCase() === campo.toLowerCase());
            if (span) { span.textContent = mensajes.join(' '); span.className = 'text-danger small field-validation-error'; }
            lista.push(...mensajes);
        }
        const resumen = document.querySelector('#mensajes');
        if (resumen && lista.length) {
            resumen.innerHTML = `<div class="alert alert-danger"><ul class="mb-0">${lista.map(m => `<li>${escapar(m)}</li>`).join('')}</ul></div>`;
        }
    }

    // ---------- CREATE / EDIT ----------
    async function formulario(cfg) {
        const form = document.querySelector(cfg.form || '#frmCrud');
        const boton = form.querySelector('[type="submit"]');
        const esEdicion = Number(cfg.id) > 0;

        form.addEventListener('submit', async (ev) => {
            ev.preventDefault();
            if (window.jQuery && jQuery(form).valid && !jQuery(form).valid()) return;

            let datos = serializar(form);
            if (cfg.antesDeEnviar) datos = cfg.antesDeEnviar(datos, form) || datos;

            boton.disabled = true;
            try {
                await pedir(esEdicion ? (cfg.apiActualizar || `${cfg.api}/${cfg.id}`) : (cfg.apiCrear || cfg.api), {
                    method: esEdicion ? 'PUT' : 'POST',
                    body: JSON.stringify(datos)
                });
                const msg = esEdicion ? 'Registro actualizado correctamente.' : 'Registro creado correctamente.';
                location.href = `${cfg.volver}?msg=${encodeURIComponent(msg)}`;
            } catch (e) {
                alerta('#mensajes', e.message);
                mostrarErroresServidor(form, e.cuerpo);
                boton.disabled = false;
            }
        });

        // Carga combos y, si es edición, los datos actuales del registro
        boton.disabled = true;
        try {
            for (const s of (cfg.selects || [])) await cargarSelect(form, s);
            if (esEdicion) {
                const datos = await pedir(cfg.apiBuscar || `${cfg.api}/${cfg.id}`);
                rellenar(form, datos);
                if (cfg.alCargar) cfg.alCargar(datos, form);
            }
            boton.disabled = false;
        } catch (e) {
            alerta('#mensajes', e.message);
            if (!esEdicion) boton.disabled = false;
        }
    }

    // ---------- DETAILS / DELETE: pinta los <dd data-campo="..."> ----------
    async function pintarDetalle(cfg) {
        const datos = await pedir(cfg.apiBuscar || `${cfg.api}/${cfg.id}`);
        const nodos = document.querySelectorAll(`${cfg.contenedor || '#detalle'} [data-campo]`);
        for (const dd of nodos) {
            const campo = dd.dataset.campo;
            const valor = leer(datos, campo);
            const lookup = cfg.lookups && cfg.lookups[campo];
            dd.innerHTML = lookup ? await resolverLookup(valor, lookup) : (formatos[dd.dataset.tipo || 'texto'])(valor);
        }
        return datos;
    }

    async function detalle(cfg) {
        try { await pintarDetalle(cfg); }
        catch (e) { alerta('#mensajes', e.message); }
    }

    async function eliminar(cfg) {
        const boton = document.querySelector(cfg.boton || '#btnEliminar');
        try { await pintarDetalle(cfg); }
        catch (e) { alerta('#mensajes', e.message); boton.disabled = true; return; }

        boton.addEventListener('click', async () => {
            boton.disabled = true;
            try {
                await pedir(cfg.apiEliminar || `${cfg.api}/${cfg.id}`, { method: 'DELETE' });
                location.href = `${cfg.volver}?msg=${encodeURIComponent('Registro eliminado correctamente.')}`;
            } catch (e) {
                const msg = e.status >= 500
                    ? 'No se puede eliminar: el registro está siendo usado por otros datos (por ejemplo, pedidos o productos relacionados).'
                    : e.message;
                alerta('#mensajes', msg);
                boton.disabled = false;
            }
        });
    }

    return { index, formulario, detalle, eliminar, pedir, catalogo, leer, formatos };
})();
