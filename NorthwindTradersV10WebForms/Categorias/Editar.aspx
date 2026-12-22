<%@ Page Title="Editar categoría"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Editar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Categorias.Editar" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <asp:UpdatePanel ID="upEditarCategoria"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">

                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-pencil-square me-2"></i>
                        Editar categoría
                    </h5>
                </div>

                <div class="card-body">

                    <asp:Panel ID="pnlMensajeError"
                        runat="server"
                        Visible="false"
                        CssClass="alert alert-danger">

                        <asp:Label ID="lblMensajeError" runat="server" />

                    </asp:Panel>

                    <div class="row">

                        <%-- Imagen de la categoría --%>
                        <div class="col-md-12 mb-3 d-flex align-items-end">

                            <asp:Image ID="imgCategoria"
                                runat="server"
                                AlternateText="Imagen de la categoría"
                                CssClass="img-thumbnail"
                                Style="max-width:150px; max-height:150px; width:auto; height:auto;" />

                            <asp:FileUpload ID="fileImagen"
                                runat="server"
                                CssClass="d-none"
                                accept="image/jpeg,image/png,image/gif,image/webp" />

                            <asp:Panel ID="pnlCargarImagen"
                                runat="server">

                                <asp:Panel ID="pnlImagenProtegida"
                                    runat="server"
                                    Visible="false">

                                    <button type="button"
                                        class="btn btn-outline-primary btn-sm me-1 ms-2 disabled"
                                        style="padding:2px 6px; font-size:0.7rem;"
                                        disabled>

                                        <i class="bi bi-camera"></i>
                                        Imagen protegida

                                    </button>

                                </asp:Panel>

                                <asp:Panel ID="pnlCambiarImagen"
                                    runat="server">

                                    <button type="button"
                                        class="btn btn-primary ms-2"
                                        style="padding:2px 6px; font-size:0.7rem;"
                                        onclick="document.getElementById('<%= fileImagen.ClientID %>').click();">

                                        <i class="bi bi-camera"></i>
                                        Cambiar imagen...

                                    </button>

                                </asp:Panel>

                            </asp:Panel>

                            <asp:Panel ID="pnlImagenDeshabilitada"
                                runat="server"
                                Visible="false">

                                <button type="button"
                                    class="btn btn-outline-primary btn-sm me-1 ms-2 disabled"
                                    style="padding:2px 6px; font-size:0.7rem;"
                                    disabled>

                                    <i class="bi bi-camera"></i>
                                    Cambiar imagen...

                                </button>

                            </asp:Panel>

                        </div>

                        <%-- Nombre de la categoría --%>
                        <div class="col-md-12 mb-3">

                            <label class="form-label small">
                                Nombre de la categoría
                            </label>

                            <asp:TextBox ID="txtCategoryName"
                                runat="server"
                                CssClass="form-control form-control-sm"
                                MaxLength="15" />

                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtCategoryName"
                                ErrorMessage="Ingrese el nombre de la categoría"
                                ValidationGroup="vgCategoria"
                                Display="Dynamic"
                                CssClass="text-danger" />

                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtCategoryName"
                                ValidationExpression="^[\s\S]{0,15}$"
                                ErrorMessage="El nombre de la categoría no puede exceder de 15 caracteres"
                                ValidationGroup="vgCategoria"
                                Display="Dynamic"
                                CssClass="text-danger" />

                        </div>

                        <%-- Descripción --%>
                        <div class="col-md-12 mb-3">

                            <label class="form-label small">
                                Descripción
                            </label>

                            <asp:TextBox ID="txtDescription"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="5"
                                CssClass="form-control form-control-sm"
                                Style="resize:none; overflow-y:auto; max-height:200px;" />

                        </div>

                    </div>

                    <div class="d-flex justify-content-start gap-2">

                        <asp:LinkButton ID="btnActualizar"
                            runat="server"
                            CssClass="btn btn-success btn-sm"
                            ToolTip="Actualizar"
                            ValidationGroup="vgCategoria"
                            CausesValidation="true"
                            OnClick="btnActualizar_Click">

                            <i class="bi bi-save"></i>
                            <span class="d-none d-md-inline"> Actualizar</span>

                        </asp:LinkButton>

                        <asp:HyperLink ID="lnkCancelar"
                            runat="server"
                            CssClass="btn btn-cancelar btn-sm"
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
                '<%= fileImagen.ClientID %>',
                '<%= imgCategoria.ClientID %>',
                2
            );
        });
    </script>

</asp:Content>
