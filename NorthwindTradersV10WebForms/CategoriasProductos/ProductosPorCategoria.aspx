<%@ Page Title="Productos por categoría" Language="C#" MasterPageFile="~/Site.Master"
    AutoEventWireup="true" CodeBehind="ProductosPorCategoria.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.CategoriasProductos.ProductosPorCategoria" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">


    <div class="card shadow-sm">

        <%-- Encabezado --%>
        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-box-seam me-2"></i>
                Productos por categoría
            </h5>
        </div>

        <div class="card-body">


            <%-- Mensaje de error --%>
            <asp:Panel ID="pnlMensajeError" runat="server"
                Visible="false" CssClass="alert alert-danger">
                <asp:Label ID="lblMensajeError" runat="server" />
            </asp:Panel>

            <%-- Información de la categoría --%>
            <div class="row mb-3 align-items-center">

                <div class="col-md-3 text-center">
                    <asp:Image ID="imgCategoria" runat="server"
                        CssClass="img-thumbnail"
                        AlternateText="Imagen de categoría"
                        Style="max-width:100px; max-height:100px; width:auto; height:auto;" />
                </div>

                <div class="col-md-2">
                    <label class="form-label small">ID</label>
                    <asp:TextBox ID="txtCategoryID" runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

                <div class="col-md-7">
                    <label class="form-label small">Nombre de categoría</label>
                    <asp:TextBox ID="txtCategoryName" runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

            </div>

            <%-- Productos de la categoría --%>
            <asp:Panel ID="pnlProductos" runat="server" Visible="false">

                <div class="container mt-4">
                    <div class="row">

                        <asp:Repeater ID="rptProductos" runat="server">
                            <ItemTemplate>

                                <div class="col-md-4 mb-3">

                                    <div class="card shadow-sm h-100">

                                        <div class="card-header encabezado-usuario">
                                            <h5 class="card-title mb-0">
                                                <%#: Eval("ProductName") %>
                                            </h5>
                                        </div>

                                        <div class="card-body">

                                            <p class="card-text">

                                                <strong class="fs-6">
                                                    ID: <%#: Eval("ProductID") %>
                                                </strong>

                                                <br />

                                                <strong>Cantidad por unidad:</strong>
                                                <%#: Eval("QuantityPerUnit") %>

                                                <br />

                                                <strong>Precio:</strong>
                                                <%#: Eval("UnitPrice") == DBNull.Value
                                                    ? ""
                                                    : Convert.ToDecimal(Eval("UnitPrice")).ToString("C2") %>

                                                <br />

                                                <strong>Unidades en inventario:</strong>
                                                <%#: Eval("UnitsInStock") == DBNull.Value
                                                    ? ""
                                                    : Convert.ToInt16(Eval("UnitsInStock")).ToString("N0") %>

                                                <br />

                                                <strong>Unidades en pedido:</strong>
                                                <%#: Eval("UnitsOnOrder") == DBNull.Value
                                                    ? ""
                                                    : Convert.ToInt16(Eval("UnitsOnOrder")).ToString("N0") %>

                                                <br />

                                                <strong>Nivel de reorden:</strong>
                                                <%#: Eval("ReorderLevel") == DBNull.Value
                                                    ? ""
                                                    : Convert.ToInt16(Eval("ReorderLevel")).ToString("N0") %>

                                                <br />

                                                <strong>Estatus:</strong>

                                                <span class='badge <%# Convert.ToBoolean(Eval("Discontinued"))
                                                    ? "bg-danger"
                                                    : "bg-success" %>'>
                                                    <%#: Convert.ToBoolean(Eval("Discontinued"))
                                                        ? "Descontinuado"
                                                        : "Activo" %>
                                                </span>

                                                <br />

                                                <strong>Proveedor:</strong>
                                                <%#: Eval("Proveedor.CompanyName") %>

                                            </p>

                                        </div>

                                    </div>

                                </div>

                            </ItemTemplate>
                        </asp:Repeater>

                    </div>
                </div>

            </asp:Panel>

            <%-- Categoría sin productos --%>
            <asp:Panel ID="pnlSinProductos" runat="server"
                Visible="false" CssClass="alert alert-warning mt-3">

                Esta categoría no contiene productos registrados.

            </asp:Panel>

            <%-- Regresar --%>
            <div class="mt-3">

                <asp:HyperLink ID="lnkRegresar" runat="server"
                    CssClass="btn btn-sm btn-success navigation-btn"
                    ToolTip="Regresar">

                    <i class="bi bi-arrow-left"></i>
                    <span class="d-none d-md-inline"> Regresar</span>

                </asp:HyperLink>

            </div>

        </div>

    </div>

</asp:Content>