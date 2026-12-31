<%@ Page Title="Gestión de productos" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="GestionDeProductos.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Productos.GestionDeProductos" %>

<%@ Register Src="~/Controles/Paginacion.ascx" TagPrefix="uc" TagName="Paginacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">
        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h5 class="mb-0">
                    <i class="bi bi-boxes me-2"></i>
                    Gestión de productos
                </h5>
            </div>
            <div class="card-body">

        <asp:UpdatePanel ID="upProductos" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

                <asp:HiddenField ID="hfPanelBusquedaAbierto" runat="server" Value="false" />
                <asp:HiddenField ID="hfBusquedaRealizada" runat="server" Value="false" />

                <div id="configuracionControlBusqueda"
                    data-panel-id="panelBusqueda"
                    data-mensaje-id="panelMensajeBusqueda"
                    data-mensaje-busqueda-id="<%= divMensajeBusqueda.ClientID %>"
                    data-hidden-panel-id="<%= hfPanelBusquedaAbierto.ClientID %>"
                    data-hidden-busqueda-id="<%= hfBusquedaRealizada.ClientID %>"
                    data-btn-buscar-id="<%= btnBuscar.ClientID %>"
                    data-btn-limpiar-id="<%= btnLimpiar.ClientID %>"
                    style="display:none;">
                </div>

                <%-- Mensaje de búsqueda --%>
                <div id="divMensajeBusqueda" runat="server"
                    class="alert alert-danger alert-dismissible fade show"
                    visible="false">
                    <i class="bi bi-exclamation-triangle-fill me-2"></i>
                    <asp:Literal ID="litMensajeBusqueda" runat="server" />
                    <button type="button"
                        class="btn-close"
                        data-bs-dismiss="alert"
                        aria-label="Cerrar">
                    </button>
                </div>

                <%-- Tarjeta de búsqueda --%>
                <div class="card mb-4">

                    <div class="card-header pestaña-buscar">
                        <button class="btn btn-link text-decoration-none p-0 w-100 text-start"
                            type="button"
                            data-bs-toggle="collapse"
                            data-bs-target="#panelBusqueda"
                            aria-expanded="false"
                            aria-controls="panelBusqueda">

                            <i class="bi bi-search me-2"></i>
                            Buscar productos

                            <i class="bi bi-chevron-down float-end"></i>
                        </button>
                    </div>

                    <!-- Mensaje inicial -->
                    <div id="panelMensajeBusqueda" class="card-body">

                        <div class="alert alert-info mb-0">

                            <i class="bi bi-info-circle me-2"></i>

                            Seleccione buscar productos para proporcionar
                            los criterios de búsqueda.

                        </div>

                    </div>

                    <div id="panelBusqueda" class="collapse">

                        <div class="card-body">

                            <div class="row g-3">

                                <%-- ID inicial --%>
                                <div class="col-md-6 col-lg-2">
                                    <label for="<%= txtIdIni.ClientID %>" class="form-label small">
                                        ID inicial
                                    </label>
                                    <asp:TextBox ID="txtIdIni" runat="server"
                                    CssClass="form-control form-control-sm js-id-inicial"
                                    TextMode="Number" 
                                    min="1"/>
                                </div>

                                <%-- ID final --%>
                                <div class="col-md-6 col-lg-2">
                                    <label for="<%= txtIdFin.ClientID %>" class="form-label small">
                                        ID final
                                    </label>
                                    <asp:TextBox ID="txtIdFin" runat="server"
                                        CssClass="form-control form-control-sm js-id-final"
                                        TextMode="Number" 
                                        min="1" />
                                </div>

                                <%-- Producto --%>
                                <div class="col-md-12 col-lg-4">
                                    <label for="<%= txtProducto.ClientID %>" class="form-label small">
                                        Nombre del producto
                                    </label>
                                    <asp:TextBox ID="txtProducto" runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="40" />
                                </div>

                                <%-- Categoría --%>
                                <div class="col-md-6 col-lg-2">
                                    <label for="<%= ddlCategoria.ClientID %>" class="form-label small">
                                        Categoría
                                    </label>
                                    <asp:DropDownList ID="ddlCategoria" runat="server"
                                        CssClass="form-select form-select-sm"
                                        AppendDataBoundItems="true">
                                    </asp:DropDownList>
                                </div>

                                <%-- Proveedor --%>
                                <div class="col-md-6 col-lg-2">
                                    <label for="<%= ddlProveedor.ClientID %>" class="form-label small">
                                        Proveedor
                                    </label>
                                    <asp:DropDownList ID="ddlProveedor" runat="server"
                                        CssClass="form-select form-select-sm"
                                        AppendDataBoundItems="true">
                                    </asp:DropDownList>
                                </div>

                            </div>

                            <%-- Botones de búsqueda --%>
                            <div class="mt-3 d-flex gap-2">

                                <asp:LinkButton ID="btnBuscar" runat="server"
                                    CssClass="btn btn-primary btn-sm"
                                    OnClick="btnBuscar_Click"
                                    CausesValidation="false">
                                    <i class="bi bi-search me-1"></i>
                                    Buscar
                                </asp:LinkButton>

                                <asp:LinkButton ID="btnLimpiar" runat="server"
                                    CssClass="btn btn-outline-secondary btn-sm"
                                    OnClick="btnLimpiar_Click"
                                    CausesValidation="false">
                                    <i class="bi bi-eraser me-1"></i>
                                    Limpiar
                                </asp:LinkButton>

                            </div>

                        </div>
                    </div>
                </div>

                <%-- Nuevo producto --%>
                <div class="d-flex justify-content-start mb-3">

                    <asp:LinkButton ID="btnNuevoProducto" runat="server"
                        CssClass="btn btn-primary btn-sm"
                        OnClick="btnNuevoProducto_Click"
                        CausesValidation="false">
                        <i class="bi bi-plus-circle me-1"></i>
                        <span class="d-none d-lg-inline">Nuevo producto</span>
                    </asp:LinkButton>

                </div>

                <%-- Paginación superior --%>
                <div class="mb-3">
                    <uc:Paginacion ID="paginacionSuperior" runat="server" />
                </div>

                <%-- Encabezado del listado --%>

                <h4 class="mb-0 encabezado-tablas">
                    <i class="bi bi-boxes me-2"></i>
                    Productos
                </h4>


                <%-- Tabla de productos --%>
                <div class="table-responsive">

                    <asp:GridView ID="gvProductos" runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-bordered table-striped"
                        HeaderStyle-CssClass="encabezado-tabla"
                        DataKeyNames="ProductID"
                        EmptyDataText="No se encontraron productos."
                        OnRowCommand="gvProductos_RowCommand">

                        <Columns>

                            <%-- ID --%>
                            <asp:BoundField DataField="ProductID"
                                HeaderText="ID"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-VerticalAlign="Middle"
                                ItemStyle-HorizontalAlign="Center" />

                            <%-- Producto --%>
                            <asp:BoundField DataField="ProductName"
                                HeaderText="Producto" 
                                ItemStyle-VerticalAlign="Middle" />


                            <%-- Precio --%>
                            <asp:BoundField DataField="UnitPrice"
                                HeaderText="Precio"
                                DataFormatString="{0:C2}"
                                HtmlEncode="false"
                                ItemStyle-HorizontalAlign="Right" 
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Existencias --%>
                            <asp:BoundField DataField="UnitsInStock"
                                HeaderText="Existencias"
                                DataFormatString="{0:N0}"
                                ItemStyle-HorizontalAlign="Center" 
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Estado --%>
                            <asp:TemplateField HeaderText="Estado"
                                ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                                <ItemTemplate>

                                    <span class='<%# Convert.ToBoolean(Eval("Discontinued"))
                                        ? "badge bg-danger"
                                        : "badge bg-success" %>'>

                                        <%# Convert.ToBoolean(Eval("Discontinued"))
                                            ? "Descontinuado"
                                            : "Activo" %>

                                    </span>

                                </ItemTemplate>
                            </asp:TemplateField>

                            <%-- Acciones --%>
                            <asp:TemplateField HeaderText="Acciones"
                                HeaderStyle-CssClass="text-center">

                                <ItemTemplate>

                                    <div class="d-flex justify-content-center gap-2 flex-nowrap">

                                        <asp:LinkButton ID="btnConsultar" runat="server"
                                            CssClass="btn btn-success btn-sm me-1 text-nowrap"
                                            CommandName="Consultar"
                                            CommandArgument='<%# Eval("ProductID") %>'
                                            CausesValidation="false"
                                            ToolTip="Consultar producto">

                                            <i class="bi bi-eye"></i>
                                            <span class="d-none d-lg-inline">Consultar</span>

                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnEditar" runat="server"
                                            CssClass="btn btn-warning btn-sm me-1 text-nowrap"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("ProductID") %>'
                                            CausesValidation="false"
                                            ToolTip="Editar producto">

                                            <i class="bi bi-pencil"></i>
                                            <span class="d-none d-lg-inline">Editar</span>

                                        </asp:LinkButton>

                                        <asp:LinkButton ID="btnEliminar" runat="server"
                                            CssClass="btn btn-danger btn-sm me-1 text-nowrap"
                                            CommandName="Eliminar"
                                            CommandArgument='<%# Eval("ProductID") %>'
                                            CausesValidation="false"
                                            ToolTip="Eliminar producto">

                                            <i class="bi bi-trash"></i>
                                            <span class="d-none d-lg-inline">Eliminar</span>

                                        </asp:LinkButton>

                                    </div>

                                </ItemTemplate>

                            </asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

                <%-- Paginación inferior --%>
                <div class="mt-3">
                    <uc:Paginacion ID="paginacionInferior" runat="server" />
                </div>

            </ContentTemplate>

            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnLimpiar" EventName="Click" />
            </Triggers>

        </asp:UpdatePanel>

    </div>
    </div>
    </div>

    <script src="<%= ResolveUrl("~/Scripts/validacion-rango-ids.js") %>"></script>
    <script src="<%= ResolveUrl("~/Scripts/control-busqueda-productos.js") %>"></script>
</asp:Content>
