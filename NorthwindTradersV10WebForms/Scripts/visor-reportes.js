
(function () {

    function inicializarVisoresReportes() {

        const iframes = document.querySelectorAll(
            "iframe.visor-reporte[data-report-src]"
        );

        const overlay = document.getElementById("loadingOverlay");

        if (!overlay || iframes.length === 0)
            return;

        iframes.forEach(function (iframe) {

            const urlReporte = iframe.getAttribute("data-report-src");

            if (!urlReporte)
                return;

            // Mostrar overlay antes de iniciar la solicitud.
            overlay.style.display = "flex";

            // Ocultar overlay cuando termine de cargar el reporte.
            iframe.addEventListener("load", function () {

                overlay.style.display = "none";

            });

            // Iniciar la carga del reporte.
            iframe.src = urlReporte;

        });
    }

    // Inicializar cuando el documento esté disponible.
    if (document.readyState === "loading") {

        document.addEventListener(
            "DOMContentLoaded",
            inicializarVisoresReportes
        );

    } else {

        inicializarVisoresReportes();

    }

})();
