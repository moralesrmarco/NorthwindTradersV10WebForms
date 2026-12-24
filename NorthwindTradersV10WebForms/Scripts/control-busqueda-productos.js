document.addEventListener("DOMContentLoaded", function () {

    const configuracion =
        document.getElementById("configuracionControlBusqueda");

    if (!configuracion)
        return;

    let limpiezaPorCierre = false;

    function obtenerElementos() {

        const config =
            document.getElementById("configuracionControlBusqueda");

        if (!config)
            return null;

        return {
            panelBusqueda:
                document.getElementById(config.dataset.panelId),

            panelMensaje:
                document.getElementById(config.dataset.mensajeId),

            hfPanelAbierto:
                document.getElementById(config.dataset.hiddenPanelId),

            hfBusquedaRealizada:
                document.getElementById(config.dataset.hiddenBusquedaId),

            btnBuscar: config.dataset.btnBuscarId,
            btnLimpiar: config.dataset.btnLimpiarId
        };
    }

    function configurarPanelBusqueda() {

        const elementos = obtenerElementos();

        if (!elementos || !elementos.panelBusqueda)
            return;

        const panel = elementos.panelBusqueda;

        // Evitar registrar dos veces los eventos.
        if (panel.dataset.controlBusquedaProductos === "true")
            return;

        panel.dataset.controlBusquedaProductos = "true";

        // Al abrir el panel.
        panel.addEventListener("show.bs.collapse", function () {

            elementos.hfPanelAbierto.value = "true";

            if (elementos.panelMensaje)
                elementos.panelMensaje.style.display = "none";
        });

        // Al cerrar el panel.
        panel.addEventListener("hide.bs.collapse", function () {

            elementos.hfPanelAbierto.value = "false";

            // Evitar ejecutar la limpieza más de una vez.
            if (limpiezaPorCierre)
                return;

            limpiezaPorCierre = true;

            // Ejecutar el botón Limpiar para borrar los filtros
            // y actualizar el listado desde la primera página.
            const btnLimpiar =
                document.getElementById(elementos.btnLimpiar);

            if (btnLimpiar)
                btnLimpiar.click();
            else
                limpiezaPorCierre = false;
        });

        // Cuando termina de cerrarse visualmente.
        panel.addEventListener("hidden.bs.collapse", function () {

            if (elementos.panelMensaje)
                elementos.panelMensaje.style.display = "block";
        });
    }

    function restaurarPanelBusqueda() {

        const elementos = obtenerElementos();

        if (!elementos || !elementos.panelBusqueda)
            return;

        const panel = elementos.panelBusqueda;

        const abierto =
            elementos.hfPanelAbierto.value === "true";

        if (abierto) {

            panel.classList.add("show");

            if (elementos.panelMensaje)
                elementos.panelMensaje.style.display = "none";

        } else {

            panel.classList.remove("show");

            if (elementos.panelMensaje)
                elementos.panelMensaje.style.display = "block";
        }

        panel.classList.remove("collapsing");
        panel.style.height = "";
    }

    // Recuperar el estado inicial.
    configurarPanelBusqueda();
    restaurarPanelBusqueda();

    // Mantener el estado durante los postbacks parciales.
    if (window.Sys &&
        Sys.WebForms &&
        Sys.WebForms.PageRequestManager) {

        const pageRequestManager =
            Sys.WebForms.PageRequestManager.getInstance();

        pageRequestManager.add_beginRequest(function (sender, args) {

            const elementos = obtenerElementos();

            if (!elementos || !elementos.panelBusqueda)
                return;

            const elemento = args.get_postBackElement();

            const esBuscar =
                elemento && elemento.id === elementos.btnBuscar;

            const esLimpiar =
                elemento && elemento.id === elementos.btnLimpiar;

            if (limpiezaPorCierre) {

                elementos.hfPanelAbierto.value = "false";
                elementos.hfBusquedaRealizada.value = "false";

            } else if (esBuscar || esLimpiar) {

                elementos.hfPanelAbierto.value = "true";

                elementos.hfBusquedaRealizada.value =
                    esBuscar ? "true" : "false";

            } else {

                elementos.hfPanelAbierto.value =
                    elementos.panelBusqueda.classList.contains("show")
                        ? "true"
                        : "false";
            }
        });

        pageRequestManager.add_endRequest(function () {

            if (limpiezaPorCierre) {

                const elementos = obtenerElementos();

                elementos.hfPanelAbierto.value = "false";
                elementos.hfBusquedaRealizada.value = "false";

                limpiezaPorCierre = false;
            }

            configurarPanelBusqueda();
            restaurarPanelBusqueda();
        });
    }
});
