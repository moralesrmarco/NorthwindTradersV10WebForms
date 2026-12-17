<%@ Page Title="Directorio de clientes y proveedores por país"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="DirectorioClientesProveedoresPorPais.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.ClientesProveedores.DirectorioClientesProveedoresPorPais" %>

<%@ Register Src="~/Controles/Paginacion.ascx"
    TagPrefix="uc"
    TagName="Paginacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-globe-americas me-2"></i>
                Directorio de clientes y proveedores por país
            </h5>
        </div>

        <div class="card-body">

            <asp:UpdatePanel ID="upDirectorio"
                runat="server"
                UpdateMode="Conditional">

                <ContentTemplate>

                    <!-- Criterios de consulta -->
                    <div class="row mb-3 align-items-center">
                        <div class="col-md-12">
                            <h6 class="fw-bold mb-0">
                                <i class="bi bi-funnel-fill me-2"></i>
                                Criterios de consulta:
                            </h6>
                        </div>
                    </div>

                    <div class="row mb-3 align-items-end">

                        <div class="col-lg-4 mb-2">
                            <asp:Label ID="lblPais"
                                runat="server"
                                AssociatedControlID="ddlPais"
                                CssClass="form-label fw-semibold"
                                Text="País:" />

                            <asp:DropDownList ID="ddlPais"
                                runat="server"
                                CssClass="form-select form-select-sm" />
                        </div>

                        <div class="col-lg-3 d-flex align-items-end pb-1 mb-2">
                            <asp:CheckBox ID="chkMostrarClientes"
                                runat="server"
                                CssClass="form-check"
                                Text="Mostrar clientes"
                                Checked="true" />
                        </div>

                        <div class="col-lg-3 d-flex align-items-end pb-1 mb-2">
                            <asp:CheckBox ID="chkMostrarProveedores"
                                runat="server"
                                CssClass="form-check"
                                Text="Mostrar proveedores"
                                Checked="true" />
                        </div>

                        <div class="col-lg-2 d-flex align-items-end pb-1 mb-2">
                            <asp:LinkButton ID="btnAplicar"
                                runat="server"
                                CssClass="btn btn-primary btn-sm"
                                OnClick="btnAplicar_Click">
                                <i class="bi bi-check-square me-1"></i>
                                <span class="d-none d-lg-inline">Aplicar</span>
                            </asp:LinkButton>
                        </div>

                    </div>

                    <hr />

                    <!-- Mensajes -->
                    <asp:Panel ID="pnlMensaje"
                        runat="server"
                        Visible="false"
                        CssClass="alert alert-danger"
                        role="alert">

                        <i class="bi bi-exclamation-triangle-fill me-2"></i>

                        <asp:Label ID="lblMensaje"
                            runat="server" />

                    </asp:Panel>

                    <!-- Mensaje inicial -->
                    <asp:Panel ID="pnlInicial"
                        runat="server"
                        CssClass="alert alert-info mb-0">

                        <i class="bi bi-info-circle-fill me-2"></i>

                        Seleccione el país, los tipos de directorio que desea
                        consultar y haga clic en Aplicar.

                    </asp:Panel>

                    <!-- Resultados -->
                    <asp:Panel ID="pnlResultados"
                        runat="server"
                        Visible="false">

                        <div class="d-flex justify-content-between
                            align-items-center flex-wrap mb-3">

                            <h6 class="fw-bold mb-2">
                                <i class="bi bi-list-ul me-2"></i>
                                Resultados de la consulta
                            </h6>

                            <asp:Label ID="lblMensajeResultados"
                                runat="server"
                                CssClass="text-muted small mb-2" />

                        </div>

                        <!-- Paginación superior -->
                        <uc:Paginacion ID="paginacionSuperior"
                            runat="server" />

                        <div class="row">

                            <asp:Repeater ID="rptClientesProveedores"
                                runat="server">

                                <ItemTemplate>

                                    <div class="col-12 col-lg-6 mb-3">

                                        <div class="card h-100 border shadow-sm">

                                            <div class="card-header encabezado-usuario">

                                                <div class="d-flex w-100 align-items-center">

                                                    <h5 class="card-title mb-0">
                                                        <i class="bi bi-globe-americas me-2"></i>
                                                        <%#: Eval("Country") %>
                                                    </h5>

                                                    <span class="badge ms-auto
                                                        <%# Eval("Relation").ToString() == "Cliente"
                                                            ? "bg-primary"
                                                            : "bg-success" %>">

                                                        <%#: Eval("Relation") %>

                                                    </span>

                                                </div>

                                            </div>

                                            <div class="card-body">

                                                <p class="mb-2">
                                                    <i class="bi bi-globe-americas me-2"></i>
                                                    <strong>Ciudad:</strong>
                                                    <%#: Eval("City") %>
                                                </p>

                                                <p class="mb-2">
                                                    <i class="bi bi-building me-2"></i>
                                                    <strong>Compañía:</strong>
                                                    <%#: Eval("CompanyName") %>
                                                </p>

                                                <p class="mb-2">
                                                    <i class="bi bi-person-fill me-2"></i>
                                                    <strong>Contacto:</strong>
                                                    <%#: Eval("Contact") %>
                                                </p>

                                                <p class="mb-2">
                                                    <i class="bi bi-geo-alt-fill me-2"></i>
                                                    <strong>Dirección:</strong>
                                                    <%#: Eval("Address") %>
                                                </p>

                                                <p class="mb-2">
                                                    <i class="bi bi-globe-americas me-2"></i>
                                                    <strong>Región:</strong>
                                                    <%#: Eval("Region") %>
                                                </p>

                                                <p class="mb-2">
                                                    <i class="bi bi-mailbox-flag me-2"></i>
                                                    <strong>Código postal:</strong>
                                                    <%#: Eval("PostalCode") %>
                                                </p>

                                                <p class="mb-2">
                                                    <i class="bi bi-telephone-fill me-2"></i>
                                                    <strong>Teléfono:</strong>
                                                    <%#: Eval("Phone") %>
                                                </p>

                                                <p class="mb-0">
                                                    <i class="bi bi-printer-fill me-2"></i>
                                                    <strong>Fax:</strong>
                                                    <%#: Eval("Fax") %>
                                                </p>

                                            </div>

                                        </div>

                                    </div>

                                </ItemTemplate>

                            </asp:Repeater>

                        </div>

                        <!-- Paginación inferior -->
                        <uc:Paginacion ID="paginacionInferior"
                            runat="server" />

                    </asp:Panel>

                </ContentTemplate>

            </asp:UpdatePanel>

        </div>

    </div>

</asp:Content>
