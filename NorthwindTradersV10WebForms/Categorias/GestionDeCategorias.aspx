<%@ Page Title="Gestión de categorías" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GestionDeCategorias.aspx.cs" Inherits="NorthwindTradersV10WebForms.Categorias.GestionDeCategorias" %>

<%@ Register Src="~/Controles/Paginacion.ascx" TagPrefix="uc" TagName="Paginacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h5 class="mb-0">
                    <i class="bi bi-tags me-2"></i>
                    Gestión de categorías
                </h5>
            </div>
            <div class="card-body">

        <asp:UpdatePanel
            ID="upCategorias"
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
                            Buscar categorías

                        </button>

                    </div>

                    <!-- Mensaje inicial -->
                    <div id="panelMensajeBusqueda" class="card-body">

                        <div class="alert alert-info mb-0">

                            <i class="bi bi-info-circle me-2"></i>

                            Seleccione buscar categorías para proporcionar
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

                                    <label for="<%= txtCategoryName.ClientID %>"
                                        class="form-label small">
                                        Categoría
                                    </label>

                                    <asp:TextBox
                                        ID="txtCategoryName"
                                        runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="15" />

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
                        ID="btnNuevaCategoria"
                        runat="server"
                        CssClass="btn btn-primary btn-sm"
                        CausesValidation="false"
                        OnClick="btnNuevaCategoria_Click"
                        ToolTip="Nueva categoría">

                        <i class="bi bi-plus-circle"></i>

                        <span class="d-none d-md-inline">
                            Nueva categoría
                        </span>

                    </asp:LinkButton>

                </div>

                <!-- Paginación superior -->
                <uc:Paginacion ID="paginacionSuperior" runat="server" />

                <h4 class="mb-0 encabezado-tablas">
                    <i class="bi bi-tags me-2"></i>
                    Categorías
                </h4>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvCategorias"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered table-striped"
                        GridLines="None"
                        DataKeyNames="CategoryID"
                        HeaderStyle-CssClass="encabezado-tabla"
                        EmptyDataText="No se encontraron categorías."
                        EmptyDataRowStyle-CssClass="text-center text-muted"
                        OnRowCommand="gvCategorias_RowCommand">

                        <Columns>

                            <asp:TemplateField
                                HeaderText="Imagen"
                                HeaderStyle-CssClass="text-center">

                                <ItemTemplate>

                                    <div class="text-center">

                                        <asp:Image
                                            ID="imgCategoria"
                                            runat="server"
                                            ImageUrl='<%# NorthwindTradersV10Common.ImagenHelper.ObtenerImagenCategoria((byte[])Eval("Picture")) %>'
                                            CssClass="rounded"
                                            AlternateText="Imagen de la categoría"
                                            Style="max-width:60px; max-height:60px; width:auto; height:auto;" />

                                    </div>

                                </ItemTemplate>

                                <ItemStyle
                                    HorizontalAlign="Center"
                                    VerticalAlign="Middle" />

                            </asp:TemplateField>

                            <asp:BoundField
                                DataField="CategoryID"
                                HeaderText="ID"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-VerticalAlign="Middle"
                                ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField
                                DataField="CategoryName"
                                HeaderText="Categoría"
                                ItemStyle-VerticalAlign="Middle" />

                            <asp:BoundField
                                DataField="Description"
                                HeaderText="Descripción"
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
                                            CommandArgument='<%# Eval("CategoryID") %>'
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
                                            CommandArgument='<%# Eval("CategoryID") %>'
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
                                            CommandArgument='<%# Eval("CategoryID") %>'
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
