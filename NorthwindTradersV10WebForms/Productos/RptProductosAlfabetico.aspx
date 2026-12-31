<%@ Page Title="Reporte de productos en orden alfabético"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RptProductosAlfabetico.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Productos.RptProductosAlfabetico" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h5 class="mb-0">
                    <i class="bi bi-boxes me-2"></i>
                    Reporte de productos en orden alfabético
                </h5>
            </div>
            <div class="card-body">

        <div class="mb-3">

            <a href="RptProductosAlfabetico.aspx?formato=EXCEL"
                class="btn btn-sm btn-success"
                data-no-overlay="true">

                <i class="bi bi-file-earmark-excel"></i>
                <span class="d-none d-md-inline">Excel</span>
            </a>

            <a href="RptProductosAlfabetico.aspx?formato=WORD"
                class="btn btn-sm btn-primary"
                data-no-overlay="true">

                <i class="bi bi-file-earmark-word"></i>
                <span class="d-none d-md-inline">Word</span>
            </a>

        </div>

        <iframe
            id="visorReporte"
            src="RptProductosAlfabetico.aspx?formato=PDF"
            class="w-100"
            style="height: 600px; border: 1px solid #ccc;">
        </iframe>

    </div>
    </div>
    </div>
</asp:Content>