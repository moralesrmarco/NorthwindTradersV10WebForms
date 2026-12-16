<%@ Page Title="Consulta de empleado" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Consultar.aspx.cs" Inherits="NorthwindTradersV10WebForms.Empleados.Consultar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-person-lines-fill me-2"></i>
                Detalle del empleado
            </h5>
        </div>

        <div class="card-body">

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
                    <asp:HyperLink ID="lnkJefeInmediato" runat="server"
                        CssClass="form-control form-control-sm"
                        Visible="false" />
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
                <asp:HyperLink ID="lnkRegresar" runat="server"
                    CssClass="btn btn-success btn-sm me-1"
                    ToolTip="Regresar">
                    <i class="bi bi-arrow-left"></i> 
                    <span class="d-none d-md-inline"> Regresar</span>
                </asp:HyperLink>

                <asp:LinkButton ID="btnImprimir" runat="server"
                    Text="Imprimir"
                    CssClass="btn btn-primary btn-sm me-1"
                    ToolTip="Imprimir"
                    OnClientClick="return imprimirEmpleado();">
                    <i class="bi bi-printer"></i>
                    <span class="d-none d-md-inline"> Imprimir</span>
                </asp:LinkButton>
            </div>

        </div>
    </div>

    <script>
        function imprimirEmpleado() {

            const id = document.getElementById(
                '<%= txtId.ClientID %>'
            ).value;

            if (!id || isNaN(id) || parseInt(id) <= 0) {
                return false;
            }

            const url = 'RptEmpleado.aspx?id=' + encodeURIComponent(id);

            openCenteredPopup(
                url,
                'ReporteEmpleado',
                900,
                700
            );

            return false;
        }

        function openCenteredPopup(url, title, w, h) {

            const dualScreenLeft =
                window.screenLeft !== undefined ? window.screenLeft : window.screenX;

            const dualScreenTop =
                window.screenTop !== undefined ? window.screenTop : window.screenY;

            const width =
                window.innerWidth ||
                document.documentElement.clientWidth ||
                screen.width;

            const height =
                window.innerHeight ||
                document.documentElement.clientHeight ||
                screen.height;

            const left = ((width / 2) - (w / 2)) + dualScreenLeft;
            const top = ((height / 2) - (h / 2)) + dualScreenTop;

            const newWindow = window.open(
                url,
                title,
                'scrollbars=yes,resizable=yes,toolbar=no,location=no,status=no,menubar=no,width='
                + w +
                ',height='
                + h +
                ',top='
                + top +
                ',left='
                + left
            );

            if (window.focus && newWindow) {
                newWindow.focus();
                    }
                }
    </script>
</asp:Content>
