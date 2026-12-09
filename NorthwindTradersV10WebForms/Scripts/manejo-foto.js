function configurarPreviewImagen(fileInputId, previewId, maxSizeMB = 2) {
    const fileInput = document.getElementById(fileInputId);
    const preview = document.getElementById(previewId);

    if (!fileInput || !preview) {
        return;
    }

    // Guardar la imagen que se muestra inicialmente.
    const imagenPorDefecto = preview.src;

    function limpiarImagen() {
        fileInput.value = '';
        preview.src = imagenPorDefecto;
    }

    fileInput.addEventListener('change', function () {
        const file = this.files[0];

        if (!file) {
            return;
        }

        // Validar tamaño.
        if (file.size > maxSizeMB * 1024 * 1024) {
            alert(`La imagen no puede exceder ${maxSizeMB} MB.`);
            limpiarImagen();
            return;
        }

        // Validar formatos permitidos.
        const tiposPermitidos = [
            'image/jpeg',
            'image/png',
            'image/bmp',
            'image/gif',
            'image/webp'
        ];

        if (!tiposPermitidos.includes(file.type)) {
            alert('Selecciona una imagen JPG, PNG, GIF o WEBP.');
            limpiarImagen();
            return;
        }

        const reader = new FileReader();

        reader.onload = function (e) {
            preview.src = e.target.result;
        };

        reader.onerror = function () {
            alert('No fue posible leer la imagen.');
            limpiarImagen();
        };

        reader.readAsDataURL(file);
    });
}
