<%@ Page Title="Eliminar producto"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Eliminar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Productos.Eliminar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="upEliminarProducto"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">

                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-trash me-2"></i>
                        Eliminar producto
                    </h5>
                </div>

                <div class="card-body">

                    <asp:Panel ID="pnlProducto" runat="server">

                        <div class="alert alert-warning fs-5 mt-2">
                            <i class="bi bi-exclamation-triangle-fill me-2"></i>
                            ¿Está seguro de eliminar el producto con ID:
                            <strong><asp:Label ID="lblProductID" runat="server" /></strong>
                            - Nombre de producto:
                            <strong><asp:Label ID="lblProductName" runat="server" /></strong>?
                        </div>

                        <asp:Panel ID="pnlMensaje" runat="server"
                            Visible="false"
                            CssClass="alert alert-danger">
                            <asp:Literal ID="litMensaje" runat="server" />
                        </asp:Panel>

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

                        <asp:LinkButton ID="btnEliminar" runat="server"
                            CssClass="btn btn-sm btn-danger me-1"
                            OnClick="btnEliminar_Click"
                            CausesValidation="false">
                            <i class="bi bi-trash me-1"></i>
                            <span class="d-none d-md-inline">
                                Eliminar
                            </span>
                        </asp:LinkButton>

                        <asp:HyperLink ID="hlVolver" runat="server"
                            CssClass="btn btn-sm btn-cancelar"
                            ToolTip="Cancelar">
                            <i class="bi bi-x-circle me-1"></i>
                            <span class="d-none d-md-inline">
                                Cancelar
                            </span>
                        </asp:HyperLink>

                    </div>

                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
