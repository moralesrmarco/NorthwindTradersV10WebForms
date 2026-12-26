<%@ Page Title="Consultar producto"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Consultar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Productos.Consultar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-box-seam me-2"></i>
                Detalle del producto
            </h5>
        </div>

        <div class="card-body">

            <asp:Panel ID="pnlMensaje" runat="server"
                Visible="false"
                CssClass="alert alert-danger">
                <asp:Literal ID="litMensaje" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlProducto" runat="server">

                <div class="row">

                    <div class="col-md-2 mb-3">
                        <label class="form-label small">ID</label>
                        <asp:TextBox ID="txtProductID" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-10 mb-3">
                        <label class="form-label small">Producto</label>
                        <asp:TextBox ID="txtProductName" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                </div>

                <div class="row">

                    <div class="col-md-6 mb-3">
                        <label class="form-label small">Categoría</label>
                        <asp:TextBox ID="txtCategoria" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label small">Proveedor</label>
                        <asp:TextBox ID="txtProveedor" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                </div>

                <div class="row">

                    <div class="col-md-6 mb-3">
                        <label class="form-label small">Cantidad por unidad</label>
                        <asp:TextBox ID="txtQuantityPerUnit" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label small">Precio ($)</label>
                        <asp:TextBox ID="txtUnitPrice" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                </div>

                <div class="row">

                    <div class="col-md-6 mb-3">
                        <label class="form-label small">Unidades en stock</label>
                        <asp:TextBox ID="txtUnitsInStock" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label small">Unidades en orden</label>
                        <asp:TextBox ID="txtUnitsOnOrder" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                </div>

                <div class="row">

                    <div class="col-md-6 mb-3">
                        <label class="form-label small">Nivel de reorden</label>
                        <asp:TextBox ID="txtReorderLevel" runat="server"
                            CssClass="form-control form-control-sm"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-6 mb-3">
                        <label class="form-label small">Estatus</label>
                        <div class="pt-1">
                            <asp:Label ID="lblEstatus" runat="server"
                                CssClass="badge" />
                        </div>
                    </div>

                </div>

            </asp:Panel>

            <div class="mt-3">
                <asp:HyperLink ID="hlVolver" runat="server"
                    CssClass="btn btn-sm btn-success"
                    ToolTip="Regresar">
                    <i class="bi bi-arrow-left me-1"></i>
                    <span class="d-none d-md-inline"> Regresar</span>
                </asp:HyperLink>
            </div>

        </div>
    </div>

</asp:Content>
