<%@ Page Title="Editar empleado" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Editar.aspx.cs" Inherits="NorthwindTradersV10WebForms.Empleados.Editar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="upEditarEmpleado" runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">

                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-pencil-square me-2"></i>
                        Editar empleado
                    </h5>
                </div>

                <div class="card-body">


                    <asp:HiddenField ID="hfRowVersion" runat="server" />
                    <asp:HiddenField ID="hfEmployeeID" runat="server" />

                    <asp:Panel ID="pnlMensajeError" runat="server" Visible="false"
                        CssClass="alert alert-danger">
                        <asp:Label ID="lblMensajeError" runat="server" />
                    </asp:Panel>

                    <div class="row">
                        <div class="col-md-12 mb-3 d-flex align-items-end">
                            <%-- Imagen del empleado --%>
                            <asp:Image ID="imgEmpleado" runat="server"
                                AlternateText="Foto del empleado"
                                CssClass="img-thumbnail"
                                Style="max-width:150px; max-height:150px;" />

                            <%-- Campo para seleccionar archivo --%>
                            <asp:FileUpload ID="fileFoto" runat="server"
                                CssClass="visually-hidden"
                                accept="image/*" />

                            <%-- Botón para cargar imagen --%>
                            <asp:Label ID="btnCargarImagen" runat="server"
                                AssociatedControlID="fileFoto"
                                CssClass="btn btn-primary btn-sm ms-2"
                                style="padding:2px 6px; font-size:0.7rem;">
                                <i class="bi bi-camera"></i> Cargar imagen
                            </asp:Label>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-2 mb-3">
                            <label class="form-label small">ID</label>
                            <asp:TextBox ID="txtEmployeeID" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true"
                                Enabled="false" />
                        </div>
                        <div class="col-md-5 mb-3">
                            <label class="form-label small">Nombre</label>
                            <asp:TextBox ID="txtNombre" runat="server"
                                        CssClass="form-control form-control-sm"
                                        ReadOnly="false" MaxLength="10" />
                                <asp:RequiredFieldValidator
                                    runat="server"
                                    ControlToValidate="txtNombre"
                                    ErrorMessage="Ingrese el nombre"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />

                                <asp:RegularExpressionValidator
                                    runat="server"
                                    ControlToValidate="txtNombre"
                                    ValidationExpression="^[\s\S]{0,10}$"
                                    ErrorMessage="El nombre no puede exceder de 10 caracteres"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />
                        </div>
                        <div class="col-md-5 mb-3">
                            <label class="form-label small">Apellidos</label>
                            <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control form-control-sm" ReadOnly="false" MaxLength="20" />
                                <asp:RequiredFieldValidator
                                    runat="server"
                                    ControlToValidate="txtApellido"
                                    ErrorMessage="Ingrese los apellidos"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />

                                <asp:RegularExpressionValidator
                                    runat="server"
                                    ControlToValidate="txtApellido"
                                    ValidationExpression="^[\s\S]{0,20}$"
                                    ErrorMessage="Los apellidos no puede exceder de 20 caracteres"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Título</label>
                            <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control form-control-sm" ReadOnly="false" MaxLength="30" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="txtTitulo"
                                ErrorMessage="Ingrese el título"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator runat="server"
                                ControlToValidate="txtTitulo"
                                ValidationExpression="^[\s\S]{0,30}$"
                                ErrorMessage="El título no puede exceder de 30 caracteres"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Título de cortesía</label>
                            <asp:TextBox ID="txtTituloCortesia" runat="server" CssClass="form-control form-control-sm" ReadOnly="false" MaxLength="25" />
                                <asp:RequiredFieldValidator runat="server"
                                    ControlToValidate="txtTituloCortesia"
                                    ErrorMessage="Ingrese el título de cortesía"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />

                                <asp:RegularExpressionValidator runat="server"
                                    ControlToValidate="txtTituloCortesia"
                                    ValidationExpression="^[\s\S]{0,25}$"
                                    ErrorMessage="El título de cortesía no puede exceder de 25 caracteres"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />
                        </div>

                        <div class="col-md-12 mb-3">
                            <label class="form-label small">Dirección</label>
                            <asp:TextBox ID="txtDireccion" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false" MaxLength="60" />
                                <asp:RequiredFieldValidator runat="server"
                                    ControlToValidate="txtDireccion"
                                    ErrorMessage="Ingrese el domicilio"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />

                                <asp:RegularExpressionValidator runat="server"
                                    ControlToValidate="txtDireccion"
                                    ValidationExpression="^[\s\S]{0,60}$"
                                    ErrorMessage="El domicilio no puede exceder de 60 caracteres"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Ciudad</label>
                            <asp:TextBox ID="txtCiudad" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false" MaxLength="15" />
                                <asp:RequiredFieldValidator runat="server"
                                    ControlToValidate="txtCiudad"
                                    ErrorMessage="Ingrese la ciudad"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />

                                <asp:RegularExpressionValidator runat="server"
                                    ControlToValidate="txtCiudad"
                                    ValidationExpression="^[\s\S]{0,15}$"
                                    ErrorMessage="La ciudad no puede exceder de 15 caracteres"
                                    ValidationGroup="vgEmpleado"
                                    Display="Dynamic"
                                    CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Región</label>
                            <asp:TextBox ID="txtRegion" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false" MaxLength="15" />
                            <asp:RegularExpressionValidator runat="server"
                                ControlToValidate="txtRegion"
                                ValidationExpression="^[\s\S]{0,15}$"
                                ErrorMessage="La región no puede exceder de 15 caracteres"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Código postal</label>
                            <asp:TextBox ID="txtCodigoPostal" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false" MaxLength="10" />
                            <asp:RegularExpressionValidator runat="server"
                                ControlToValidate="txtCodigoPostal"
                                ValidationExpression="^[\s\S]{0,10}$"
                                ErrorMessage="El código postal no puede exceder de 10 caracteres"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label for="txtPais" class="form-label small">País</label>
                            <asp:TextBox ID="txtPais" runat="server"
                                CssClass="form-control form-control-sm"
                                list="listaPaises"
                                autocomplete="off" 
                                placeholder="Seleccione o escriba un país" 
                                MaxLength="15" />

                            <datalist id="listaPaises">
                                <asp:Literal ID="litPaises" runat="server" />
                            </datalist>
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="txtPais"
                                ErrorMessage="Seleccione o escriba un país"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator runat="server"
                                ControlToValidate="txtPais"
                                ValidationExpression="^[\s\S]{0,15}$"
                                ErrorMessage="El país no puede exceder de 15 caracteres"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>

                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Teléfono</label>
                            <asp:TextBox ID="txtTelefono" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false"
                                MaxLength="24" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="txtTelefono"
                                ErrorMessage="Ingrese el teléfono"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator runat="server"
                                ControlToValidate="txtTelefono"
                                ValidationExpression="^[\s\S]{0,24}$"
                                ErrorMessage="El teléfono no puede exceder de 24 caracteres"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Extensión</label>
                            <asp:TextBox ID="txtExtension" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false"
                                MaxLength="4" />
                            <asp:RegularExpressionValidator runat="server"
                                ControlToValidate="txtExtension"
                                ValidationExpression="^[\s\S]{0,4}$"
                                ErrorMessage="La extensión no puede exceder de 4 caracteres"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Fecha de nacimiento</label>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server"
                                TextMode="Date"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="txtFechaNacimiento"
                                ErrorMessage="Ingrese la fecha de nacimiento"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Fecha de contratación</label>
                            <asp:TextBox ID="txtFechaContratacion" runat="server"
                                TextMode="Date"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="txtFechaContratacion"
                                ErrorMessage="Ingrese la fecha de contratación"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Jefe inmediato</label>
                            <asp:DropDownList ID="ddlJefeInmediato" runat="server"
                                CssClass="form-select form-select-sm" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="ddlJefeInmediato"
                                InitialValue=""
                                ErrorMessage="Seleccione a quién reporta el empleado"
                                ValidationGroup="vgEmpleado"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="form-label small">Notas</label>
                            <asp:TextBox ID="txtNotas" runat="server"
                                TextMode="MultiLine"
                                Rows="5"
                                CssClass="form-control form-control-sm"
                                ReadOnly="false"
                                Style="resize:none; overflow-y:auto; max-height:200px;" />
                        </div>
                    </div>

                    <div class="d-flex justify-content-start gap-2">
                        <asp:LinkButton ID="btnActualizar" runat="server"
                            Text="Actualizar"
                            CssClass="btn btn-success btn-sm me-1"
                            ToolTip="Actualizar"
                            ValidationGroup="vgEmpleado"
                            CausesValidation="true"
                            OnClick="btnActualizar_Click">
                            <i class="bi bi-save"></i>
                            <span class="d-none d-md-inline"> Actualizar</span>
                        </asp:LinkButton>

                        <asp:HyperLink ID="lnkCancelar" runat="server"
                            CssClass="btn btn-cancelar btn-sm me-1"
                            ToolTip="Cancelar">
                            <i class="bi bi-x-circle"></i>
                            <span class="d-none d-md-inline"> Cancelar</span>
                        </asp:HyperLink>
                    </div>

                </div>

            </div>

        </ContentTemplate>

        <Triggers>
            <asp:PostBackTrigger ControlID="btnActualizar" />
        </Triggers>

    </asp:UpdatePanel>

    <script src="<%= ResolveUrl("~/Scripts/manejo-foto.js") %>"></script>

    <script>
        document.addEventListener('DOMContentLoaded', function () {
            configurarPreviewImagen(
                '<%= fileFoto.ClientID %>',
                '<%= imgEmpleado.ClientID %>',
                2
            );
        });
    </script>
</asp:Content>
