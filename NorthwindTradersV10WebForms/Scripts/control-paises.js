
(function () {

    function inicializarControlesPaises() {

        document.querySelectorAll("[data-control-paises]").forEach(function (contenedor) {

            if (contenedor.dataset.inicializado === "true") return;

            const txtCountry = contenedor.querySelector("[data-pais-input]");
            const datosPaises = contenedor.querySelector("[data-paises]");
            const lista = contenedor.querySelector("[data-paises-lista]");

            if (!txtCountry || !datosPaises || !lista) return;

            contenedor.dataset.inicializado = "true";

            const paises = Array.from(
                datosPaises.querySelectorAll("[data-pais]")
            ).map(elemento => elemento.dataset.pais);

            function mostrarPaises(filtro = "") {

                lista.innerHTML = "";

                const coincidencias = paises.filter(pais =>
                    pais.toLowerCase().includes(filtro.toLowerCase())
                );

                coincidencias.forEach(pais => {

                    const opcion = document.createElement("button");

                    opcion.type = "button";
                    opcion.className =
                        "list-group-item list-group-item-action py-1 small";

                    opcion.textContent = pais;

                    opcion.addEventListener("click", function () {
                        txtCountry.value = pais;
                        lista.style.display = "none";
                    });

                    lista.appendChild(opcion);
                });

                lista.style.display =
                    coincidencias.length > 0 ? "block" : "none";
            }

            txtCountry.addEventListener("focus", function () {
                mostrarPaises("");
            });

            txtCountry.addEventListener("click", function () {
                mostrarPaises("");
            });

            txtCountry.addEventListener("input", function () {
                mostrarPaises(this.value);
            });

            document.addEventListener("click", function (evento) {
                if (!contenedor.contains(evento.target)) {
                    lista.style.display = "none";
                }
            });
        });
    }

    if (window.Sys && Sys.Application) {
        Sys.Application.add_load(inicializarControlesPaises);
    } else {
        document.addEventListener(
            "DOMContentLoaded",
            inicializarControlesPaises
        );
    }

})();
