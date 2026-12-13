<%@ Page Title="Reporte de empleados con fotografía" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RptEmpleadosConFoto2.aspx.cs" Inherits="NorthwindTradersV10WebForms.Empleados.RptEmpleadosConFoto2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2 class="mb-4">Reporte de empleados con fotografía</h2>

    <div class="mb-3">

        <a href="<%= ResolveUrl("~/Empleados/RptEmpleadosConFoto2.aspx?formato=EXCEL") %>"
            class="btn btn-sm btn-success"
            title="Exportar a Excel">
            <i class="bi bi-file-earmark-excel"></i>
            <span class="d-none d-md-inline"> Excel</span>
        </a>

        <a href="<%= ResolveUrl("~/Empleados/RptEmpleadosConFoto2.aspx?formato=WORD") %>"
            class="btn btn-sm btn-primary"
            title="Exportar a Word">
            <i class="bi bi-file-earmark-word"></i>
            <span class="d-none d-md-inline"> Word</span>
        </a>

    </div>

    <iframe id="visorReporte"
        class="visor-reporte"
        data-report-src="<%= ResolveUrl("~/Empleados/RptEmpleadosConFoto2.aspx?formato=PDF") %>"
        width="100%"
        height="700"
        style="border:1px solid #ccc;">
    </iframe>

    <script src="<%= ResolveUrl("~/Scripts/visor-reportes.js") %>"></script>

</asp:Content>
