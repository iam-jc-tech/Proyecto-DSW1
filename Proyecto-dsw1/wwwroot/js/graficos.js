// =====================================================
// Graficos.js - ayuda para dibujar los gráficos con Chart.js
// Los datos vienen de la API (que usa procedimientos almacenados):
//   GET api/productos/graficos   |   GET api/pedidos/graficos
// =====================================================
const Graficos = (function () {

    const COLOR = {
        serie: '#257de0',        // azul: color de la serie
        texto: '#191919',
        textoSecundario: '#666666',
        grilla: '#e5e7eb'
    };

    const soles = new Intl.NumberFormat('es-PE', { style: 'currency', currency: 'PEN' });
    const numero = new Intl.NumberFormat('es-PE');

    // Valores por defecto para todos los gráficos
    if (window.Chart) {
        Chart.defaults.font.family = 'system-ui, -apple-system, "Segoe UI", Roboto, sans-serif';
        Chart.defaults.color = COLOR.textoSecundario;
    }

    async function pedir(url) {
        const resp = await fetch(url, { headers: { 'Accept': 'application/json' } });
        if (!resp.ok) throw new Error('No se pudieron cargar los datos (' + resp.status + ')');
        return await resp.json();
    }

    function formatear(valor, tipo) {
        return tipo === 'soles' ? soles.format(valor) : numero.format(valor);
    }

    // Opciones comunes: un solo eje, grilla suave, sin leyenda (una sola serie)
    function opciones(horizontal, tipo, nombreSerie) {
        const ejeValor = {
            beginAtZero: true,
            grid: { color: COLOR.grilla },
            border: { display: false },
            ticks: {
                precision: tipo === 'soles' ? undefined : 0,
                callback: v => formatear(v, tipo)
            }
        };
        const ejeEtiqueta = {
            grid: { display: false },
            border: { color: COLOR.grilla },
            ticks: { color: COLOR.texto }
        };
        return {
            responsive: true,
            maintainAspectRatio: false,
            indexAxis: horizontal ? 'y' : 'x',
            interaction: { mode: 'index', intersect: false },
            plugins: {
                legend: { display: false },
                tooltip: {
                    callbacks: {
                        label: ctx => ' ' + nombreSerie + ': ' + formatear(ctx.parsed[horizontal ? 'x' : 'y'], tipo)
                    }
                }
            },
            scales: horizontal ? { x: ejeValor, y: ejeEtiqueta } : { x: ejeEtiqueta, y: ejeValor }
        };
    }

    // Dibuja un gráfico de barras o de línea y su tabla (vista accesible)
    // cfg = { canvas, tabla, datos, campo: 'cantidad'|'total', tipo: 'numero'|'soles',
    //         nombreSerie, horizontal, linea, vacio }
    function dibujar(cfg) {
        const canvas = document.querySelector(cfg.canvas);
        const datos = cfg.datos || [];
        const contenedor = canvas.parentElement;

        if (datos.length === 0 || datos.every(d => Number(d[cfg.campo]) === 0)) {
            contenedor.innerHTML = '<p class="text-muted text-center my-5">' +
                (cfg.vacio || 'Aún no hay datos para este gráfico.') + '</p>';
        } else {
            const etiquetas = datos.map(d => d.etiqueta);
            const valores = datos.map(d => Number(d[cfg.campo]));

            const serie = cfg.linea
                ? {
                    label: cfg.nombreSerie, data: valores,
                    borderColor: COLOR.serie, backgroundColor: COLOR.serie,
                    borderWidth: 2, pointRadius: 4, pointHoverRadius: 6, tension: 0
                }
                : {
                    label: cfg.nombreSerie, data: valores,
                    backgroundColor: COLOR.serie, hoverBackgroundColor: '#1c64b8',
                    borderRadius: 4, borderSkipped: 'start', maxBarThickness: 28
                };

            new Chart(canvas, {
                type: cfg.linea ? 'line' : 'bar',
                data: { labels: etiquetas, datasets: [serie] },
                options: opciones(cfg.horizontal, cfg.tipo, cfg.nombreSerie)
            });
        }

        // Tabla con los mismos datos
        if (cfg.tabla) {
            const tbody = document.querySelector(cfg.tabla + ' tbody');
            tbody.innerHTML = datos.length === 0
                ? '<tr><td colspan="3" class="text-muted">Sin datos</td></tr>'
                : datos.map(d => '<tr><td>' + escapar(d.etiqueta) + '</td>' +
                    '<td class="text-end">' + numero.format(d.cantidad) + '</td>' +
                    '<td class="text-end">' + formatear(d.total, cfg.tipoTotal || 'soles') + '</td></tr>').join('');
        }
    }

    function escapar(texto) {
        const div = document.createElement('div');
        div.textContent = texto ?? '';
        return div.innerHTML;
    }

    function error(selector, mensaje) {
        const el = document.querySelector(selector);
        if (el) el.innerHTML = '<div class="alert alert-danger">' + escapar(mensaje) + '</div>';
    }

    return { pedir, dibujar, formatear, error };
})();
