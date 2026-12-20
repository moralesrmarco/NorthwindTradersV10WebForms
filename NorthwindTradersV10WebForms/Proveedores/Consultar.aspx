<%@ Page Title="Consultar proveedor"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Consultar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Proveedores.Consultar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-file-person me-2"></i>
                Detalle del proveedor
            </h5>
        </div>

        <div class="card-body">

            <asp:Panel ID="pnlMensaje" runat="server"
                Visible="false"
                CssClass="alert alert-danger">
                <asp:Literal ID="litMensaje" runat="server" />
            </asp:Panel>

            <asp:Panel ID="pnlProveedor" runat="server">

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
