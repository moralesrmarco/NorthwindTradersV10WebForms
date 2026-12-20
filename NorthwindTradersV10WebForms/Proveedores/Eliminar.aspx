<%@ Page Title="Eliminar proveedor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Eliminar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Proveedores.Eliminar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="upEliminarProveedor"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">

                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-person-x me-2"></i>
                        Eliminar proveedor
                    </h5>
                </div>

                <div class="card-body">

                    <asp:Panel ID="pnlProveedor" runat="server">

                        <div class="alert alert-warning fs-5 mt-2">
                            <i class="bi bi-exclamation-triangle-fill me-2"></i>
                            ¿Está seguro de eliminar el proveedor con ID: <strong><asp:Label ID="lblSupplierID" runat="server" /></strong> - Nombre de compañía: <strong><asp:Label ID="lblCompanyName" runat="server" /></strong>?
                        </div>

                        <asp:Panel ID="pnlMensaje" runat="server"
                            Visible="false"
                            CssClass="alert alert-danger">
                            <asp:Literal ID="litMensaje" runat="server" />
                        </asp:Panel>

                        <div class="row">

                            <div class="col-md-2 mb-3">
                                <label class="form-label small">ID</label>
                                <asp:TextBox ID="txtSupplierID" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                            <div class="col-md-5 mb-3">
                                <label class="form-label small">Nombre de compañía</label>
                                <asp:TextBox ID="txtCompanyName" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                            <div class="col-md-5 mb-3">
                                <label class="form-label small">Nombre del contacto</label>
                                <asp:TextBox ID="txtContactName" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                        </div>

                        <div class="row">

                            <div class="col-md-3 mb-3">
                                <label class="form-label small">Título del contacto</label>
                                <asp:TextBox ID="txtContactTitle" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                            <div class="col-md-9 mb-3">
                                <label class="form-label small">Domicilio</label>
                                <asp:TextBox ID="txtAddress" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                        </div>

                        <div class="row">

                            <div class="col-md-4 mb-3">
                                <label class="form-label small">Ciudad</label>
                                <asp:TextBox ID="txtCity" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                            <div class="col-md-4 mb-3">
                                <label class="form-label small">Región</label>
                                <asp:TextBox ID="txtRegion" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                            <div class="col-md-4 mb-3">
                                <label class="form-label small">Código postal</label>
                                <asp:TextBox ID="txtPostalCode" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                        </div>

                        <div class="row">

                            <div class="col-md-4 mb-3">
                                <label class="form-label small">País</label>
                                <asp:TextBox ID="txtCountry" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                            <div class="col-md-4 mb-3">
                                <label class="form-label small">Teléfono</label>
                                <asp:TextBox ID="txtPhone" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
                            </div>

                            <div class="col-md-4 mb-3">
                                <label class="form-label small">Fax</label>
                                <asp:TextBox ID="txtFax" runat="server"
                                    CssClass="form-control form-control-sm"
                                    ReadOnly="true" />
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
