(() => {
    const fetchOriginal = window.fetch.bind(window);

    window.fetch = function (recurso, opciones = {}) {

        const url = new URL(
            recurso instanceof Request ? recurso.url : recurso,
            window.location.origin
        );

        const metodo = (
            opciones.method ||
            (recurso instanceof Request ? recurso.method : 'GET')
        ).toUpperCase();

        const requiereToken = [
            'POST', 'PUT', 'PATCH', 'DELETE'
        ].includes(metodo);

        if (url.origin === window.location.origin && requiereToken) {

            const token = document.querySelector(
                'meta[name="csrf-token"]'
            )?.content;

            const headers = new Headers(
                opciones.headers ||
                (recurso instanceof Request ? recurso.headers : undefined)
            );

            if (token && !headers.has('RequestVerificationToken')) {
                headers.set('RequestVerificationToken', token);
            }

            opciones = {
                ...opciones,
                headers: headers,
                credentials: 'same-origin'
            };
        }

        return fetchOriginal(recurso, opciones);
    };
})();