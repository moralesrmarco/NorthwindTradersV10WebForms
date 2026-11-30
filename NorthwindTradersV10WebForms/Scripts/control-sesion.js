document.addEventListener("DOMContentLoaded", function () {

    const campoToken = document.getElementById("tokenCSRF");

    const modalElemento = document.getElementById("modalExpiracionSesion");
    const tituloModal = document.getElementById("tituloExpiracionSesion");
    const mensajeModal = document.getElementById("mensajeExpiracionSesion");
    const avisoDatosNoGuardados = document.getElementById("avisoDatosNoGuardados");

    const btnContinuarTrabajando = document.getElementById("btnContinuarTrabajando");
    const btnIniciarSesion = document.getElementById("btnIniciarSesion");

    const tokenCSRF = campoToken.value;
    const urlMantenerSesion = campoToken.dataset.urlMantenerSesion;
    const urlExpiracionInicial = Number(campoToken.dataset.expiracion);

    const modalExpiracion = new bootstrap.Modal(modalElemento);
    let temporizadorAviso = null;
    let expiracionSesion = urlExpiracionInicial;
    let temporizadorExpiracion = null;

    function mostrarSesionTerminada() {

        tituloModal.parentElement.classList.remove("bg-warning");
        tituloModal.parentElement.classList.add("bg-danger");

        tituloModal.innerHTML =
            '<i class="bi bi-exclamation-triangle-fill"></i> &nbsp;&nbsp;<strong>Sesión terminada</strong>';

        mensajeModal.innerHTML =
            "<strong>Tu sesión ha terminado por inactividad.</strong>";

        avisoDatosNoGuardados.hidden = false;

        btnContinuarTrabajando.hidden = true;
        btnIniciarSesion.hidden = false;

        modalExpiracion.show();
    }

    function mostrarAvisoExpiracion() {

        tituloModal.parentElement.classList.remove("bg-danger");
        tituloModal.parentElement.classList.add("bg-warning");

        tituloModal.innerHTML =
            '<i class="bi bi-exclamation-triangle"></i> &nbsp;&nbsp;<strong>Sesión próxima a expirar</strong>';

        mensajeModal.innerHTML =
            "Tu sesión está próxima a expirar por inactividad. Si deseas continuar trabajando, <strong>selecciona Continuar trabajando.</strong>";

        avisoDatosNoGuardados.hidden = true;

        btnContinuarTrabajando.hidden = false;
        btnIniciarSesion.hidden = true;

        modalExpiracion.show();
    }

    function programarAvisoExpiracion() {

        clearTimeout(temporizadorAviso);

        const tiempoAviso = expiracionSesion - (15 * 60 * 1000);
        // const tiempoAviso = expiracionSesion - (1 * 60 * 1000); // valor de prueba: 1 minuto antes de la expiración, tambien se debe de poner en el web.config el timeout de sessionState en 2 minutos para poder probarlo
        const tiempoRestante = tiempoAviso - Date.now();

        if (expiracionSesion <= Date.now()) {
            mostrarSesionTerminada();
            return;
        }

        if (tiempoRestante <= 0) {
            mostrarAvisoExpiracion();
            return;
        }

        temporizadorAviso = setTimeout(function () {
            mostrarAvisoExpiracion();
        }, tiempoRestante);
    }

    function programarExpiracionSesion() {

        clearTimeout(temporizadorExpiracion);

        const tiempoRestante = expiracionSesion - Date.now();

        if (tiempoRestante <= 0) {
            mostrarSesionTerminada();
            return;
        }

        temporizadorExpiracion = setTimeout(function () {
            mostrarSesionTerminada();
        }, tiempoRestante);
    }

    function actualizarExpiracionSesion(nuevaExpiracion) {

        expiracionSesion = nuevaExpiracion;

        programarAvisoExpiracion();
        programarExpiracionSesion();
    }

    function actualizarExpiracionDesdeRespuesta(response) {

        const nuevaExpiracion =
            Number(response.headers.get("X-Session-Expires"));

        if (nuevaExpiracion > 0) {
            actualizarExpiracionSesion(nuevaExpiracion);
        }
    }

    function verificarSesionExpirada(status) {

        if (status === 440 || status === 401) {
            clearTimeout(temporizadorAviso);
            clearTimeout(temporizadorExpiracion);
            mostrarSesionTerminada();
            return true;
        }

        return false;
    }

    const fetchOriginal = window.fetch;

    window.fetch = async function (...args) {

        const response = await fetchOriginal.apply(this, args);

        if (!verificarSesionExpirada(response.status)) {
            actualizarExpiracionDesdeRespuesta(response);
        }

        return response;
    };

    const xhrOpenOriginal = XMLHttpRequest.prototype.open;

    XMLHttpRequest.prototype.open = function (...args) {

        this.addEventListener("loadend", function () {

            if (verificarSesionExpirada(this.status)) {
                return;
            }

            const nuevaExpiracion =
                Number(this.getResponseHeader("X-Session-Expires"));

            if (nuevaExpiracion > 0) {
                actualizarExpiracionSesion(nuevaExpiracion);
            }

        });

        return xhrOpenOriginal.apply(this, args);
    };

    btnContinuarTrabajando.addEventListener("click", async function () {

        btnContinuarTrabajando.disabled = true;

        try {
            const response = await fetch(urlMantenerSesion, {
                method: "POST",
                headers: {
                    "X-Requested-With": "XMLHttpRequest",
                    "X-CSRF-Token": tokenCSRF
                }
            });

            if (!response.ok) {
                throw new Error("No fue posible renovar la sesión.");
            }

            const resultado = await response.json();

            if (resultado.ok) {
                modalExpiracion.hide();
                actualizarExpiracionSesion(resultado.expiracion);
            }

        } catch (error) {
            console.error(error);
        } finally {
            btnContinuarTrabajando.disabled = false;
        }

    });

    btnIniciarSesion.addEventListener("click", function () {
        window.location.href = campoToken.dataset.urlLogin;
    });

    document.addEventListener("visibilitychange", function () {

        if (!document.hidden) {
            programarAvisoExpiracion();
            programarExpiracionSesion();
        }

    });

    window.addEventListener("focus", function () {
        programarAvisoExpiracion();
        programarExpiracionSesion();
    });

    actualizarExpiracionSesion(expiracionSesion);
});