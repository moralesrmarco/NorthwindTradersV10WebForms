<%@ Page Title="Gestión de empleados" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="GestionDeEmpleados.aspx.cs" Inherits="NorthwindTradersV10WebForms.Empleados.GestionDeEmpleados" %>

<%@ Register Src="~/Controles/Paginacion.ascx" TagPrefix="uc" TagName="Paginacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">

        <h2 class="mb-4">Gestión de empleados</h2>

        <asp:UpdatePanel
            ID="upEmpleados"
            runat="server"
            UpdateMode="Conditional">

            <ContentTemplate>
                <asp:HiddenField ID="hfPanelBusquedaAbierto" runat="server"
                    Value="false" />
                <asp:HiddenField ID="hfBusquedaRealizada" runat="server"
                    Value="false" />

                <div id="divMensajeBusqueda" runat="server" visible="false" class="alert alert-danger alert-dismissible fade show" role="alert">
                    <i class="bi bi-exclamation-triangle-fill me-2"></i>
                    <asp:Literal ID="litMensajeBusqueda" runat="server" />
                    <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Cerrar"></button>
                </div>

                <!-- Panel de búsqueda -->
                <div class="card mb-4">

                    <div class="card-header pestaña-buscar">
                        <button
                            class="btn btn-link text-decoration-none p-0"
                            type="button"
                            data-bs-toggle="collapse"
                            data-bs-target="#panelBusqueda"
                            aria-expanded="false"
                            aria-controls="panelBusqueda">
                            <i class="bi bi-search me-2"></i>
                            Buscar empleados
                        </button>
                    </div>

                    <!-- Mensaje inicial -->
                    <div id="panelMensajeBusqueda" class="card-body">
                        <div class="alert alert-info mb-0">
                            <i class="bi bi-info-circle me-2"></i>
                            Seleccione buscar empleados para proporcionar los criterios de búsqueda.
                        </div>
                    </div>

                    <div id="panelBusqueda" class="collapse">
                        <div class="card-body">

                            <div class="row g-3">

                                <div class="col-md-2">
                                    <label for="<%= txtIdIni.ClientID %>" class="form-label">ID inicial</label>
                                    <asp:TextBox ID="txtIdIni" runat="server" CssClass="form-control form-control-sm js-id-inicial" TextMode="Number" />
                                </div>

                                <div class="col-md-2">
                                    <label for="<%= txtIdFin.ClientID %>" class="form-label">ID final</label>
                                    <asp:TextBox ID="txtIdFin" runat="server" CssClass="form-control form-control-sm js-id-final" TextMode="Number" />
                                </div>

                                <div class="col-md-4">
                                    <label for="<%= txtFirstName.ClientID %>" class="form-label">Nombre</label>
                                    <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control form-control-sm" MaxLength="10" />
                                </div>

                                <div class="col-md-4">
                                    <label for="<%= txtLastName.ClientID %>" class="form-label">Apellido</label>
                                    <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control form-control-sm" MaxLength="20" />
                                </div>

                                <div class="col-md-3">
                                    <label for="<%= txtTitle.ClientID %>" class="form-label">Título</label>
                                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control form-control-sm" MaxLength="30" />
                                </div>

                                <div class="col-md-3">
                                    <label for="<%= txtAddress.ClientID %>" class="form-label">Domicilio</label>
                                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control form-control-sm" MaxLength="60" />
                                </div>

                                <div class="col-md-3">
                                    <label for="<%= txtCity.ClientID %>" class="form-label">Ciudad</label>
                                    <asp:TextBox ID="txtCity" runat="server" CssClass="form-control form-control-sm" MaxLength="15" />
                                </div>

                                <div class="col-md-3">
                                    <label for="<%= txtRegion.ClientID %>" class="form-label">Región</label>
                                    <asp:TextBox ID="txtRegion" runat="server" CssClass="form-control form-control-sm" MaxLength="15" />
                                </div>

                                <div class="col-md-3">
                                    <label for="<%= txtPostalCode.ClientID %>" class="form-label">Código postal</label>
                                    <asp:TextBox ID="txtPostalCode" runat="server" CssClass="form-control form-control-sm" MaxLength="10" />
                                </div>

                                <div class="col-md-3">
                                    <label for="<%= txtCountry.ClientID %>" class="form-label">País</label>
                                    <asp:TextBox ID="txtCountry" runat="server" CssClass="form-control form-control-sm" MaxLength="15" />
                                </div>

                                <div class="col-md-3">
                                    <label for="<%= txtPhone.ClientID %>" class="form-label">Teléfono</label>
                                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control form-control-sm" MaxLength="24" />
                                </div>
                        
                                <div class="col-md-3 d-flex align-items-end gap-2">
                                    <asp:LinkButton
                                        ID="btnBuscar"
                                        runat="server"
                                        CssClass="btn btn-primary btn-sm"
                                        CausesValidation="false"
                                        OnClick="btnBuscar_Click"
                                        OnClientClick="return ajustarRangoIdsDesdeBusqueda(this);" >
                                        <i class="bi bi-search"></i>
                                        <span class="d-none d-md-inline"> Buscar</span>
                                    </asp:LinkButton>

                                    <asp:LinkButton
                                        ID="btnLimpiar"
                                        runat="server"
                                        CssClass="btn btn-outline-secondary btn-sm"
                                        CausesValidation="false"
                                        OnClick="btnLimpiar_Click">
                                        <i class="bi bi-eraser"></i>
                                        <span class="d-none d-md-inline"> Limpiar</span>
                                    </asp:LinkButton>
                                </div>
                            </div>

                        </div>
                    </div>

                </div>

                <!-- Acciones -->
                <div class="d-flex justify-content-start mb-3">
                    <asp:LinkButton
                        ID="btnNuevoEmpleado"
                        runat="server"
                        CssClass="btn btn-primary btn-sm"
                        CausesValidation="false"
                        OnClick="btnNuevoEmpleado_Click">
                        <i class="bi bi-plus-circle"></i> 
                        <span class="d-none d-md-inline"> Nuevo empleado</span>
                    </asp:LinkButton>
                </div>

                <!-- Paginación superior -->
                <uc:Paginacion ID="paginacionSuperior" runat="server" />

                <h4 class="mb-0 encabezado-tablas">
                    Empleados
                </h4>

                <div class="table-responsive">

                    <asp:GridView
                        ID="gvEmpleados"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-bordered table-striped"
                        GridLines="None"
                        DataKeyNames="EmployeeID"
                        HeaderStyle-CssClass="encabezado-tabla"
                        EmptyDataText="No se encontraron empleados."
                        EmptyDataRowStyle-CssClass="text-center text-muted"
                        OnRowCommand="gvEmpleados_RowCommand">

                        <Columns>
                            <asp:TemplateField HeaderText="Foto" HeaderStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <asp:Image
                                        ID="imgEmpleado"
                                        runat="server"
                                        ImageUrl='<%# NorthwindTradersV10Common.ImagenHelper.ObtenerImagenEmpleado((byte[])Eval("Photo")) %>'
                                        Width="60px"
                                        Height="60px"
                                        CssClass="rounded"
                                        AlternateText="Fotografía del empleado" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                            <asp:BoundField
                                DataField="EmployeeID"
                                HeaderText="ID"
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-VerticalAlign="Middle"
                                ItemStyle-HorizontalAlign="Center" />

                            <asp:BoundField
                                DataField="FirstName"
                                HeaderText="Nombre"
                                ItemStyle-VerticalAlign="Middle" />

                            <asp:BoundField
                                DataField="LastName"
                                HeaderText="Apellido"
                                ItemStyle-VerticalAlign="Middle" />

                            <asp:BoundField
                                DataField="Country"
                                HeaderText="País" 
                                HeaderStyle-CssClass="text-center"
                                ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle"/>

                            <asp:TemplateField HeaderText="Acciones" HeaderStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <div class="d-flex justify-content-center gap-2">
                                        <asp:LinkButton
                                            ID="btnConsultar"
                                            runat="server"
                                            CssClass="btn btn-sm btn-success me-1"
                                            CausesValidation="false"
                                            CommandName="Consultar"
                                            CommandArgument='<%# Eval("EmployeeID") %>'
                                            ToolTip="Consultar">
                                            <i class="bi bi-eye"></i> 
                                            <span class="d-none d-md-inline"> Consultar</span>
                                        </asp:LinkButton>

                                        <asp:LinkButton
                                            ID="btnEditar"
                                            runat="server"
                                            CssClass="btn btn-sm btn-warning me-1"
                                            CausesValidation="false"
                                            CommandName="Editar"
                                            CommandArgument='<%# Eval("EmployeeID") %>'
                                            ToolTip="Editar">
                                            <i class="bi bi-pencil"></i> 
                                            <span class="d-none d-md-inline"> Editar</span>
                                        </asp:LinkButton>

                                        <asp:LinkButton
                                            ID="btnEliminar"
                                            runat="server"
                                            CssClass="btn btn-sm btn-danger me-1"
                                            CausesValidation="false"
                                            CommandName="Eliminar"
                                            CommandArgument='<%# Eval("EmployeeID") %>'
                                            ToolTip="Eliminar">
                                            <i class="bi bi-trash"></i> 
                                            <span class="d-none d-md-inline"> Eliminar</span>
                                        </asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                            </asp:TemplateField>

                        </Columns>

                        <HeaderStyle CssClass="encabezado-tabla" />
                    </asp:GridView>

                </div>

                <!-- Paginación inferior -->
                <uc:Paginacion ID="paginacionInferior" runat="server" />

            </ContentTemplate>

            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnBuscar" EventName="Click" />
                <asp:AsyncPostBackTrigger ControlID="btnLimpiar" EventName="Click" />
            </Triggers>

        </asp:UpdatePanel>

    </div>

    <script>


