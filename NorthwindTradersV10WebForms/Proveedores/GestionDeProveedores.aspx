<%@ Page Title="Gestión de proveedores" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GestionDeProveedores.aspx.cs" Inherits="NorthwindTradersV10WebForms.Proveedores.GestionDeProveedores" %>

<%@ Register Src="~/Controles/Paginacion.ascx" TagPrefix="uc" TagName="Paginacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h5 class="mb-0">
                    <i class="bi bi-file-person me-2"></i>
                    Gestión de proveedores
                </h5>
            </div>
            <div class="card-body">

        <asp:UpdatePanel
            ID="upProveedores"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>

                <asp:HiddenField ID="hfPanelBusquedaAbierto" runat="server"
                    Value="false" />

                <asp:HiddenField ID="hfBusquedaRealizada" runat="server"
                    Value="false" />

                <div id="configuracionControlBusqueda"
                    hidden
                    data-panel-busqueda="panelBusqueda"
                    data-panel-mensaje="panelMensajeBusqueda"
                    data-hf-panel-abierto="<%= hfPanelBusquedaAbierto.ClientID %>"
                    data-hf-busqueda-realizada="<%= hfBusquedaRealizada.ClientID %>"
                    data-btn-buscar="<%= btnBuscar.ClientID %>"
                    data-btn-limpiar="<%= btnLimpiar.ClientID %>">
                </div>

                <div id="divMensajeBusqueda" runat="server"
                    visible="false"
                    class="alert alert-danger alert-dismissible fade show"
                    role="alert">

                    <i class="bi bi-exclamation-triangle-fill me-2"></i>

                    <asp:Literal ID="litMensajeBusqueda" runat="server" />

                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="alert"
                        aria-label="Cerrar">
                    </button>

                </div>

                <!-- Panel de búsqueda -->
                <div class="card mb-4">

                    <div class="card-header pestaña-buscar">

                        <button
                            class="btn btn-link text-decoration-none p-0"
                            type="button"
                            data-bs-toggle="collapse"
                            data-bs-target="#panelBusqueda"
                            aria-expanded="false"
                            aria-controls="panelBusqueda">

                            <i class="bi bi-search me-2"></i>
                            Buscar proveedores

                        </button>

                    </div>

                    <!-- Mensaje inicial -->
                    <div id="panelMensajeBusqueda" class="card-body">

                        <div class="alert alert-info mb-0">

                            <i class="bi bi-info-circle me-2"></i>

                            Seleccione buscar proveedores para proporcionar
                            los criterios de búsqueda.

                        </div>

                    </div>

                    <div id="panelBusqueda" class="collapse">

                        <div class="card-body">

                            <div class="row g-3">

                                <div class="col-md-3">

                                    <label for="<%= txtIdIni.ClientID %>"
                                        class="form-label small">
                                        ID inicial
                                    </label>

                                    <asp:TextBox
                                        ID="txtIdIni"
                                        runat="server"
                                        CssClass="form-control form-control-sm js-id-inicial"
                                        TextMode="Number" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtIdFin.ClientID %>"
                                        class="form-label small">
                                        ID final
                                    </label>

                                    <asp:TextBox
                                        ID="txtIdFin"
                                        runat="server"
                                        CssClass="form-control form-control-sm js-id-final"
                                        TextMode="Number" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtCompanyName.ClientID %>"
                                        class="form-label small">
                                        Nombre de compañía
                                    </label>

                                    <asp:TextBox
                                        ID="txtCompanyName"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="40" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtContactName.ClientID %>"
                                        class="form-label small">
                                        Nombre de contacto
                                    </label>

                                    <asp:TextBox
                                        ID="txtContactName"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="30" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtAddress.ClientID %>"
                                        class="form-label small">
                                        Domicilio
                                    </label>

                                    <asp:TextBox
                                        ID="txtAddress"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="60" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtCity.ClientID %>"
                                        class="form-label small">
                                        Ciudad
                                    </label>

                                    <asp:TextBox
                                        ID="txtCity"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="15" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtRegion.ClientID %>"
                                        class="form-label small">
                                        Región
                                    </label>

                                    <asp:TextBox
                                        ID="txtRegion"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="15" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtPostalCode.ClientID %>"
                                        class="form-label small">
                                        Código postal
                                    </label>

                                    <asp:TextBox
                                        ID="txtPostalCode"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="10" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= ddlCountry.ClientID %>"
                                        class="form-label small">
                                        País
                                    </label>

                                    <asp:DropDownList
                                        ID="ddlCountry"
                                        runat="server"
                                        CssClass="form-select form-select-sm">
                                    </asp:DropDownList>

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtPhone.ClientID %>"
                                        class="form-label small">
                                        Teléfono
                                    </label>

                                    <asp:TextBox
                                        ID="txtPhone"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="24" />

                                </div>

                                <div class="col-md-3">

                                    <label for="<%= txtFax.ClientID %>"
                                        class="form-label small">
                                        Fax
                                    </label>

                                    <asp:TextBox
                                        ID="txtFax"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="24" />

                                </div>

                                <div class="col-md-3 d-flex align-items-end gap-2">

                                    <asp:LinkButton
                                        ID="btnBuscar"
                                        runat="server"
                                        CssClass="btn btn-primary btn-sm"
                                        CausesValidation="false"
                                        OnClick="btnBuscar_Click"
                                        ToolTip="Buscar">

                                        <i class="bi bi-search"></i>

                                        <span class="d-none d-lg-inline">
                                            Buscar
                                        </span>

                                    </asp:LinkButton>

                                    <asp:LinkButton
                                        ID="btnLimpiar"
                                        runat="server"
                                        CssClass="btn btn-outline-secondary btn-sm"
                                        CausesValidation="false"
                                        OnClick="btnLimpiar_Click"
                                        ToolTip="Limpiar">

                                        <i class="bi bi-eraser"></i>

                                        <span class="d-none d-lg-inline">
                                            Limpiar
                                        </span>

                                    </asp:LinkButton>

                                </div>

                            </div>

                        </div>

                    </div>

                </div>

                <!-- Acciones -->
                <div class="d-flex justify-content-start mb-3">

                    <asp:LinkButton
                        ID="btnNuevoProveedor"
                        runat="server"
                        CssClass="btn btn-primary btn-sm"
                        CausesValidation="false"
                        OnClick="btnNuevoProveedor_Click"
                        ToolTip="Nuevo proveedor">

                        <i class="bi bi-plus-circle"></i>

                        <span class="d-none d-md-inline">
                            Nuevo proveedor
                        </span>

                    </asp:LinkButton>

                </div>

                <!-- Paginación superior -->
                <uc:Paginacion ID="paginacionSuperior" runat="server" />

                <h4 class="mb-0 encabezado-tablas">
                    <i class="bi bi-file-person me-2"></i>
                    Proveedores
                </h4>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvProveedores"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered table-striped"
                        GridLines="None"
                        DataKeyNames="SupplierID"
                        HeaderStyle-CssClass="encabezado-tabla"
                        EmptyDataText="No se encontraron proveedores."
                        EmptyDataRowStyle-CssClass="text-center text-muted"
                        OnRowCommand="gvProveedores_RowCommand">

                        <Columns>

                            <asp:BoundField
                                DataField="SupplierID"
                                HeaderText="ID"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-VerticalAlign="Middle"
                                ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField
                                DataField="CompanyName"
                                HeaderText="Nombre de compañía"
                                ItemStyle-VerticalAlign="Middle" />

                            <asp:BoundField
                                DataField="Country"
                                HeaderText="País"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" />

                            <asp:TemplateField
                                HeaderText="Acciones"
                                HeaderStyle-CssClass="text-center">

                                <ItemTemplate>

                                    <div class="d-flex justify-content-center gap-2 flex-nowrap">

                                        <asp:LinkButton
                                            ID="btnConsultar"
                                            runat="server"
                                            CssClass="btn btn-sm btn-success me-1 text-nowrap"
                                            CausesValidation="false"
                                            CommandName="Consultar"
                                            CommandArgument='<%# Eval("SupplierID") %>'
                                            ToolTip="Consultar">

                                            <i class="bi bi-eye"></i>

                                            <span class="d-none d-lg-inline">
                                                Consultar
                                            </span>

                                        </asp:LinkButton>

                                        <asp:LinkButton
                                            ID="btnEditar"
                                            runat="server"
                                            CssClass="btn btn-sm btn-warning me-1 text-nowrap"
                                            CausesValidation="false"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("SupplierID") %>'
                                            ToolTip="Editar">

                                            <i class="bi bi-pencil"></i>

                                            <span class="d-none d-lg-inline">
                                                Editar
                                            </span>

                                        </asp:LinkButton>

                                        <asp:LinkButton
                                            ID="btnEliminar"
                                            runat="server"
                                            CssClass="btn btn-sm btn-danger me-1 text-nowrap"
                                            CausesValidation="false"
                                            CommandName="Eliminar"
                                            CommandArgument='<%# Eval("SupplierID") %>'
                                            ToolTip="Eliminar">

                                            <i class="bi bi-trash"></i>

                                            <span class="d-none d-lg-inline">
                                                Eliminar
                                            </span>

                                        </asp:LinkButton>

                                    </div>

                                </ItemTemplate>

                                <ItemStyle
                                    HorizontalAlign="Center"
                                    VerticalAlign="Middle" />

                            </asp:TemplateField>

                        </Columns>

                        <HeaderStyle CssClass="encabezado-tabla" />

                    </asp:GridView>

                </div>

                <!-- Paginación inferior -->
                <uc:Paginacion ID="paginacionInferior" runat="server" />

            </ContentTemplate>

            <Triggers>

                <asp:AsyncPostBackTrigger
                    ControlID="btnBuscar"
                    EventName="Click" />

                <asp:AsyncPostBackTrigger
                    ControlID="btnLimpiar"
                    EventName="Click" />

            </Triggers>

        </asp:UpdatePanel>

    </div>
    </div>
    </div>
    <script src="<%: ResolveUrl("~/Scripts/validacion-rango-ids.js") %>"></script>
    <script src="<%: ResolveUrl("~/Scripts/control-busqueda.js") %>"></script>

</asp:Content>
