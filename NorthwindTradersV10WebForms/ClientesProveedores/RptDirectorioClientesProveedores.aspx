<%@ Page Title="Directorio de clientes y proveedores"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RptDirectorioClientesProveedores.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.ClientesProveedores.RptDirectorioClientesProveedores" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-printer-fill me-2"></i>
                Directorio de clientes y proveedores
            </h5>
        </div>

        <div class="card-body">

            <%-- Filtros del reporte --%>

            <div class="mb-3 filtros-directorio">

                <h6 class="fw-bold mb-2">
                    <i class="bi bi-funnel-fill me-2"></i>
                    Criterios del reporte:
                </h6>

                <div class="opcion-filtro">
                    <asp:CheckBox ID="chkMostrarClientes"
                        runat="server"
                        CssClass="checkbox-directorio" />

                    <asp:Label ID="lblMostrarClientes"
                        runat="server"
                        AssociatedControlID="chkMostrarClientes"
                        CssClass="small"
                        Text="Mostrar clientes" />
                </div>

                <div class="opcion-filtro">
                    <asp:CheckBox ID="chkMostrarProveedores"
                        runat="server"
                        CssClass="checkbox-directorio" />

                    <asp:Label ID="lblMostrarProveedores"
                        runat="server"
                        AssociatedControlID="chkMostrarProveedores"
                        CssClass="small"
                        Text="Mostrar proveedores" />
                </div>

                <asp:LinkButton ID="btnAplicar"
                    runat="server"
                    CssClass="btn btn-primary btn-sm"
                    OnClick="btnAplicar_Click"
                    CausesValidation="false">
                    <i class="bi bi-check-square"></i>
                    <span class="d-none d-md-inline"> Aplicar</span>
                </asp:LinkButton>

            </div>

            <%-- Resultados del reporte --%>
            <asp:Panel ID="pnlResultados" runat="server" Visible="false">

                <%-- Botones de exportación --%>
                <div class="mb-3">

                    <asp:HyperLink ID="lnkExcel"
                        runat="server"
                        CssClass="btn btn-sm btn-success"
                        ToolTip="Exportar a Excel">
                        <i class="bi bi-file-earmark-excel"></i>
                        <span class="d-none d-md-inline"> Excel</span>
                    </asp:HyperLink>

                    <asp:HyperLink ID="lnkWord"
                        runat="server"
                        CssClass="btn btn-sm btn-primary"
                        ToolTip="Exportar a Word">
                        <i class="bi bi-file-earmark-word"></i>
                        <span class="d-none d-md-inline"> Word</span>
                    </asp:HyperLink>

                </div>

                <%-- Visor PDF --%>
                <iframe id="visorReporte"
                    class="visor-reporte"
                    runat="server"
                    width="100%"
                    height="600"
                    style="border:1px solid #ccc;">
                </iframe>

            </asp:Panel>

            <%-- Mensaje inicial --%>
            <asp:Panel ID="pnlMensajeInicial" runat="server">

                <div class="alert alert-info mb-0">
                    Seleccione clientes y/o proveedores y haga clic en aplicar.
                </div>

            </asp:Panel>

        </div>

    </div>

    <script src="<%= ResolveUrl("~/Scripts/visor-reportes.js") %>"></script>

</asp:Content>
