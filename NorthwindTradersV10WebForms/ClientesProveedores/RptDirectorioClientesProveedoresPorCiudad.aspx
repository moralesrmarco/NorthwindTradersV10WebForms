<%@ Page Title="Directorio de clientes y proveedores por ciudad"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="RptDirectorioClientesProveedoresPorCiudad.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.ClientesProveedores.RptDirectorioClientesProveedoresPorCiudad" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-geo-alt-fill me-2"></i>
                <asp:Label ID="lblTituloDirectorio"
                    runat="server"
                    Text="Directorio de clientes y proveedores por ciudad" />
            </h5>
        </div>

        <div class="card-body">
            <div class="row mb-3">
                <div class="col-md-12">
                    <h6 class="fw-bold">
                        <i class="bi bi-funnel-fill me-2"></i>
                        Criterios del reporte:
                    </h6>
                </div>
            </div>
            <!-- Criterios del reporte -->
            <div class="row align-items-end mb-3">

                <div class="col-lg-5 mb-2 mb-md-0">

                    <label for="<%= cboCiudadPais.ClientID %>"
                        class="form-label fw-bold small">
                        <i class="bi bi-building me-1"></i>
                        Buscar por ciudad:
                    </label>

                    <asp:DropDownList ID="cboCiudadPais"
                        runat="server"
                        CssClass="form-select form-select-sm">
                    </asp:DropDownList>

                </div>

                <div class="col-lg-7">

                    <div class="filtros-ciudad">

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

                </div>

            </div>

            <!-- Mensaje de validación -->
            <asp:Label ID="lblMensaje"
                runat="server"
                Visible="false"
                CssClass="alert alert-warning d-block mb-3">
            </asp:Label>

            <!-- Resultados del reporte -->
            <asp:Panel ID="pnlResultados"
                runat="server"
                Visible="false">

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

                <iframe id="visorReporte"
                    runat="server"
                    class="visor-reporte"
                    width="100%"
                    height="600"
                    style="border:1px solid #ccc;">
                </iframe>

            </asp:Panel>

            <!-- Mensaje inicial -->
            <asp:Panel ID="pnlMensajeInicial"
                runat="server">

                <div class="alert alert-info mb-0">
                    Seleccione la ciudad, clientes y/o proveedores y haga clic en aplicar.
                </div>

            </asp:Panel>

        </div>

    </div>

    <script src="<%= ResolveUrl("~/Scripts/visor-reportes.js") %>"></script>

</asp:Content>
