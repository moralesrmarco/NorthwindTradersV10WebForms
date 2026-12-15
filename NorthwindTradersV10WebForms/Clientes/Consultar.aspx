<%@ Page Title="Consulta de cliente"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Consultar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Clientes.Consultar" %>


<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-person-lines-fill me-2"></i>
                Detalle del cliente
            </h5>
        </div>

        <div class="card-body">

                <asp:Panel ID="pnlMensajeError" runat="server" Visible="false"
                    CssClass="alert alert-danger">
                    <asp:Label ID="lblMensajeError" runat="server" />
                </asp:Panel>

            <div class="row">

                <div class="col-md-2 mb-3">
                    <asp:Label ID="lblCustomerID"
                        runat="server"
                        AssociatedControlID="txtCustomerID"
                        CssClass="form-label small">
                        ID
                    </asp:Label>

                    <asp:TextBox ID="txtCustomerID"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

                <div class="col-md-5 mb-3">
                    <asp:Label ID="lblCompanyName"
                        runat="server"
                        AssociatedControlID="txtCompanyName"
                        CssClass="form-label small">
                        Nombre de compañía
                    </asp:Label>

                    <asp:TextBox ID="txtCompanyName"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

                <div class="col-md-5 mb-3">
                    <asp:Label ID="lblContactName"
                        runat="server"
                        AssociatedControlID="txtContactName"
                        CssClass="form-label small">
                        Nombre del contacto
                    </asp:Label>

                    <asp:TextBox ID="txtContactName"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

            </div>

            <div class="row">

                <div class="col-md-3 mb-3">
                    <asp:Label ID="lblContactTitle"
                        runat="server"
                        AssociatedControlID="txtContactTitle"
                        CssClass="form-label small">
                        Título del contacto
                    </asp:Label>

                    <asp:TextBox ID="txtContactTitle"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

                <div class="col-md-9 mb-3">
                    <asp:Label ID="lblAddress"
                        runat="server"
                        AssociatedControlID="txtAddress"
                        CssClass="form-label small">
                        Domicilio
                    </asp:Label>

                    <asp:TextBox ID="txtAddress"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

            </div>

            <div class="row">

                <div class="col-md-4 mb-3">
                    <asp:Label ID="lblCity"
                        runat="server"
                        AssociatedControlID="txtCity"
                        CssClass="form-label small">
                        Ciudad
                    </asp:Label>

                    <asp:TextBox ID="txtCity"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

                <div class="col-md-4 mb-3">
                    <asp:Label ID="lblRegion"
                        runat="server"
                        AssociatedControlID="txtRegion"
                        CssClass="form-label small">
                        Región
                    </asp:Label>

                    <asp:TextBox ID="txtRegion"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

                <div class="col-md-4 mb-3">
                    <asp:Label ID="lblPostalCode"
                        runat="server"
                        AssociatedControlID="txtPostalCode"
                        CssClass="form-label small">
                        Código postal
                    </asp:Label>

                    <asp:TextBox ID="txtPostalCode"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

            </div>

            <div class="row">

                <div class="col-md-4 mb-3">
                    <asp:Label ID="lblCountry"
                        runat="server"
                        AssociatedControlID="txtCountry"
                        CssClass="form-label small">
                        País
                    </asp:Label>

                    <asp:TextBox ID="txtCountry"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

                <div class="col-md-4 mb-3">
                    <asp:Label ID="lblPhone"
                        runat="server"
                        AssociatedControlID="txtPhone"
                        CssClass="form-label small">
                        Teléfono
                    </asp:Label>

                    <asp:TextBox ID="txtPhone"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

                <div class="col-md-4 mb-3">
                    <asp:Label ID="lblFax"
                        runat="server"
                        AssociatedControlID="txtFax"
                        CssClass="form-label small">
                        Fax
                    </asp:Label>

                    <asp:TextBox ID="txtFax"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />
                </div>

            </div>

            <div class="d-flex justify-content-start mt-2">

                <asp:HyperLink ID="lnkRegresar"
                    runat="server"
                    CssClass="btn btn-sm btn-success navigation-btn"
                    ToolTip="Regresar">

                    <i class="bi bi-arrow-left me-1"></i>

                    <span class="d-none d-md-inline">
                        Regresar
                    </span>

                </asp:HyperLink>

            </div>

        </div>
    </div>

</asp:Content>

