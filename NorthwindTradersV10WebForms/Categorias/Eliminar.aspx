<%@ Page Title="Eliminar categoría"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="Eliminar.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Categorias.Eliminar" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <asp:UpdatePanel ID="upEliminarCategoria"
        runat="server"
        UpdateMode="Conditional"
        ChildrenAsTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">

                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-trash me-2"></i>
                        Eliminar categoría
                    </h5>
                </div>

                <div class="card-body">

                    <div class="alert alert-warning fs-5">
                        <i class="bi bi-exclamation-triangle-fill me-2"></i>

                        ¿Está seguro de eliminar la categoría con ID:

                        <strong>
                            <asp:Label ID="lblCategoryIDConfirmacion"
                                runat="server" />
                        </strong>

                        - Nombre de la categoría:

                        <strong>
                            <asp:Label ID="lblCategoryNameConfirmacion"
                                runat="server" />
                        </strong>?
                    </div>

                    <asp:Panel ID="pnlMensajeError"
                        runat="server"
                        Visible="false"
                        CssClass="alert alert-danger">

                        <asp:Label ID="lblMensajeError" runat="server" />

                    </asp:Panel>

                    <div class="row">

                        <div class="col-md-2 mb-3">

                            <asp:Label ID="lblCategoryID"
                                runat="server"
                                AssociatedControlID="txtCategoryID"
                                CssClass="form-label small">
                                ID
                            </asp:Label>

                            <asp:TextBox ID="txtCategoryID"
                                runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />

                        </div>

                        <div class="col-md-10 mb-3">

                            <asp:Label ID="lblCategoryName"
                                runat="server"
                                AssociatedControlID="txtCategoryName"
                                CssClass="form-label small">
                                Nombre de la categoría
                            </asp:Label>

                            <asp:TextBox ID="txtCategoryName"
                                runat="server"
                                CssClass="form-control form-control-sm"
                                ReadOnly="true" />

                        </div>

                    </div>

                    <div class="row mb-3">

                        <div class="col-md-12">

                            <asp:Label ID="lblDescription"
                                runat="server"
                                AssociatedControlID="txtDescription"
                                CssClass="form-label small">
                                Descripción
                            </asp:Label>

                            <asp:TextBox ID="txtDescription"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="5"
                                ReadOnly="true"
                                CssClass="form-control form-control-sm"
                                Style="resize:none; overflow-y:auto; max-height:200px;" />

                        </div>

                    </div>

                    <div class="row mb-3">

                        <div class="col-md-12">

                            <asp:Image
                                ID="imgCategoria"
                                runat="server"
                                Visible="true"
                                CssClass="img-thumbnail"
                                AlternateText="Imagen de la categoría"
                                Style="max-width:250px; max-height:250px; width:auto; height:auto;" />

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
