document.addEventListener("DOMContentLoaded", function () {
    configurarValidacionRangoIds();

    if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
        Sys.WebForms.PageRequestManager.getInstance()
            .add_endRequest(configurarValidacionRangoIds);
    }
});
function validarIdInicial() {

    const txtIdIni = this;
    const contenedor = txtIdIni.closest(".container-fluid");
    const txtIdFin = contenedor?.querySelector(".js-id-final");

    if (!txtIdFin)
        return;

    let idIni = txtIdIni.value.trim();
    let idFin = txtIdFin.value.trim();

    if (idIni === "")
        return;

    let numIni = parseInt(idIni);

    if (isNaN(numIni)) {
        alert("Por favor ingrese un número válido");
        txtIdIni.focus();
        return;
    }

    if (numIni < 0) {
        alert("El Id inicial no puede ser negativo");
        txtIdIni.value = "";
        txtIdIni.focus();
        return;
    }

    if (numIni === 0) {
        alert("El valor del Id inicial no puede ser cero");
        txtIdIni.value = "1";
        txtIdIni.focus();
        return;
    }

    if (idFin === "") {
        txtIdFin.value = txtIdIni.value;
        return;
    }

    let numFin = parseInt(idFin);

    if (!isNaN(numFin) && numFin < numIni) {
        txtIdFin.value = txtIdIni.value;
    }
}

function validarIdFinal() {

    const txtIdFin = this;
    const contenedor = txtIdFin.closest(".container-fluid");
    const txtIdIni = contenedor?.querySelector(".js-id-inicial");

    if (!txtIdIni)
        return;

    let idIni = txtIdIni.value.trim();
    let idFin = txtIdFin.value.trim();

    if (idFin === "")
        return;

    let numFin = parseInt(idFin);

    if (isNaN(numFin)) {
        alert("Por favor ingrese un número válido");
        txtIdFin.focus();
        return;
    }

    if (numFin < 0) {
        alert("El Id final no puede ser negativo");
        txtIdFin.value = "";
        txtIdFin.focus();
        return;
    }

    if (numFin === 0) {
        alert("El valor del Id final no puede ser cero");
        txtIdFin.value = "1";
        txtIdFin.focus();
        validarIdInicial.call(txtIdIni);
        return;
    }

    if (idIni === "") {
        txtIdIni.value = txtIdFin.value;
        return;
    }

    let numIni = parseInt(idIni);

    if (!isNaN(numIni) && numIni > numFin) {
        txtIdIni.value = txtIdFin.value;
    }
}

function ajustarRangoIdsDesdeBusqueda(boton) {

    const contenedor = boton.closest(".container-fluid");

    if (!contenedor)
        return true;

    const txtIdIni = contenedor.querySelector(".js-id-inicial");
    const txtIdFin = contenedor.querySelector(".js-id-final");

    if (!txtIdIni || !txtIdFin)
        return true;

    if (txtIdIni.value.trim() === "") {
        txtIdIni.value = txtIdFin.value;
    }

    if (txtIdFin.value.trim() === "") {
        txtIdFin.value = txtIdIni.value;
    }

    const numIni = parseInt(txtIdIni.value.trim());
    const numFin = parseInt(txtIdFin.value.trim());

    if (Number.isNaN(numIni) || Number.isNaN(numFin))
        return true;

    if (numIni <= 0 || numFin <= 0) {
        alert("Los IDs deben ser números enteros mayores que cero");
        return false;
    }

    if (numIni > numFin) {
        txtIdFin.value = txtIdIni.value;
    }

    return true;
}

function configurarValidacionRangoIds() {

    document.querySelectorAll(".js-id-inicial").forEach(txt => {
        txt.removeEventListener("blur", validarIdInicial);
        txt.addEventListener("blur", validarIdInicial);
    });

    document.querySelectorAll(".js-id-final").forEach(txt => {
        txt.removeEventListener("blur", validarIdFinal);
        txt.addEventListener("blur", validarIdFinal);
    });
}