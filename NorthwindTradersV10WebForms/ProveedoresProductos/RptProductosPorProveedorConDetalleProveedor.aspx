<%@ Page Title="Reporte de productos por proveedor con detalle del proveedor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RptProductosPorProveedorConDetalleProveedor.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.ProveedoresProductos.RptProductosPorProveedorConDetalleProveedor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-printer-fill me-2"></i>
                Reporte de productos por proveedor con detalle del proveedor
            </h5>
        </div>

        <div class="card-body">

            <div class="mb-3">

                <a href="RptProductosPorProveedorConDetalleProveedor.aspx?formato=EXCEL"
                    class="btn btn-sm btn-success"
                    title="Exportar a Excel">
                    <i class="bi bi-file-earmark-excel"></i>
                    <span class="d-none d-md-inline"> Excel</span>
                </a>

                <a href="RptProductosPorProveedorConDetalleProveedor.aspx?formato=WORD"
                    class="btn btn-sm btn-primary"
                    title="Exportar a Word">
                    <i class="bi bi-file-earmark-word"></i>
                    <span class="d-none d-md-inline"> Word</span>
                </a>

            </div>

            <iframe class="visor-reporte"
                data-report-src="<%= ResolveUrl("~/ProveedoresProductos/RptProductosPorProveedorConDetalleProveedor.aspx?formato=PDF") %>"
                width="100%"
                height="700"
                style="border: 1px solid #ccc;">
            </iframe>

            <script src="<%= ResolveUrl("~/Scripts/visor-reportes.js") %>"></script>

        </div>

    </div>

</asp:Content>