document.addEventListener('DOMContentLoaded', function () {
    let hfPanelBusquedaAbierto =
        document.getElementById('<%= hfPanelBusquedaAbierto.ClientID %>');
    let hfBusquedaRealizada =
        document.getElementById('<%= hfBusquedaRealizada.ClientID %>');
    let busquedaRealizada = hfBusquedaRealizada.value === 'true';
    let panelEstabaAbierto = hfPanelBusquedaAbierto.value === 'true';

    const pageRequestManager =
        Sys.WebForms.PageRequestManager.getInstance();

    function configurarPanelBusqueda() {
        const panelBusqueda = document.getElementById('panelBusqueda');
        const panelMensaje = document.getElementById('panelMensajeBusqueda');

        if (!panelBusqueda || !panelMensaje) return;

        panelBusqueda.addEventListener('show.bs.collapse', function () {
            panelEstabaAbierto = true;
            hfPanelBusquedaAbierto.value = 'true';
            panelMensaje.style.display = 'none';
        });

        panelBusqueda.addEventListener('hide.bs.collapse', function (e) {
            if (busquedaRealizada) {
                e.preventDefault();
                return;
            }

            panelEstabaAbierto = false;
            hfPanelBusquedaAbierto.value = 'false';
        });

        panelBusqueda.addEventListener('hidden.bs.collapse', function () {
            panelMensaje.style.display = 'block';
        });
    }

    configurarPanelBusqueda();

    const panelBusquedaInicial =
        document.getElementById('panelBusqueda');

    const panelMensajeInicial =
        document.getElementById('panelMensajeBusqueda');

    if (busquedaRealizada || panelEstabaAbierto) {
        panelBusquedaInicial.classList.add('show');
        panelMensajeInicial.style.display = 'none';
    } else {
        panelBusquedaInicial.classList.remove('show');
        panelMensajeInicial.style.display = 'block';
    }

    pageRequestManager.add_beginRequest(function (sender, args) {
        const elemento = args.get_postBackElement();

        const panelBusqueda = document.getElementById('panelBusqueda');

        if (panelBusqueda) {
            panelEstabaAbierto = panelBusqueda.classList.contains('show');
            hfPanelBusquedaAbierto.value = panelEstabaAbierto.toString();
        }

        if (elemento &&
            (elemento.id === '<%= btnBuscar.ClientID %>' ||
            elemento.id === '<%= btnLimpiar.ClientID %>')) {

            busquedaRealizada = true;
            panelEstabaAbierto = true;

            hfBusquedaRealizada.value = 'true';
            hfPanelBusquedaAbierto.value = 'true';
        }
    });

    pageRequestManager.add_endRequest(function () {
        hfPanelBusquedaAbierto =
            document.getElementById('<%= hfPanelBusquedaAbierto.ClientID %>');
        hfBusquedaRealizada =
            document.getElementById('<%= hfBusquedaRealizada.ClientID %>');
        configurarPanelBusqueda();
        hfPanelBusquedaAbierto.value = panelEstabaAbierto.toString();
        hfBusquedaRealizada.value = busquedaRealizada.toString();
        const panelBusqueda = document.getElementById('panelBusqueda');
        const panelMensaje = document.getElementById('panelMensajeBusqueda');

        if (!panelBusqueda || !panelMensaje) return;

        if (busquedaRealizada || panelEstabaAbierto) {
            panelBusqueda.classList.add('show');
            panelBusqueda.classList.remove('collapsing');
            panelBusqueda.style.height = '';
            panelMensaje.style.display = 'none';
        } else {
            panelBusqueda.classList.remove('show');
            panelBusqueda.classList.remove('collapsing');
            panelBusqueda.style.height = '';
            panelMensaje.style.display = 'block';
        }
    });
});



    </script>

</asp:Content>
