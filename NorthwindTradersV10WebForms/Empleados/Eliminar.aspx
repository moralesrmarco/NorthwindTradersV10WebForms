<%@ Page Title="Eliminar empleado" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Eliminar.aspx.cs" Inherits="NorthwindTradersV10WebForms.Empleados.Eliminar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <asp:UpdatePanel ID="upEliminarEmpleado" runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">

                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-trash me-2"></i>
                        Eliminar empleado
                    </h5>
                </div>

                <div class="card-body">

                    <div class="alert alert-warning fs-5">
                        <i class="bi bi-exclamation-triangle-fill me-2"></i>
                        ¿Está seguro de eliminar el empleado con ID:
                        <strong><asp:Label ID="lblIdEmpleado" runat="server" /></strong>
                        - Nombre de empleado:
                        <strong><asp:Label ID="lblNombreEmpleado" runat="server" /></strong>?
                    </div>

                    <asp:Panel ID="pnlMensajeError" runat="server" Visible="false"
                        CssClass="alert alert-danger">
                        <asp:Label ID="lblMensajeError" runat="server" />
                    </asp:Panel>

                    <div class="row">
                        <div class="col-md-12 mb-3">
                            <asp:Image ID="imgEmpleado" runat="server"
                                AlternateText="Foto del empleado"
                                CssClass="img-thumbnail float-start"
                                Style="max-width:150px; max-height:150px;" />
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-2 mb-3">
                            <label class="form-label small">ID</label>
                            <asp:TextBox ID="txtId" runat="server"
                                        CssClass="form-control form-control-sm"
                                        ReadOnly="true" /> 
                        </div>
                        <div class="col-md-5 mb-3">
                            <label class="form-label small">Nombre</label>
                            <asp:TextBox ID="txtNombre" runat="server"
                                        CssClass="form-control form-control-sm"
                                        ReadOnly="true" />
                        </div>
                        <div class="col-md-5 mb-3">
                            <label class="form-label small">Apellidos</label>
                            <asp:TextBox ID="txtApellido" runat="server" CssClass="form-control form-control-sm" ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Título</label>
                            <asp:TextBox ID="txtTitulo" runat="server" CssClass="form-control form-control-sm" ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Título de cortesía</label>
                            <asp:TextBox ID="txtTituloCortesia" runat="server" CssClass="form-control form-control-sm" ReadOnly="true" />
                        </div>

                        <div class="col-md-12 mb-3">
                            <label class="form-label small">Dirección</label>
                            <asp:TextBox ID="txtDireccion" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Ciudad</label>
                            <asp:TextBox ID="txtCiudad" runat="server"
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
                            <asp:TextBox ID="txtCodigoPostal" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">País</label>
                            <asp:TextBox ID="txtPais" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Teléfono</label>
                            <asp:TextBox ID="txtTelefono" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Extensión</label>
                            <asp:TextBox ID="txtExtension" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Fecha de nacimiento</label>
                            <asp:TextBox ID="txtFechaNacimiento" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Fecha de contratación</label>
                            <asp:TextBox ID="txtFechaContratacion" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />
                        </div>
                        <div class="col-md-4 mb-3">
                            <label class="form-label small">Jefe inmediato</label>
                            <asp:TextBox ID="txtJefeInmediato" runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />
                        </div>
                        <div class="col-md-12 mb-3">
                            <label class="form-label small">Notas</label>
                            <asp:TextBox ID="txtNotas" runat="server"
                                TextMode="MultiLine"
                                Rows="5"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true"
                                Style="resize:none; overflow-y:auto; max-height:200px;" />
                        </div>
                    </div>

                    <div class="d-flex justify-content-start gap-2">
                        <asp:LinkButton ID="btnEliminar" runat="server"
                            Text="Eliminar"
                            CssClass="btn btn-danger btn-sm me-1"
                            ToolTip="Eliminar"
                            OnClick="btnEliminar_Click">
                            <i class="bi bi-trash"></i>
                            <span class="d-none d-md-inline"> Eliminar</span>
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
    </asp:UpdatePanel>

</asp:Content>
