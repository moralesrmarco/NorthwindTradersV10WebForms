<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdministracionPermisos.aspx.cs" Inherits="NorthwindTradersV10WebForms.Administracion.AdministracionPermisos" %>
<%@ Register
    Src="~/Controles/Paginacion.ascx"
    TagPrefix="uc"
    TagName="Paginacion" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="upGestionPermisos" runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

    <ContentTemplate>

        <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h3>
                    <i class="bi bi-key-fill me-2"></i>
                    Gestión de permisos
                </h3>
            </div>
            <div class="card-body">


            <%-- BÚSQUEDA DE USUARIOS --%>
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
                        <asp:TextBox ID="txtIdIni" runat="server"
                            TextMode="Number"
                            CssClass="form-control js-id-inicial" />
                    </div>

                    <div class="col-md-1">
                        <label for="txtIdFin" class="form-label">Id final</label>
                        <asp:TextBox ID="txtIdFin" runat="server"
                            TextMode="Number"
                            CssClass="form-control js-id-final" />
                    </div>

                    <div class="col-md-2">
                        <label for="txtPaterno" class="form-label">Apellido paterno</label>
                        <asp:TextBox ID="txtPaterno" runat="server"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-2">
                        <label for="txtMaterno" class="form-label">Apellido materno</label>
                        <asp:TextBox ID="txtMaterno" runat="server"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-2">
                        <label for="txtNombres" class="form-label">Nombres</label>
                        <asp:TextBox ID="txtNombres" runat="server"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-2">
                        <label for="txtNombreUsuario" class="form-label">Usuario</label>
                        <asp:TextBox ID="txtNombreUsuario" runat="server"
                            CssClass="form-control" />
                    </div>

                    <div class="col-md-2">
                        <asp:LinkButton ID="btnBuscar" runat="server"
                            CssClass="btn btn-sm btn-buscar"
                            OnClick="btnBuscar_Click"
                            OnClientClick="return ajustarRangoIdsDesdeBusqueda(this);">
                            <i class="bi bi-search"></i>
                            Buscar
                        </asp:LinkButton>

                        <asp:LinkButton ID="btnLimpiar" runat="server"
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
                <div class="col-md-6">
                    <uc:Paginacion
                        ID="paginacionSuperior"
                        runat="server" />
                </div>
                <div class="col-md-5">
                </div>
            </div>

            <%-- TABLA DE USUARIOS Y ADMINISTRACIÓN DE PERMISOS --%>
            <div class="row">

                <div class="col-md-6">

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
                                            ID="btnSeleccionar"
                                            runat="server"
                                            CssClass='<%# !Convert.ToBoolean(Eval("Estatus")) || Convert.ToInt32(Eval("Id")) == 1 || Convert.ToInt32(Eval("Id")) == 90
                                                ? "btn btn-sm btn-outline-primary disabled"
                                                : "btn btn-sm btn-outline-primary" %>'
                                            CommandName="Seleccionar"
                                            CommandArgument='<%# Eval("Id") %>'
                                            CausesValidation="false"
                                            Enabled='<%# Convert.ToBoolean(Eval("Estatus")) && Convert.ToInt32(Eval("Id")) != 1 && Convert.ToInt32(Eval("Id")) != 90 %>'
                                            ToolTip="Seleccionar">
                                            <i class="bi bi-check-circle"></i>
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

                <div class="col-md-6">

                    <div class="card shadow-sm">

                        <div class="card-header encabezado-usuario">
                            <h4 class="mb-0">
                                <i class="bi bi-key me-2"></i>Permisos
                            </h4>
                        </div>

                        <div class="card-body">

                            <div id="divMensajePermisos" runat="server"
                                class="alert alert-danger alert-dismissible fade show"
                                role="alert" visible="false">
                                <asp:Label ID="lblMensajePermisos" runat="server"
                                    EnableViewState="false" />
                            </div>

                            <div class="mb-3">
                                <label class="form-label">Usuario seleccionado</label>

                                <asp:Label ID="lblUsuarioSeleccionado" runat="server"
                                    CssClass="form-control form-control-sm bg-light"
                                    Text="Seleccione un usuario para administrar sus permisos" />
                            </div>

                            <asp:HiddenField ID="hfIdUsuarioSeleccionado" runat="server" />

                            <%-- FILA DE ETIQUETAS --%>
                            <div class="row g-2 mb-1">

                                <div class="col-md-5">
                                    <label for="lstCatalogoPermisos" class="form-label">
                                        Catálogo de permisos
                                    </label>
                                </div>

                                <div class="col-md-2"></div>

                                <div class="col-md-5">
                                    <label for="lstPermisosConcedidos" class="form-label">
                                        Permisos concedidos
                                    </label>
                                </div>

                            </div>

                            <%-- FILA DE LISTAS Y BOTONES --%>
                            <div class="row g-2 align-items-stretch">

                                <div class="col-md-5">
                                    <asp:ListBox ID="lstCatalogoPermisos" runat="server"
                                        CssClass="form-select form-select-sm"
                                        SelectionMode="Multiple"
                                        Rows="10" />
                                </div>

                                <div class="col-md-2 d-flex flex-column justify-content-center align-items-center gap-2">

                                    <asp:LinkButton ID="btnConcederPermiso" runat="server"
                                        CssClass="btn btn-sm btn-success"
                                        OnClick="btnConcederPermiso_Click"
                                        CausesValidation="false"
                                        ToolTip="Conceder permiso seleccionado">
                                        <i class="bi bi-arrow-right-circle"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnQuitarPermiso" runat="server"
                                        CssClass="btn btn-sm btn-warning"
                                        OnClick="btnQuitarPermiso_Click"
                                        CausesValidation="false"
                                        ToolTip="Quitar permiso seleccionado">
                                        <i class="bi bi-arrow-left-circle"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnConcederTodos" runat="server"
                                        CssClass="btn btn-sm btn-outline-primary"
                                        OnClick="btnConcederTodos_Click"
                                        CausesValidation="false"
                                        ToolTip="Conceder todos los permisos">
                                        <i class="bi bi-arrow-right-square"></i>
                                    </asp:LinkButton>

                                    <asp:LinkButton ID="btnQuitarTodos" runat="server"
                                        CssClass="btn btn-sm btn-outline-danger"
                                        OnClick="btnQuitarTodos_Click"
                                        CausesValidation="false"
                                        ToolTip="Quitar todos los permisos">
                                        <i class="bi bi-arrow-left-square"></i>
                                    </asp:LinkButton>

                                </div>

                                <div class="col-md-5">
                                    <asp:ListBox ID="lstPermisosConcedidos" runat="server"
                                        CssClass="form-select form-select-sm"
                                        SelectionMode="Multiple"
                                        Rows="10" />
                                </div>

                            </div>

                        </div> <%-- card-body --%>

                    </div> <%-- card --%>

                </div> <%-- col-md-6 --%>

            </div> <%--div class="row"--%>

        </div>
        </div>
        </div>
    </ContentTemplate>

</asp:UpdatePanel>
</asp:Content>
