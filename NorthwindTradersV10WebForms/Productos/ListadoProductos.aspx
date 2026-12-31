<%@ Page Title="Listado de productos" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ListadoProductos.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Productos.ListadoProductos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h5 class="mb-0">
                    <i class="bi bi-boxes me-2"></i>
                    Listado de productos
                </h5>
            </div>
            <div class="card-body">


        <asp:UpdatePanel ID="upListadoProductos" runat="server" UpdateMode="Conditional">
            <ContentTemplate>

                <asp:HiddenField ID="hfPanelBusquedaAbierto" runat="server" Value="false" />
                <asp:HiddenField ID="hfBusquedaRealizada" runat="server" Value="false" />

                <%-- Configuración del control de búsqueda --%>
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

                <%-- Mensaje de validación o búsqueda --%>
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

                    <%-- Mensaje inicial --%>
                    <div id="panelMensajeBusqueda" class="card-body">

                        <div class="alert alert-info mb-0">

                            <i class="bi bi-info-circle me-2"></i>

                            Seleccione buscar productos para proporcionar
                            los criterios de búsqueda.

                        </div>

                    </div>

                    <%-- Criterios de búsqueda --%>
                    <div id="panelBusqueda" class="collapse">

                        <div class="card-body">

                            <div class="row g-3">

                                <%-- ID inicial --%>
                                <div class="col-md-6 col-lg-2">

                                    <label for="<%= txtIdIni.ClientID %>"
                                        class="form-label small">
                                        ID inicial
                                    </label>

                                    <asp:TextBox ID="txtIdIni" runat="server"
                                        CssClass="form-control form-control-sm js-id-inicial"
                                        TextMode="Number"
                                        min="1"
                                        step="1" />

                                </div>

                                <%-- ID final --%>
                                <div class="col-md-6 col-lg-2">

                                    <label for="<%= txtIdFin.ClientID %>"
                                        class="form-label small">
                                        ID final
                                    </label>

                                    <asp:TextBox ID="txtIdFin" runat="server"
                                        CssClass="form-control form-control-sm js-id-final"
                                        TextMode="Number"
                                        min="1"
                                        step="1" />

                                </div>

                                <%-- Producto --%>
                                <div class="col-md-12 col-lg-4">

                                    <label for="<%= txtProducto.ClientID %>"
                                        class="form-label small">
                                        Nombre del producto
                                    </label>

                                    <asp:TextBox ID="txtProducto" runat="server"
                                        CssClass="form-control form-control-sm"
                                        MaxLength="40" />

                                </div>

                                <%-- Categoría --%>
                                <div class="col-md-6 col-lg-2">

                                    <label for="<%= ddlCategoria.ClientID %>"
                                        class="form-label small">
                                        Categoría
                                    </label>

                                    <asp:DropDownList ID="ddlCategoria" runat="server"
                                        CssClass="form-select form-select-sm"
                                        AppendDataBoundItems="true">
                                    </asp:DropDownList>

                                </div>

                                <%-- Proveedor --%>
                                <div class="col-md-6 col-lg-2">

                                    <label for="<%= ddlProveedor.ClientID %>"
                                        class="form-label small">
                                        Proveedor
                                    </label>

                                    <asp:DropDownList ID="ddlProveedor" runat="server"
                                        CssClass="form-select form-select-sm"
                                        AppendDataBoundItems="true">
                                    </asp:DropDownList>

                                </div>

                                <%-- Ordenar por --%>
                                <div class="col-md-6 col-lg-3">

                                    <label for="<%= ddlOrdenadoPor.ClientID %>"
                                        class="form-label small">
                                        Ordenar por
                                    </label>

                                    <asp:DropDownList ID="ddlOrdenadoPor" runat="server"
                                        CssClass="form-select form-select-sm">

                                        <asp:ListItem Text="ID producto" Value="ProductID" />
                                        <asp:ListItem Text="Producto" Value="ProductName" />
                                        <asp:ListItem Text="Cantidad por unidad" Value="QuantityPerUnit" />
                                        <asp:ListItem Text="Precio" Value="UnitPrice" />
                                        <asp:ListItem Text="Unidades en inventario" Value="UnitsInStock" />
                                        <asp:ListItem Text="Unidades en pedido" Value="UnitsOnOrder" />
                                        <asp:ListItem Text="Nivel de reorden" Value="ReorderLevel" />
                                        <asp:ListItem Text="Descontinuado" Value="Discontinued" />
                                        <asp:ListItem Text="Categoría" Value="CategoryName" />
                                        <asp:ListItem Text="Proveedor" Value="CompanyName" />

                                    </asp:DropDownList>

                                </div>

                                <%-- Dirección --%>
                                <div class="col-md-6 col-lg-3">

                                    <label for="<%= ddlAscDesc.ClientID %>"
                                        class="form-label small">
                                        Dirección
                                    </label>

                                    <asp:DropDownList ID="ddlAscDesc" runat="server"
                                        CssClass="form-select form-select-sm">

                                        <asp:ListItem Text="Ascendente" Value="ASC" />
                                        <asp:ListItem Text="Descendente" Value="DESC" />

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

                <%-- Encabezado del listado --%>
                <h4 class="mb-0 encabezado-tablas">

                    <i class="bi bi-boxes me-2"></i>
                    Productos

                    <asp:Label ID="lblTotalRegistros" runat="server"
                        CssClass="badge bg-primary ms-2"
                        Text="0 productos" />

                </h4>

                <%-- Tabla de productos --%>
                <div class="table-responsive">

                    <asp:GridView ID="gvProductos" runat="server"
                        AutoGenerateColumns="false"
                        CssClass="table table-bordered table-striped"
                        HeaderStyle-CssClass="encabezado-tabla"
                        GridLines="None"
                        EmptyDataText="No se encontraron productos."
                        ShowHeaderWhenEmpty="true">

                        <Columns>

                            <%-- ID --%>
                            <asp:BoundField DataField="ProductID"
                                HeaderText="ID"
                                HeaderStyle-CssClass="text-center"
                                HeaderStyle-VerticalAlign="Middle"
                                ItemStyle-VerticalAlign="Middle"
                                ItemStyle-HorizontalAlign="Center" />

                            <%-- Producto --%>
                            <asp:BoundField DataField="ProductName"
                                HeaderText="Producto"
                                HeaderStyle-VerticalAlign="Middle"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Cantidad por unidad --%>
                            <asp:BoundField DataField="QuantityPerUnit"
                                HeaderText="Cantidad por unidad"
                                HeaderStyle-VerticalAlign="Middle"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Precio --%>
                            <asp:BoundField DataField="UnitPrice"
                                HeaderText="Precio"
                                DataFormatString="{0:C2}"
                                HtmlEncode="false"
                                HeaderStyle-VerticalAlign="Middle"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-HorizontalAlign="Right"
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Existencias --%>
                            <asp:BoundField DataField="UnitsInStock"
                                HeaderText="Unidades en inventario"
                                DataFormatString="{0:N0}"
                                HeaderStyle-VerticalAlign="Middle"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Unidades en pedido --%>
                            <asp:BoundField DataField="UnitsOnOrder"
                                HeaderText="Unidades en pedido"
                                DataFormatString="{0:N0}"
                                HeaderStyle-VerticalAlign="Middle"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Nivel de reorden --%>
                            <asp:BoundField DataField="ReorderLevel"
                                HeaderText="Nivel de reorden"
                                DataFormatString="{0:N0}"
                                HeaderStyle-VerticalAlign="Middle"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Estado --%>
                            <asp:TemplateField HeaderText="Estatus"
                                HeaderStyle-VerticalAlign="Middle"
                                HeaderStyle-CssClass="text-center"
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

                            <%-- Categoría --%>
                            <asp:BoundField DataField="CategoryName"
                                HeaderText="Categoría"
                                HeaderStyle-VerticalAlign="Middle"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle" />

                            <%-- Proveedor --%>
                            <asp:BoundField DataField="CompanyName"
                                HeaderText="Proveedor"
                                HeaderStyle-VerticalAlign="Middle"
                                ItemStyle-VerticalAlign="Middle" />

                        </Columns>

                    </asp:GridView>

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
