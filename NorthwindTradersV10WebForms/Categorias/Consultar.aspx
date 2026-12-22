<%@ Page Title="Consulta de categoría" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Consultar.aspx.cs" Inherits="NorthwindTradersV10WebForms.Categorias.Consultar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="card shadow-sm">

        <div class="card-header encabezado-card">
            <h5 class="mb-0">
                <i class="bi bi-tags-fill me-2"></i>
                Detalle de la categoría
            </h5>
        </div>

        <div class="card-body">

            <asp:Panel
                ID="pnlMensajeError"
                runat="server"
                Visible="false"
                CssClass="alert alert-danger">

                <asp:Literal ID="litMensajeError" runat="server" />

            </asp:Panel>

            <div class="row mb-3">
                <div class="col-md-12">

                    <asp:Label
                        ID="lblCategoryID"
                        runat="server"
                        AssociatedControlID="txtCategoryID"
                        CssClass="form-label small">
                        ID
                    </asp:Label>

                    <asp:TextBox
                        ID="txtCategoryID"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />

                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-12">

                    <asp:Label
                        ID="lblCategoryName"
                        runat="server"
                        AssociatedControlID="txtCategoryName"
                        CssClass="form-label small">
                        Nombre
                    </asp:Label>

                    <asp:TextBox
                        ID="txtCategoryName"
                        runat="server"
                        CssClass="form-control form-control-sm"
                        ReadOnly="true" />

                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-12">

                    <asp:Label
                        ID="lblDescription"
                        runat="server"
                        AssociatedControlID="txtDescription"
                        CssClass="form-label small">
                        Descripción
                    </asp:Label>

                    <asp:TextBox
                        ID="txtDescription"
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
                        Width="250px"
                        Height="250px"
                        CssClass="img-thumbnail"
                        AlternateText="Imagen de la categoría" 
                        Style="max-width:250px; max-height:250px; width:auto; height:auto;"/>

                </div>
            </div>

            <div class="row mb-3">
                <div class="col-md-12">

                    <asp:HyperLink
                        ID="lnkRegresar"
                        runat="server"
                        CssClass="btn btn-sm btn-success me-1"
                        ToolTip="Regresar">

                        <i class="bi bi-arrow-left"></i>

                        <span class="d-none d-md-inline">Regresar</span>

                    </asp:HyperLink>

                </div>
            </div>

        </div>
    </div>

</asp:Content>
