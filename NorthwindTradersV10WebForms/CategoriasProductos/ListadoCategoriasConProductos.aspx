<%@ Page Title="Listado de categorías con productos" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ListadoCategoriasConProductos.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.CategoriasProductos.ListadoCategoriasConProductos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <%-- Encabezado --%>
        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-list-ul me-2"></i>
                Listado de categorías con productos
            </h5>
        </div>

        <div class="card-body">



            <%-- Mensaje de error --%>
            <asp:Panel ID="pnlMensajeError" runat="server"
                Visible="false" CssClass="alert alert-danger">
                <asp:Label ID="lblMensajeError" runat="server" />
            </asp:Panel>

            <%-- Tabla de categorías y productos --%>
            <asp:Panel ID="pnlListado" runat="server" Visible="false">

                <div class="table-responsive">

                    <table class="table table-striped">

                        <thead class="encabezado-tablas2">
                            <tr>
                                <th>Categoría</th>
                                <th class="text-center">Producto</th>
                                <th class="text-center">Cantidad por unidad</th>
                                <th class="text-center">Precio</th>
                                <th class="text-center">Unidades en inventario</th>
                                <th class="text-center">Unidades en pedido</th>
                                <th class="text-center">Nivel de reorden</th>
                                <th class="text-center">Estatus</th>
                                <th class="text-center">Proveedor</th>
                            </tr>
                        </thead>

                        <tbody>

                            <asp:Repeater ID="rptCategoriasProductos" runat="server"
                                OnItemDataBound="rptCategoriasProductos_ItemDataBound">

                                <ItemTemplate>

                                    <%-- Encabezado de categoría --%>
                                    <asp:PlaceHolder ID="phCategoria" runat="server">

                                        <tr class="table-secondary">
                                            <td colspan="9" class="fw-bold">
                                                <%#: Eval("CategoryName") %>
                                            </td>
                                        </tr>

                                    </asp:PlaceHolder>

                                    <%-- Información del producto --%>
                                    <tr>
                                        <td></td>

                                        <td>
                                            <%# Eval("ProductID") == null
                                                ? "<span class='text-danger fw-bold'>Categoría sin productos</span>"
                                                : HttpUtility.HtmlEncode(Convert.ToString(Eval("ProductName"))) %>
                                        </td>

                                        <td>
                                            <%# Eval("ProductID") == null
                                                ? ""
                                                : HttpUtility.HtmlEncode(Convert.ToString(Eval("QuantityPerUnit"))) %>
                                        </td>

                                        <td class="text-center">
                                            <%# Eval("ProductID") == null
                                                ? ""
                                                : Eval("UnitPrice", "{0:C2}") %>
                                        </td>

                                        <td class="text-center">
                                            <%# Eval("ProductID") == null
                                                ? ""
                                                : Eval("UnitsInStock", "{0:N0}") %>
                                        </td>

                                        <td class="text-center">
                                            <%# Eval("ProductID") == null
                                                ? ""
                                                : Eval("UnitsOnOrder", "{0:N0}") %>
                                        </td>

                                        <td class="text-center">
                                            <%# Eval("ProductID") == null
                                                ? ""
                                                : Eval("ReorderLevel", "{0:N0}") %>
                                        </td>

                                        <td class="text-center">
                                            <%# Eval("ProductID") == null
                                                ? ""
                                                : (Convert.ToBoolean(Eval("Discontinued"))
                                                    ? "<span class='badge bg-danger'>Descontinuado</span>"
                                                    : "<span class='badge bg-success'>Activo</span>") %>
                                        </td>

                                        <td>
                                            <%# Eval("ProductID") == null
                                                ? ""
                                                : HttpUtility.HtmlEncode(Convert.ToString(Eval("CompanyName"))) %>
                                        </td>
                                    </tr>

                                </ItemTemplate>

                            </asp:Repeater>

                        </tbody>

                    </table>

                </div>

            </asp:Panel>

            <%-- Sin registros --%>
            <asp:Panel ID="pnlSinRegistros" runat="server"
                Visible="false" CssClass="alert alert-warning">

                No existen categorías con productos registrados.

            </asp:Panel>

        </div>

    </div>

</asp:Content>