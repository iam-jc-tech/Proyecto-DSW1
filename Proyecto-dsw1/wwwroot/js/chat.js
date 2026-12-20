// =====================================================================
//  chat.js - Chat en vivo con SignalR (cliente <-> administrador)
//  Usa la librería wwwroot/lib/microsoft-signalr/signalr.min.js
//  Hub: /chatHub  (Hubs/ChatHub.cs)
// =====================================================================
const ChatEnVivo = (() => {

    let conexion = null;
    let iniciando = null;
    let actual = null;               // conversación abierta { tipo, referenciaId, clienteId, ... }
    const alRecibirBandeja = [];     // funciones que se llaman al llegar "ActualizarBandeja"

    const escapar = (v) => String(v ?? '')
        .replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;').replace(/'/g, '&#39;');

    const hora = (f) => {
        const d = new Date(f);
        return d.toLocaleDateString('es-PE') + ' ' +
            d.toLocaleTimeString('es-PE', { hour: '2-digit', minute: '2-digit' });
    };

    // ---------- conexión única con el Hub ----------
    function conectar() {
        if (iniciando) return iniciando;

        conexion = new signalR.HubConnectionBuilder()
            .withUrl('/chatHub')
            .withAutomaticReconnect()
            .build();

        // Mensaje nuevo en la conversación abierta
        conexion.on('RecibirMensaje', (m) => {
            if (actual && m.clienteId === actual.clienteId &&
                m.tipo === actual.tipo && m.referenciaId === actual.referenciaId) {
                pintarMensaje(m, true);
            }
        });

        // Aviso para la bandeja del administrador
        conexion.on('ActualizarBandeja', (m) => alRecibirBandeja.forEach(fn => fn(m)));

        // Si se corta y vuelve la conexión, se vuelve a entrar a la conversación
        conexion.onreconnected(async () => {
            if (actual) await unirse(actual);
            estado('Conectado', 'ok');
        });
        conexion.onreconnecting(() => estado('Reconectando...', 'aviso'));

        iniciando = conexion.start();
        return iniciando;
    }

    function estado(texto, clase) {
        if (!actual) return;
        const el = actual.raiz.querySelector('.chat-estado');
        if (el) { el.textContent = texto; el.className = 'chat-estado ' + clase; }
    }

    // ---------- pintar ----------
    function pintarMensaje(m, desplazar) {
        const lista = actual.raiz.querySelector('.chat-mensajes');
        const vacio = lista.querySelector('.chat-vacio');
        if (vacio) vacio.remove();

        const mio = m.emisorRol === actual.miRol;
        const div = document.createElement('div');
        div.className = 'chat-burbuja ' + (mio ? 'chat-mio' : 'chat-otro');
        div.innerHTML =
            `<div class="chat-autor">${escapar(mio ? 'Tú' : m.emisorNombre)}` +
            `${m.emisorRol === 'Administrador' && !mio ? ' · Administrador' : ''}</div>` +
            `<div class="chat-texto">${escapar(m.texto)}</div>` +
            `<div class="chat-hora">${hora(m.fechaEnvio)}</div>`;
        lista.appendChild(div);
        if (desplazar) lista.scrollTop = lista.scrollHeight;
    }

    function plantilla(cfg) {
        return `
            <div class="chat-caja">
                <div class="chat-cabecera">
                    <div>
                        <small>${escapar(cfg.subtitulo || (cfg.tipo === 'Pedido' ? 'Chat del pedido' : 'Consulta sobre el producto'))}</small>
                        <h5>${escapar(cfg.titulo || '')}</h5>
                    </div>
                    <span class="chat-estado aviso">Conectando...</span>
                </div>
                <div class="chat-mensajes" aria-live="polite"></div>
                <form class="chat-formulario" autocomplete="off">
                    <textarea maxlength="500" rows="2" class="form-control"
                              placeholder="Escribe tu mensaje... (Enter para enviar)" required></textarea>
                    <button type="submit" class="btn chat-enviar">Enviar</button>
                </form>
                <div class="chat-error text-danger small"></div>
            </div>`;
    }

    async function unirse(c) {
        const historial = await conexion.invoke('UnirseConversacion', c.tipo, c.referenciaId, c.clienteId);
        const lista = c.raiz.querySelector('.chat-mensajes');
        lista.innerHTML = '';
        if (historial.length === 0) {
            lista.innerHTML = '<p class="chat-vacio">Aún no hay mensajes. ¡Escribe el primero!</p>';
        }
        historial.forEach(m => pintarMensaje(m, false));
        lista.scrollTop = lista.scrollHeight;
    }

    // ---------- abrir una conversación dentro de un contenedor ----------
    // cfg = { contenedor, tipo, referenciaId, clienteId, miRol, titulo, subtitulo }
    async function abrir(cfg) {
        const raiz = typeof cfg.contenedor === 'string'
            ? document.querySelector(cfg.contenedor) : cfg.contenedor;

        // Salir de la conversación anterior (bandeja del administrador)
        if (actual && conexion && conexion.state === 'Connected') {
            try { await conexion.invoke('SalirConversacion', actual.tipo, actual.referenciaId, actual.clienteId); } catch { }
        }

        raiz.innerHTML = plantilla(cfg);
        actual = { ...cfg, raiz };

        const form = raiz.querySelector('.chat-formulario');
        const caja = form.querySelector('textarea');
        const error = raiz.querySelector('.chat-error');

        form.addEventListener('submit', async (e) => {
            e.preventDefault();
            const texto = caja.value.trim();
            if (!texto) return;
            error.textContent = '';
            try {
                await conexion.invoke('EnviarMensaje', cfg.tipo, cfg.referenciaId, cfg.clienteId, texto);
                caja.value = '';
                caja.focus();
            } catch (err) {
                error.textContent = limpiarError(err);
            }
        });

        // Enter envía, Shift+Enter hace salto de línea
        caja.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' && !e.shiftKey) {
                e.preventDefault();
                form.requestSubmit();
            }
        });

        try {
            await conectar();
            await unirse(actual);
            estado('Conectado', 'ok');
        } catch (err) {
            estado('Sin conexión', 'error');
            error.textContent = limpiarError(err);
        }
    }

    function limpiarError(err) {
        const msg = String(err && err.message || err || 'Error');
        const i = msg.indexOf('HubException:');
        return i >= 0 ? msg.substring(i + 13).trim() : 'No se pudo conectar con el chat.';
    }

    // ---------- bandeja (lista de conversaciones) ----------
    async function cargarConversaciones() {
        const resp = await fetch('/api/chat/conversaciones', { headers: { 'Accept': 'application/json' } });
        if (!resp.ok) throw new Error('No se pudieron cargar las conversaciones');
        return await resp.json();
    }

    function onBandeja(fn) {
        alRecibirBandeja.push(fn);
        conectar().catch(() => { });
    }

    return { abrir, conectar, cargarConversaciones, onBandeja, escapar, hora, actual: () => actual };
})();
