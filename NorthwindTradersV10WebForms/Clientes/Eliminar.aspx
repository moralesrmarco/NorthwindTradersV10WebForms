<%@ Page Title="Eliminar cliente"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Eliminar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Clientes.Eliminar" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <asp:UpdatePanel ID="upEliminarCliente"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">

                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-trash me-2"></i>
                        Eliminar cliente
                    </h5>
                </div>

                <div class="card-body">

                    <div class="alert alert-warning fs-5">
                        <i class="bi bi-exclamation-triangle-fill me-2"></i>

                        ¿Está seguro de eliminar el cliente con ID:

                        <strong>
                            <asp:Label ID="lblCustomerIDConfirmacion"
                                runat="server" />
                        </strong>

                        - Nombre de compañía:

                        <strong>
                            <asp:Label ID="lblCompanyNameConfirmacion"
                                runat="server" />
                        </strong>?
                    </div>

                    <asp:Panel ID="pnlMensajeError"
                        runat="server"
                        Visible="false"
                        CssClass="alert alert-danger">
                        <asp:Label ID="lblMensajeError" runat="server" />
                    </asp:Panel>

                    <asp:HiddenField ID="hfRowVersion" runat="server" />

                    <asp:HiddenField ID="hfReturnUrl" runat="server" />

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

                        <asp:LinkButton ID="btnEliminar"
                            runat="server"
                            CssClass="btn btn-sm btn-danger me-1"
                            ToolTip="Eliminar"
                            OnClick="btnEliminar_Click">

                            <i class="bi bi-trash me-1"></i>

                            <span class="d-none d-md-inline">
                                Eliminar
                            </span>

                        </asp:LinkButton>

                        <asp:HyperLink ID="lnkCancelar"
                            runat="server"
                            CssClass="btn btn-sm btn-cancelar me-1"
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
