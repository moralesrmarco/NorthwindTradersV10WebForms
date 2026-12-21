<%@ Page Title="Productos por proveedor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ProductosPorProveedor.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.ProveedoresProductos.ProductosPorProveedor" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <%-- Encabezado --%>
        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-box-seam me-2"></i>
                Productos por proveedor
            </h5>
        </div>

        <div class="card-body">

            <%-- Mensaje de error --%>
            <asp:Panel ID="pnlMensajeError"
                runat="server"
                Visible="false"
                CssClass="alert alert-danger"
                role="alert">

                <asp:Label ID="lblMensajeError"
                    runat="server" />

            </asp:Panel>

            <%-- Información del proveedor --%>
            <asp:Panel ID="pnlInformacionProveedor"
                runat="server">

                <div class="row">

                    <div class="col-md-2 mb-3">
                        <label class="form-label small">ID</label>
                        <asp:TextBox ID="txtSupplierID"
                            runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-5 mb-3">
                        <label class="form-label small">Nombre de compañía</label>
                        <asp:TextBox ID="txtCompanyName"
                            runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-5 mb-3">
                        <label class="form-label small">Contacto</label>
                        <asp:TextBox ID="txtContactName"
                            runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                </div>

                <hr />

                <%-- Productos del proveedor --%>
                <asp:Repeater ID="rptProductos"
                    runat="server">

                    <HeaderTemplate>
                        <div class="row">
                    </HeaderTemplate>

                    <ItemTemplate>

                        <div class="col-md-4 mb-3">

                            <div class="card shadow-sm h-100">

                                <div class="card-header encabezado-usuario">
                                    <h6 class="card-title mb-0">
                                        <i class="bi bi-box-seam me-2"></i>
                                        <%#: Eval("ProductName") %>
                                    </h6>
                                </div>

                                <div class="card-body">

                                    <p class="card-text">

                                        <strong>ID:</strong>
                                        <%#: Eval("ProductID") %>
                                        <br />

                                        <strong>Cantidad por unidad:</strong>
                                        <%#: Eval("QuantityPerUnit") %>
                                        <br />

                                        <strong>Precio:</strong>
                                        <%#: Eval("UnitPrice", "{0:C2}") %>
                                        <br />

                                        <strong>Unidades en inventario:</strong>
                                        <%#: Eval("UnitsInStock", "{0:N0}") %>
                                        <br />

                                        <strong>Unidades en pedido:</strong>
                                        <%#: Eval("UnitsOnOrder", "{0:N0}") %>
                                        <br />

                                        <strong>Nivel de reorden:</strong>
                                        <%#: Eval("ReorderLevel", "{0:N0}") %>
                                        <br />

                                        <strong>Categoría:</strong>
                                        <%#: Eval("CategoryName") %>
                                        <br />

                                        <strong>Estatus:</strong>

                                        <asp:PlaceHolder
                                            runat="server"
                                            Visible='<%# Convert.ToBoolean(Eval("Discontinued")) %>'>
                                            <span class="badge bg-danger">
                                                Descontinuado
                                            </span>
                                        </asp:PlaceHolder>

                                        <asp:PlaceHolder
                                            runat="server"
                                            Visible='<%# !Convert.ToBoolean(Eval("Discontinued")) %>'>
                                            <span class="badge bg-success">
                                                Activo
                                            </span>
                                        </asp:PlaceHolder>

                                    </p>

                                </div>

                            </div>

                        </div>

                    </ItemTemplate>

                    <FooterTemplate>
                        </div>
                    </FooterTemplate>

                </asp:Repeater>

                <%-- Sin productos --%>
                <asp:Panel ID="pnlSinProductos"
                    runat="server"
                    Visible="false"
                    CssClass="alert alert-warning mt-3">

                    <i class="bi bi-exclamation-triangle me-2"></i>
                    Este proveedor no contiene productos registrados.

                </asp:Panel>

            </asp:Panel>

            <%-- Regresar --%>
            <div class="mt-3">

                <asp:HyperLink ID="lnkRegresar"
                    runat="server"
                    CssClass="btn btn-success btn-sm">

                    <i class="bi bi-arrow-left me-1"></i>
                    Regresar

                </asp:HyperLink>

            </div>

        </div>

    </div>

</asp:Content>
