document.addEventListener("DOMContentLoaded", function () {

    const mostrar = document.getElementById("mostrarClaves");

    if (!mostrar) return;

    const campos = [
        document.getElementById("claveActual"),
        document.getElementById("nuevaClave"),
        document.getElementById("confirmarClave")
    ];

    mostrar.addEventListener("change", function () {

        campos.forEach(campo => {

            if (campo) {

                campo.type = mostrar.checked
                    ? "text"
                    : "password";

            }

        });

    });

});