document.addEventListener("DOMContentLoaded", function () {

    // Modal
    const modal = document.getElementById("modalCambiarContrasena");

    // Campos
    const txtContrasenaActual = document.getElementById("txtContrasenaActual");
    const txtNuevaContrasena = document.getElementById("txtNuevaContrasena");
    const txtConfirmarContrasena = document.getElementById("txtConfirmarContrasena");

    // Botones para mostrar u ocultar contraseñas
    const btnMostrarContrasenaActual = document.getElementById("btnMostrarContrasenaActual");
    const btnMostrarNuevaContrasena = document.getElementById("btnMostrarNuevaContrasena");
    const btnMostrarConfirmarContrasena = document.getElementById("btnMostrarConfirmarContrasena");

    // Botón para cambiar contraseña
    const btnCambiarContrasena = document.getElementById("btnConfirmarCambioContrasena");

    const contenidoOriginalBoton = btnCambiarContrasena.innerHTML;

    // Área de mensajes
    const mensaje = document.getElementById("mensajeCambiarContrasena");

    // Seguridad y dirección del manejador
    const tokenCSRF = document.getElementById("tokenCSRF").value;
    const urlCambiarPassword = document.getElementById("tokenCSRF").dataset.url;

    // Alternar visibilidad de contraseña
    function alternarVisibilidad(input, boton) {
        if (input.type === "password") {
            input.type = "text";
            boton.querySelector("i").classList.replace("bi-eye", "bi-eye-slash");
            boton.title = "Ocultar contraseña";
        } else {
            input.type = "password";
            boton.querySelector("i").classList.replace("bi-eye-slash", "bi-eye");
            boton.title = "Mostrar contraseña";
        }
    }


    // Eventos para mostrar u ocultar contraseñas
    btnMostrarContrasenaActual.addEventListener("click", function () {
        alternarVisibilidad(txtContrasenaActual, this);
    });

    btnMostrarNuevaContrasena.addEventListener("click", function () {
        alternarVisibilidad(txtNuevaContrasena, this);
    });

    btnMostrarConfirmarContrasena.addEventListener("click", function () {
        alternarVisibilidad(txtConfirmarContrasena, this);
    });

    // Mostrar mensajes
    function mostrarMensaje(texto, tipo) {
        mensaje.textContent = texto;
        mensaje.classList.remove("d-none", "alert-success", "alert-danger", "alert-warning");
        mensaje.classList.add("alert-" + tipo);
    }

    // Limpiar mensajes
    function limpiarMensaje() {
        mensaje.textContent = "";
        mensaje.classList.add("d-none");
        mensaje.classList.remove("alert-success", "alert-danger", "alert-warning");
    }

    // Limpiar formulario
    function limpiarFormulario() {
        txtContrasenaActual.value = "";
        txtNuevaContrasena.value = "";
        txtConfirmarContrasena.value = "";

        txtContrasenaActual.type = "password";
        txtNuevaContrasena.type = "password";
        txtConfirmarContrasena.type = "password";

        btnMostrarContrasenaActual.querySelector("i").className = "bi bi-eye";
        btnMostrarNuevaContrasena.querySelector("i").className = "bi bi-eye";
        btnMostrarConfirmarContrasena.querySelector("i").className = "bi bi-eye";

        btnMostrarContrasenaActual.title = "Mostrar contraseña";
        btnMostrarNuevaContrasena.title = "Mostrar contraseña";
        btnMostrarConfirmarContrasena.title = "Mostrar contraseña";

        limpiarMensaje();
    }

    // Eventos del modal
    modal.addEventListener("show.bs.modal", function () {
        limpiarFormulario();
    });

    modal.addEventListener("shown.bs.modal", function () {
        txtContrasenaActual.focus();
    });

    modal.addEventListener("hidden.bs.modal", function () {
        limpiarFormulario();
    });


    // Evento para cambiar contraseña
    btnCambiarContrasena.addEventListener("click", async function () {

        const contrasenaActual = txtContrasenaActual.value;
        const nuevaContrasena = txtNuevaContrasena.value;
        const confirmarContrasena = txtConfirmarContrasena.value;

        // Validar campos vacíos
        if (!contrasenaActual || !nuevaContrasena || !confirmarContrasena) {
            mostrarMensaje("Todos los campos son obligatorios.", "warning");

            if (!contrasenaActual) {
                txtContrasenaActual.focus();
            } else if (!nuevaContrasena) {
                txtNuevaContrasena.focus();
            } else {
                txtConfirmarContrasena.focus();
            }

            return;
        }

        // Validar que las contraseñas coincidan
        if (nuevaContrasena !== confirmarContrasena) {
            mostrarMensaje("La nueva contraseña y su confirmación no coinciden.", "warning");
            txtConfirmarContrasena.focus();
            return;
        }

        // Deshabilitar botón y mostrar indicador de carga
        btnCambiarContrasena.disabled = true;
        btnCambiarContrasena.innerHTML =
            '<span class="spinner-border spinner-border-sm me-2"></span>Procesando...';


        try {
            const response = await fetch(urlCambiarPassword, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "X-CSRF-Token": tokenCSRF,
                    "X-Requested-With": "XMLHttpRequest",
                },
                body: JSON.stringify({
                    contrasenaActual: contrasenaActual,
                    nuevaContrasena: nuevaContrasena,
                    confirmarContrasena: confirmarContrasena
                })
            });

            if (response.status === 440 || response.status === 401) {
                return;
            }
            const resultado = await response.json();

            if (resultado.ok) {
                mostrarMensaje(resultado.mensaje, "success");

                txtContrasenaActual.value = "";
                txtNuevaContrasena.value = "";
                txtConfirmarContrasena.value = "";

                return;
            }

            mostrarMensaje(resultado.mensaje, "danger");

            if (resultado.cerrar === true) {
                setTimeout(function () {
                    const instancia = bootstrap.Modal.getInstance(modal);

                    if (instancia) {
                        instancia.hide();
                    }
                }, 4000);
            }

        } catch (error) {
            mostrarMensaje(
                "Ocurrió un error al comunicarse con el servidor.",
                "danger"
            );

        } finally {
            btnCambiarContrasena.disabled = false;
            btnCambiarContrasena.innerHTML = contenidoOriginalBoton;
        }


    });

});