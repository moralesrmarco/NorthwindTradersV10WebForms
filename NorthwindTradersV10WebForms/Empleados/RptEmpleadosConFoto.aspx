<%@ Page Title="Reporte de empleados con fotografía" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RptEmpleadosConFoto.aspx.cs" Inherits="NorthwindTradersV10WebForms.Empleados.RptEmpleadosConFoto" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-printer-fill me-2"></i>
                Reporte de empleados con fotografía
            </h5>
        </div>

        <div class="card-body">


            <%-- Botones de exportación --%>
            <div class="mb-3">

                <a href="<%= ResolveUrl("~/Empleados/RptEmpleadosConFoto.aspx?formato=EXCEL") %>"
                    class="btn btn-sm btn-success"
                    title="Exportar a Excel">
                    <i class="bi bi-file-earmark-excel"></i>
                    <span class="d-none d-md-inline"> Excel</span>
                </a>

                <a href="<%= ResolveUrl("~/Empleados/RptEmpleadosConFoto.aspx?formato=WORD") %>"
                    class="btn btn-sm btn-primary"
                    title="Exportar a Word">
                    <i class="bi bi-file-earmark-word"></i>
                    <span class="d-none d-md-inline"> Word</span>
                </a>

            </div>

            <%-- Visor PDF --%>
            <iframe id="visorReporte"
                class="visor-reporte"
                data-report-src="<%= ResolveUrl("~/Empleados/RptEmpleadosConFoto.aspx?formato=PDF") %>"
                width="100%"
                height="700"
                style="border:1px solid #ccc;">
            </iframe>

        </div>

    </div>

    <%-- JavaScript reutilizable --%>
    <script src="<%= ResolveUrl("~/Scripts/visor-reportes.js") %>"></script>

</asp:Content>
