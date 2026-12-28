<%@ Page Title="Gestión de usuarios" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdministracionUsuarios.aspx.cs" Inherits="NorthwindTradersV10WebForms.Administracion.AdministracionUsuarios" %>
<%@ Register
    Src="~/Controles/Paginacion.ascx"
    TagPrefix="uc"
    TagName="Paginacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

        <asp:UpdatePanel ID="upGestionUsuarios" runat="server"
            UpdateMode="Conditional"
            ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h3>
                    <i class="bi bi-people me-2"></i>
                    Gestión de usuarios
                </h3>
            </div>
            <div class="card-body">

                <%-- BÚSQUEDA DE USUARIOS: ANCHO COMPLETO --%>
                <ul class="nav nav-tabs mb-0">
                    <li class="nav-item small">
                        <span class="nav-link active pestaña-buscar">
                            <i class="bi bi-search"></i>
                            Buscar un usuario
                        </span>
                    </li>
                </ul>

                <div class="border border-top-0 p-3 mb-4">

            
                    <div class="row align-items-end">

                        <div class="col-md-1">
                            <label for="txtIdIni" class="form-label">Id inicial</label>
                            <asp:TextBox
                                ID="txtIdIni"
                                runat="server"
                                TextMode="Number"
                                CssClass="form-control js-id-inicial" />
                        </div>

                        <div class="col-md-1">
                            <label for="txtIdFin" class="form-label">Id final</label>
                            <asp:TextBox
                                ID="txtIdFin"
                                runat="server"
                                TextMode="Number"
                                CssClass="form-control js-id-final" />
                        </div>

                        <div class="col-md-2">
                            <label for="txtPaterno" class="form-label">Apellido paterno</label>
                            <asp:TextBox
                                ID="txtPaterno"
                                runat="server"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-2">
                            <label for="txtMaterno" class="form-label">Apellido materno</label>
                            <asp:TextBox
                                ID="txtMaterno"
                                runat="server"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-2">
                            <label for="txtNombres" class="form-label">Nombres</label>
                            <asp:TextBox
                                ID="txtNombres"
                                runat="server"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-2">
                            <label for="txtNombreUsuario" class="form-label">Usuario</label>
                            <asp:TextBox
                                ID="txtNombreUsuario"
                                runat="server"
                                CssClass="form-control" />
                        </div>

                        <div class="col-md-2">
                            <asp:LinkButton
                                ID="btnBuscar"
                                runat="server"
                                CssClass="btn btn-sm btn-buscar"
                                OnClick="btnBuscar_Click"
                                OnClientClick="return ajustarRangoIdsDesdeBusqueda(this);">
                                <i class="bi bi-search"></i>
                                Buscar
                            </asp:LinkButton>

                            <asp:LinkButton
                                ID="btnLimpiar"
                                runat="server"
                                CssClass="btn btn-sm btn-primary"
                                OnClick="btnLimpiar_Click">
                                <i class="bi bi-eraser"></i>
                                Limpiar
                            </asp:LinkButton>
                        </div>

                    </div>

                </div>

                <%-- PAGINACIÓN SUPERIOR --%>
                <div class="row">
                    <div class="col-md-7">

                        <uc:Paginacion
                            ID="paginacionSuperior"
                            runat="server" />

                    </div>
                    <div class="col-md-5">
                    </div>
                </div>

                <%-- TABLA Y FORMULARIO --%>
                <div class="row">

                    <div class="col-md-7">

                
                        <h4 class="mb-0 encabezado-tablas">
                            <i class="bi bi-people me-2"></i>Usuarios
                        </h4>

                        <div class="table-responsive">

                            <asp:GridView ID="gvUsuarios" runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table table-bordered table-striped"
                                GridLines="None"
                                EmptyDataText="No se encontraron usuarios."
                                HeaderStyle-CssClass="encabezado-tabla"
                                HeaderStyle-HorizontalAlign="Left"
                                RowStyle-CssClass="align-middle"
                                OnRowCommand="gvUsuarios_RowCommand">

                                <Columns>

                                    <asp:BoundField
                                        DataField="Id"
                                        HeaderText="ID"
                                        ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-HorizontalAlign="Center" />

                                    <asp:TemplateField HeaderText="Nombre">
                                        <ItemTemplate>
                                            <%# Eval("Nombres") %>
                                            <%# Eval("Paterno") %>
                                            <%# Eval("Materno") %>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:BoundField
                                        DataField="NombreUsuario"
                                        HeaderText="Usuario" />

                                    <asp:TemplateField HeaderText="Estatus">
                                        <ItemTemplate>
                                            <span class='badge <%# Convert.ToBoolean(Eval("Estatus")) ? "bg-success" : "bg-danger" %>'>
                                                <%# Convert.ToBoolean(Eval("Estatus")) ? "Activo" : "Inactivo" %>
                                            </span>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>

                            
                                    <asp:TemplateField HeaderText="Acciones">
                                        <ItemTemplate>

                                            <asp:LinkButton
                                                ID="btnModificar"
                                                runat="server"
                                                CssClass='<%# Convert.ToInt32(Eval("Id")) == 1 || Convert.ToInt32(Eval("Id")) == 90
                                                    ? "btn btn-sm btn-outline-primary disabled"
                                                    : "btn btn-sm btn-outline-primary" %>'
                                                CommandName="Modificar"
                                                CommandArgument='<%# Eval("Id") %>'
                                                CausesValidation="false"
                                                Enabled='<%# Convert.ToInt32(Eval("Id")) != 1 && Convert.ToInt32(Eval("Id")) != 90 %>'
                                                ToolTip="Modificar">
                                                <i class="bi bi-pencil"></i>
                                            </asp:LinkButton>

                                            <asp:LinkButton
                                                ID="btnEliminar"
                                                runat="server"
                                                CssClass='<%# Convert.ToInt32(Eval("Id")) == 1 || Convert.ToInt32(Eval("Id")) == 90
                                                    ? "btn btn-sm btn-outline-danger disabled"
                                                    : "btn btn-sm btn-outline-danger" %>'
                                                CommandName="Eliminar"
                                                CommandArgument='<%# Eval("Id") %>'
                                                CausesValidation="false"
                                                Enabled='<%# Convert.ToInt32(Eval("Id")) != 1 && Convert.ToInt32(Eval("Id")) != 90 %>'
                                                ToolTip="Eliminar">
                                                <i class="bi bi-trash"></i>
                                            </asp:LinkButton>

                                        </ItemTemplate>

                                        <ItemStyle HorizontalAlign="Center" />
                                        <HeaderStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>



                                </Columns>

                            </asp:GridView>

                        </div>

                        <uc:Paginacion
                            ID="paginacionInferior"
                            runat="server" />


                    </div>

                    <div class="col-md-5">


                        <div class="card shadow-sm">
                            <div class="card-header encabezado-usuario">
                                <h5 class="mb-0">
                                    <i id="icoTituloFormulario"
                                        runat="server"
                                        class="bi bi-person-plus-fill me-2"></i>

                                    <asp:Label ID="lblTituloFormulario"
                                        runat="server"
                                        Text="Registrar usuario" />
                                </h5>
                            </div>

                            <div class="card-body">
                    
                                <div id="divMensajeFormulario" runat="server" class="alert alert-danger small mb-3" role="alert" visible="false">
                                    <asp:Label ID="lblMensajeFormulario" runat="server"
                                        EnableViewState="false" />
                                </div>


                                <asp:Panel ID="pnlEdicionUsuario" runat="server">

                                    <div class="row g-2 mb-3">
                                        <div class="col-md-6">
                                                <label for="txtPaternoEdicion" class="form-label">Apellido paterno</label>
                                                <asp:TextBox ID="txtPaternoEdicion" runat="server"
                                                    CssClass="form-control form-control-sm" MaxLength="50" />
                                            </div>

                                            <div class="col-md-6">
                                                <label for="txtMaternoEdicion" class="form-label">Apellido materno</label>
                                                <asp:TextBox ID="txtMaternoEdicion" runat="server"
                                                    CssClass="form-control form-control-sm" MaxLength="50" />
                                            </div>
                                    </div>
                                    <div class="mb-3">
                                        <label for="txtNombresEdicion" class="form-label">Nombres</label>
                                        <asp:TextBox ID="txtNombresEdicion" runat="server"
                                            CssClass="form-control form-control-sm" MaxLength="100" />
                                    </div>

                                    <div class="mb-3">
                                        <label for="txtNombreUsuarioEdicion" class="form-label">Usuario</label>
                                        <asp:TextBox ID="txtNombreUsuarioEdicion" runat="server"
                                            CssClass="form-control form-control-sm" MaxLength="50" />
                                    </div>

                                    <div class="mb-3">
                                        <label for="txtPasswordEdicion" class="form-label">Contraseña</label>
                                        <asp:TextBox ID="txtPasswordEdicion" runat="server"
                                            CssClass="form-control form-control-sm" TextMode="Password" />
                                    </div>

                                    <div class="mb-3">
                                        <label for="txtConfirmarPasswordEdicion" class="form-label">Confirmar contraseña</label>
                                        <asp:TextBox ID="txtConfirmarPasswordEdicion" runat="server"
                                            CssClass="form-control form-control-sm" TextMode="Password" />
                                    </div>


                                    <div class="mb-3">
                                        <asp:CheckBox ID="chkEstatusEdicion" runat="server"
                                            Text="Activo"
                                            Checked="true" />
                                    </div>

                                    <asp:HiddenField ID="hfRowVersion" runat="server" />
                                    <asp:HiddenField ID="hfIdEdicion" runat="server" />

                                </asp:Panel>

                                <asp:Panel ID="pnlEliminarUsuario" runat="server" Visible="false">

                                    <div class="alert alert-warning small">
                                        <i class="bi bi-exclamation-triangle-fill"></i>
                                        Al eliminar este usuario también se eliminarán los permisos que tiene asignados.
                                    </div>

                                    <div class="row g-2 mb-3">
                                        <div class="col-md-6">
                                            <label class="form-label">Apellido paterno</label>
                                            <asp:TextBox ID="txtPaternoEliminar" runat="server"
                                                CssClass="form-control form-control-sm" ReadOnly="true" />
                                        </div>

                                        <div class="col-md-6">
                                            <label class="form-label">Apellido materno</label>
                                            <asp:TextBox ID="txtMaternoEliminar" runat="server"
                                                CssClass="form-control form-control-sm" ReadOnly="true" />
                                        </div>
                                    </div>

                                    <div class="mb-3">
                                        <label class="form-label">Nombres</label>
                                        <asp:TextBox ID="txtNombresEliminar" runat="server"
                                            CssClass="form-control form-control-sm" ReadOnly="true" />
                                    </div>

                                    <div class="mb-3">
                                        <label class="form-label">Usuario</label>
                                        <asp:TextBox ID="txtNombreUsuarioEliminar" runat="server"
                                            CssClass="form-control form-control-sm" ReadOnly="true" />
                                    </div>

                                    <div class="mb-3">
                                        <asp:CheckBox ID="chkEstatusEliminar" runat="server"
                                            Text="Activo"
                                            Enabled="false" />
                                    </div>

                                    <asp:HiddenField ID="hfIdEliminar" runat="server" />
                                    <asp:HiddenField ID="hfRowVersionEliminar" runat="server" />

                                </asp:Panel>


                                <div class="mt-3 d-flex align-items-center gap-2">

                                    <asp:Panel ID="pnlBotonCrear" runat="server" CssClass="d-inline">
                                        
                                            <asp:LinkButton ID="btnCrearUsuario" runat="server"
                                            CssClass="btn btn-sm btn-primary"
                                            OnClick="btnCrearUsuario_Click"
                                            CausesValidation="false">
                                            <i class="bi bi-person-plus"></i>
                                            Registrar usuario
                                        </asp:LinkButton>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlBotonModificar" runat="server" CssClass="d-inline" Visible="false">
                                        <asp:LinkButton ID="btnGuardarUsuario" runat="server"
                                            CssClass="btn btn-sm btn-primary"
                                            Enabled="true"
                                            OnClick="btnGuardarUsuario_Click"
                                            CausesValidation="false">
                                            <i class="bi bi-save"></i>
                                            Guardar cambios
                                        </asp:LinkButton>
                                    </asp:Panel>

                                    <asp:Panel ID="pnlBotonEliminar" runat="server" CssClass="d-inline" Visible="false">
                                        <asp:LinkButton ID="btnEliminarUsuario" runat="server"
                                            CssClass="btn btn-sm btn-danger"
                                            OnClick="btnEliminarUsuario_Click"
                                            CausesValidation="false">
                                            <i class="bi bi-trash"></i>
                                            Eliminar
                                        </asp:LinkButton>
                                    </asp:Panel>

                                    <asp:LinkButton ID="btnCancelarUsuario" runat="server"
                                        CssClass="btn btn-sm btn-cancelar"
                                        OnClick="btnCancelarUsuario_Click"
                                        CausesValidation="false">
                                        <i class="bi bi-x-circle"></i> Cancelar
                                    </asp:LinkButton>
                                </div>

                            </div>

                        </div>


                    </div>

                </div>

            </div>
            </div>
            </div>
        </ContentTemplate>

    </asp:UpdatePanel>

</asp:Content>
