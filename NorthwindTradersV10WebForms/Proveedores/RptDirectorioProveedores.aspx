<%@ Page Title="Reporte directorio de proveedores"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RptDirectorioProveedores.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Proveedores.RptDirectorioProveedores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-printer-fill me-2"></i>
                Reporte directorio de proveedores
            </h5>
        </div>

        <div class="card-body">

            <div class="mb-3">

                <a href="RptDirectorioProveedores.aspx?formato=EXCEL"
                    class="btn btn-sm btn-success"
                    title="Exportar a Excel">
                    <i class="bi bi-file-earmark-excel"></i>
                    <span class="d-none d-md-inline"> Excel</span>
                </a>

                <a href="RptDirectorioProveedores.aspx?formato=WORD"
                    class="btn btn-sm btn-primary"
                    title="Exportar a Word">
                    <i class="bi bi-file-earmark-word"></i>
                    <span class="d-none d-md-inline"> Word</span>
                </a>

            </div>

            <iframe class="visor-reporte"
                data-report-src="<%= ResolveUrl("~/Proveedores/RptDirectorioProveedores.aspx?formato=PDF") %>"
                width="100%"
                height="700"
                style="border: 1px solid #ccc;">
            </iframe>

        </div>

    </div>

    <script src="<%= ResolveUrl("~/Scripts/visor-reportes.js") %>"></script>

</asp:Content>
