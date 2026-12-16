<%@ Page Title="Insertar cliente"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Insertar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Clientes.Insertar" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <asp:UpdatePanel ID="upInsertarCliente"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">

                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-person-plus me-2"></i>
                        Insertar cliente
                    </h5>
                </div>

                <div class="card-body">

                    <asp:Panel ID="pnlMensajeError"
                        runat="server"
                        Visible="false"
                        CssClass="alert alert-danger">

                        <asp:Label ID="lblMensajeError"
                            runat="server" />

                    </asp:Panel>

                    <div class="row">

                        <div class="col-md-2 mb-3">
                            <asp:Label ID="lblCustomerID"
                                runat="server"
                                AssociatedControlID="txtCustomerID"
                                CssClass="form-label small">
                                ID
                            </asp:Label>

                            <asp:TextBox
                                ID="txtCustomerID"
                                runat="server"
                                CssClass="form-control form-control-sm"
                                MaxLength="5"
                                oninput="this.value = this.value.toUpperCase().replace(/[^A-Z0-9]/g, '');" />
                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtCustomerID"
                                ErrorMessage="El ID del cliente es obligatorio."
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtCustomerID"
                                ValidationExpression="^[A-Za-z0-9]{5}$"
                                ErrorMessage="El ID debe tener exactamente 5 caracteres alfanuméricos"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="40"
                                CssClass="form-control form-control-sm" />

                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtCompanyName"
                                ErrorMessage="Ingrese el nombre de compañía"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtCompanyName"
                                ValidationExpression="^[\s\S]{0,40}$"
                                ErrorMessage="El nombre de compañía no puede exceder de 40 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="30"
                                CssClass="form-control form-control-sm" />
                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtContactName"
                                ErrorMessage="Ingrese el nombre del contacto"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtContactName"
                                ValidationExpression="^[\s\S]{0,30}$"
                                ErrorMessage="El nombre del contacto no puede exceder de 30 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="30"
                                CssClass="form-control form-control-sm" />
                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtContactTitle"
                                ErrorMessage="Ingrese el título del contacto"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtContactTitle"
                                ValidationExpression="^[\s\S]{0,30}$"
                                ErrorMessage="El título del contacto no puede exceder de 30 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="60"
                                CssClass="form-control form-control-sm" />
                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtAddress"
                                ErrorMessage="Ingrese el domicilio"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtAddress"
                                ValidationExpression="^[\s\S]{0,60}$"
                                ErrorMessage="El domicilio no puede exceder de 60 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="15"
                                CssClass="form-control form-control-sm" />
                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtCity"
                                ErrorMessage="Ingrese la ciudad"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtCity"
                                ValidationExpression="^[\s\S]{0,15}$"
                                ErrorMessage="La ciudad no puede exceder de 15 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="15"
                                CssClass="form-control form-control-sm" />
                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtRegion"
                                ValidationExpression="^[\s\S]{0,15}$"
                                ErrorMessage="La región no puede exceder de 15 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="10"
                                CssClass="form-control form-control-sm" />
                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtPostalCode"
                                ValidationExpression="^[\s\S]{0,10}$"
                                ErrorMessage="El código postal no puede exceder de 10 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="15"
                                list="listaPaises"
                                CssClass="form-control form-control-sm" 
                                placeholder="Seleccione o escriba un país" />

                            <datalist id="listaPaises">
                                <asp:Literal ID="litPaises"
                                    runat="server" />
                            </datalist>
                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtCountry"
                                ErrorMessage="Seleccione o escriba un país"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtCountry"
                                ValidationExpression="^[\s\S]{0,15}$"
                                ErrorMessage="El país no puede exceder de 15 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="24"
                                CssClass="form-control form-control-sm" />
                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtPhone"
                                ErrorMessage="Ingrese el teléfono"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtPhone"
                                ValidationExpression="^[\s\S]{0,24}$"
                                ErrorMessage="El teléfono no puede exceder de 24 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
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
                                MaxLength="24"
                                CssClass="form-control form-control-sm" />
                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtFax"
                                ValidationExpression="^[\s\S]{0,24}$"
                                ErrorMessage="El fax no puede exceder de 24 caracteres"
                                ValidationGroup="vgCliente"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>

                    </div>

                    <div class="d-flex justify-content-start mt-2">

                        <asp:LinkButton ID="btnGuardar"
                            runat="server"
                            CssClass="btn btn-sm btn-success me-1"
                            ToolTip="Guardar"
                            ValidationGroup="vgCliente"
                            CausesValidation="true"
                            OnClick="btnGuardar_Click">

                            <i class="bi bi-save me-1"></i>

                            <span class="d-none d-md-inline">
                                Insertar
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
