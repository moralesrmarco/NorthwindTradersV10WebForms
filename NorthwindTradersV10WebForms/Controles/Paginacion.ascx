<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Paginacion.ascx.cs" Inherits="NorthwindTradersV10WebForms.Controles.Paginacion" %>

<div class="d-flex align-items-center justify-content-between mb-4">

    <!-- Botones de paginación -->
    <div class="btn-group btn-group-sm">

        <asp:LinkButton
            ID="btnPrimeraPagina"
            runat="server"
            CssClass="btn btn-outline-primary btn-pagina"
            CausesValidation="false"
            OnClick="btnPrimeraPagina_Click"
            ToolTip="Primera página">
            «
        </asp:LinkButton>

        <asp:LinkButton
            ID="btnPaginaAnterior"
            runat="server"
            CssClass="btn btn-outline-primary btn-pagina"
            CausesValidation="false"
            OnClick="btnPaginaAnterior_Click"
            ToolTip="Página anterior">
            ‹
        </asp:LinkButton>

        <asp:Repeater
            ID="rptPaginas"
            runat="server"
            OnItemCommand="rptPaginas_ItemCommand">

            <ItemTemplate>
                <asp:LinkButton
                    ID="btnNumeroPagina"
                    runat="server"
                    CssClass='<%# Convert.ToInt32(Container.DataItem) == ((NorthwindTradersV10WebForms.Controles.Paginacion)Container.NamingContainer.NamingContainer).PageIndex ? "btn btn-primary btn-pagina disabled" : "btn btn-outline-primary btn-pagina" %>'
                    Enabled='<%# Convert.ToInt32(Container.DataItem) != ((NorthwindTradersV10WebForms.Controles.Paginacion)Container.NamingContainer.NamingContainer).PageIndex %>'
                    Text='<%# Container.DataItem %>'
                    CommandName="IrPagina"
                    CommandArgument='<%# Container.DataItem %>'
                    CausesValidation="false" />
            </ItemTemplate>

        </asp:Repeater>

        <asp:LinkButton
            ID="btnPaginaSiguiente"
            runat="server"
            CssClass="btn btn-outline-primary btn-pagina"
            CausesValidation="false"
            OnClick="btnPaginaSiguiente_Click"
            ToolTip="Página siguiente">
            ›
        </asp:LinkButton>

        <asp:LinkButton
            ID="btnUltimaPagina"
            runat="server"
            CssClass="btn btn-outline-primary btn-pagina"
            CausesValidation="false"
            OnClick="btnUltimaPagina_Click"
            ToolTip="Última página">
            »
        </asp:LinkButton>

    </div>

    <!-- Información de paginación -->
    <asp:Label
        ID="lblPaginacion"
        runat="server"
        CssClass="small text-muted" />

</div>
<style>
    .btn-pagina.btn-outline-primary:hover {
        background-color: transparent;
        color: var(--bs-btn-color);
        border-color: var(--bs-btn-border-color);
    }

    .btn-pagina.btn-primary:hover {
        background-color: var(--bs-btn-bg);
        color: var(--bs-btn-color);
        border-color: var(--bs-btn-border-color);
    }

    .btn-pagina.btn-primary.disabled {
        opacity: 1 !important;
        background-color: #0d6efd !important;
        border-color: #0d6efd !important;
        color: #fff !important;
        cursor: default !important;
    }
</style>