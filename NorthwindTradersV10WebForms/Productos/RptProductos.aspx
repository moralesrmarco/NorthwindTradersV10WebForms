<%@ Page Title="Reporte de Productos"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RptProductos.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Productos.RptProductos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h5 class="mb-0">
                    <i class="bi bi-boxes me-2"></i>
                    Reporte de Productos
                </h5>
            </div>
            <div class="card-body">


        <asp:HiddenField ID="hfPestanaActiva"
            runat="server"
            Value="#todos" />

        <ul class="nav nav-tabs" id="tabsReporte">

            <li class="nav-item">
                <button type="button"
                    class="nav-link active"
                    data-bs-toggle="tab"
                    data-bs-target="#todos">
                    Imprimir todos los productos
                </button>
            </li>

            <li class="nav-item">
                <button type="button"
                    class="nav-link"
                    data-bs-toggle="tab"
                    data-bs-target="#buscar">
                    Buscar un producto
                </button>
            </li>

        </ul>

        <div class="tab-content border border-top-0 p-3">

            <%-- PESTAÑA TODOS --%>
            <div class="tab-pane fade show active small" id="todos">

                <div class="row">

                    <div class="col-md-4 mb-3">
                        <label class="form-label">Ordenar por</label>

                        <asp:DropDownList ID="ddlOrdenTodos"
                            runat="server"
                            CssClass="form-select form-select-sm">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="form-label">Orden</label>

                        <asp:DropDownList ID="ddlDireccionTodos"
                            runat="server"
                            CssClass="form-select form-select-sm">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-4 mb-3 d-flex align-items-end">
                        <button type="button"
                            class="btn btn-sm btn-primary"
                            data-formato="PDF"
                            data-pestana="#todos">
                            <i class="bi bi-printer"></i>
                            <span class="d-none d-md-inline"> Imprimir todos</span>
                        </button>
                    </div>

                </div>

                <div class="mt-2">

                    <button type="button"
                        class="btn btn-sm btn-success"
                        data-formato="EXCEL"
                        data-pestana="#todos">
                        <i class="bi bi-file-earmark-excel"></i>
                        <span class="d-none d-md-inline"> Excel</span>
                    </button>

                    <button type="button"
                        class="btn btn-sm btn-primary"
                        data-formato="WORD"
                        data-pestana="#todos">
                        <i class="bi bi-file-earmark-word"></i>
                        <span class="d-none d-md-inline"> Word</span>
                    </button>

                </div>

            </div>

            <%-- PESTAÑA BUSCAR --%>
            <div class="tab-pane fade small" id="buscar">

                <div class="row mb-3">

                    <div class="col-md-6 col-lg-2 mb-3">
                        <label class="form-label">ID inicial</label>

                        <asp:TextBox ID="txtIdIni"
                            runat="server"
                            CssClass="form-control form-control-sm js-id-inicial"
                            TextMode="Number" min="1" />
                    </div>

                    <div class="col-md-6 col-lg-2 mb-3">
                        <label class="form-label">ID final</label>

                        <asp:TextBox ID="txtIdFin"
                            runat="server"
                            CssClass="form-control form-control-sm js-id-final"
                            TextMode="Number" min="1" />
                    </div>

                    <div class="col-md-12 col-lg-4 mb-3">
                        <label class="form-label">Producto</label>

                        <asp:TextBox ID="txtProducto"
                            runat="server"
                            CssClass="form-control form-control-sm"
                            MaxLength="40" />
                    </div>

                    <div class="col-md-6 col-lg-2 mb-3">
                        <label class="form-label">Categoría</label>

                        <asp:DropDownList ID="ddlCategoria"
                            runat="server"
                            CssClass="form-select form-select-sm">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-6 col-lg-2 mb-3">
                        <label class="form-label">Proveedor</label>

                        <asp:DropDownList ID="ddlProveedor"
                            runat="server"
                            CssClass="form-select form-select-sm">
                        </asp:DropDownList>
                    </div>

                </div>

                <div class="row">

                    <div class="col-md-4 mb-3">
                        <label class="form-label">Ordenado por</label>

                        <asp:DropDownList ID="ddlOrdenBuscar"
                            runat="server"
                            CssClass="form-select form-select-sm">
                        </asp:DropDownList>
                    </div>

                    <div class="col-md-4 mb-3">
                        <label class="form-label">Orden</label>

                        <asp:DropDownList ID="ddlDireccionBuscar"
                            runat="server"
                            CssClass="form-select form-select-sm">
                        </asp:DropDownList>
                    </div>

                </div>

                <div class="mt-2">

                    <button type="button"
                        class="btn btn-sm btn-primary"
                        data-formato="PDF"
                        data-pestana="#buscar">
                        <i class="bi bi-printer"></i>
                        <span class="d-none d-md-inline"> Imprimir</span>
                    </button>

                    <button type="button"
                        class="btn btn-sm btn-outline-secondary"
                        id="btnLimpiar">
                        <i class="bi bi-eraser"></i>
                        <span class="d-none d-md-inline"> Limpiar</span>
                    </button>

                </div>

                <div class="mt-3">

                    <button type="button"
                        class="btn btn-sm btn-success"
                        data-formato="EXCEL"
                        data-pestana="#buscar">
                        <i class="bi bi-file-earmark-excel"></i>
                        <span class="d-none d-md-inline"> Excel</span>
                    </button>

                    <button type="button"
                        class="btn btn-sm btn-primary"
                        data-formato="WORD"
                        data-pestana="#buscar">
                        <i class="bi bi-file-earmark-word"></i>
                        <span class="d-none d-md-inline"> Word</span>
                    </button>

                </div>

            </div>

        </div>

        <br />

        <iframe id="visorReporte"
            class="w-100"
            style="height: 600px; border: 1px solid #ccc;">
        </iframe>

    </div>

