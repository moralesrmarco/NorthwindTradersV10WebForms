
document.addEventListener("DOMContentLoaded", function () {
    const configuracion = document.getElementById("configuracionControlBusqueda");

    // Si la página no utiliza el control de búsqueda, no hacemos nada.
    if (!configuracion)
        return;

    let panelEstabaAbierto;
    let busquedaRealizada;

    function obtenerElementos() {
        const config = document.getElementById("configuracionControlBusqueda");

        if (!config)
            return null;

        return {
            panelBusqueda: document.getElementById(config.dataset.panelBusqueda),
            panelMensaje: document.getElementById(config.dataset.panelMensaje),
            hfPanelAbierto: document.getElementById(config.dataset.hfPanelAbierto),
            hfBusquedaRealizada: document.getElementById(config.dataset.hfBusquedaRealizada),
            btnBuscar: config.dataset.btnBuscar,
            btnLimpiar: config.dataset.btnLimpiar
        };
    }

    function configurarPanelBusqueda() {
        const elementos = obtenerElementos();

        if (!elementos || !elementos.panelBusqueda || !elementos.panelMensaje)
            return;

        const panel = elementos.panelBusqueda;

        // Evita registrar dos veces los eventos sobre el mismo elemento.
        if (panel.dataset.controlBusquedaConfigurado === "true")
            return;

        panel.dataset.controlBusquedaConfigurado = "true";

        panel.addEventListener("show.bs.collapse", function () {
            panelEstabaAbierto = true;
            elementos.hfPanelAbierto.value = "true";
            elementos.panelMensaje.style.display = "none";
        });

        panel.addEventListener("hide.bs.collapse", function (e) {
            if (busquedaRealizada) {
                e.preventDefault();
                return;
            }

            panelEstabaAbierto = false;
            elementos.hfPanelAbierto.value = "false";
        });

        panel.addEventListener("hidden.bs.collapse", function () {
            elementos.panelMensaje.style.display = "block";
        });
    }

    function restaurarPanelBusqueda() {
        const elementos = obtenerElementos();

        if (!elementos || !elementos.panelBusqueda || !elementos.panelMensaje)
            return;

        const panel = elementos.panelBusqueda;

        elementos.hfPanelAbierto.value = panelEstabaAbierto.toString();
        elementos.hfBusquedaRealizada.value = busquedaRealizada.toString();

        if (busquedaRealizada || panelEstabaAbierto) {
            panel.classList.add("show");
            elementos.panelMensaje.style.display = "none";
        } else {
            panel.classList.remove("show");
            elementos.panelMensaje.style.display = "block";
        }

        panel.classList.remove("collapsing");
        panel.style.height = "";
    }

    // Recuperar el estado inicial.
    const elementosIniciales = obtenerElementos();

    panelEstabaAbierto = elementosIniciales.hfPanelAbierto.value === "true";
    busquedaRealizada = elementosIniciales.hfBusquedaRealizada.value === "true";

    configurarPanelBusqueda();
    restaurarPanelBusqueda();

    // Mantener el estado antes de cada postback parcial.
    if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        const pageRequestManager =
            Sys.WebForms.PageRequestManager.getInstance();

        pageRequestManager.add_beginRequest(function (sender, args) {
            const elementos = obtenerElementos();

            if (!elementos)
                return;

            const elemento = args.get_postBackElement();

            if (elementos.panelBusqueda) {
                panelEstabaAbierto =
                    elementos.panelBusqueda.classList.contains("show");
            }

            if (elemento &&
                (elemento.id === elementos.btnBuscar ||
                    elemento.id === elementos.btnLimpiar)) {

                busquedaRealizada = true;
                panelEstabaAbierto = true;
            }

            elementos.hfPanelAbierto.value = panelEstabaAbierto.toString();
            elementos.hfBusquedaRealizada.value = busquedaRealizada.toString();
        });

        pageRequestManager.add_endRequest(function () {
            configurarPanelBusqueda();
            restaurarPanelBusqueda();
        });
    }
});
