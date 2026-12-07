document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.dropdown-submenu > .dropdown-toggle').forEach(function (enlace) {
        enlace.addEventListener('click', function (e) {
            e.preventDefault();
            e.stopPropagation();

            const submenu = this.nextElementSibling;
            submenu.classList.toggle('show');
        });
    });
    document.querySelectorAll('.dropdown').forEach(function (dropdown) {
        dropdown.addEventListener('hidden.bs.dropdown', function () {
            this.querySelectorAll('.dropdown-submenu .dropdown-menu.show').forEach(function (submenu) {
                submenu.classList.remove('show');
            });
        });
    });
});