</div>
</div>

    <script>
        (function () {

            const rutaReporte = '<%= ResolveUrl("~/Productos/RptProductos.aspx") %>';

            const hfPestana = document.getElementById(
                '<%= hfPestanaActiva.ClientID %>');

            const idIni = document.getElementById(
                '<%= txtIdIni.ClientID %>');

            const idFin = document.getElementById(
                '<%= txtIdFin.ClientID %>');

            const producto = document.getElementById(
                '<%= txtProducto.ClientID %>');

            const categoria = document.getElementById(
                '<%= ddlCategoria.ClientID %>');

            const proveedor = document.getElementById(
                '<%= ddlProveedor.ClientID %>');

            const ordenTodos = document.getElementById(
                '<%= ddlOrdenTodos.ClientID %>');

            const direccionTodos = document.getElementById(
                '<%= ddlDireccionTodos.ClientID %>');

            const ordenBuscar = document.getElementById(
                '<%= ddlOrdenBuscar.ClientID %>');

            const direccionBuscar = document.getElementById(
                '<%= ddlDireccionBuscar.ClientID %>');

            const visor = document.getElementById('visorReporte');

            document.querySelectorAll('[data-bs-toggle="tab"]').forEach(
                function(tab) {

                    tab.addEventListener('shown.bs.tab', function() {
                        hfPestana.value = this.dataset.bsTarget;
                    });

                });

            document.querySelectorAll('[data-formato]').forEach(
                function(boton) {

                    boton.addEventListener('click', function() {

                        const formato = this.dataset.formato;
                        const pestana = this.dataset.pestana;
                        const parametros = new URLSearchParams();

                        parametros.set('formato', formato);
                        parametros.set('pestana', pestana);

                        if (pestana === '#todos') {

                            parametros.set(
                                'ordenadoPor',
                                ordenTodos.value);

                            parametros.set(
                                'ascDesc',
                                direccionTodos.value);

                        } else {

                            parametros.set('idIni', idIni.value);
                            parametros.set('idFin', idFin.value);
                            parametros.set('producto', producto.value);
                            parametros.set('categoria', categoria.value);
                            parametros.set('proveedor', proveedor.value);

                            parametros.set(
                                'ordenadoPor',
                                ordenBuscar.value);

                            parametros.set(
                                'ascDesc',
                                direccionBuscar.value);
                        }

                        const url = rutaReporte + '?' + parametros.toString();

                        if (formato === 'PDF') {

                            if (window.innerWidth <= 768) {
                                window.open(url, '_blank');
                            } else {
                                visor.src = url;
                            }

                        } else {

                            window.location.href = url;

                        }

                    });

                });

            document.getElementById('btnLimpiar').addEventListener(
                'click',
                function() {

                    idIni.value = '';
                    idFin.value = '';
                    producto.value = '';

                    categoria.selectedIndex = 0;
                    proveedor.selectedIndex = 0;

                    ordenBuscar.selectedIndex = 0;
                    direccionBuscar.value = 'ASC';

                });

        })();
    </script>

</asp:Content>