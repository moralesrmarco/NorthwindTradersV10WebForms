<%@ Page Title="Error" Language="C#" MasterPageFile="~/Errores/Error.Master"
    AutoEventWireup="true"
    CodeBehind="Error.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Errores.Error" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container py-5">
        <div class="row justify-content-center">
            <div class="col-md-8 col-lg-6">
                <div class="card shadow-sm border-0">
                    <div class="card-body text-center p-4 p-md-5">
                        <i class="bi bi-exclamation-triangle text-danger"
                            style="font-size: 3.5rem;"></i>
                        <h3 class="mt-3 mb-3">Ha ocurrido un error</h3>
                        <p class="text-muted mb-4">
                            Ocurrió un problema inesperado al procesar
                            tu solicitud. Nuestro equipo ha sido informado.
                        </p>
                        <a href="<%= ResolveUrl("~/Inicio.aspx") %>"
                            class="btn btn-primary btn-sm">
                            <i class="bi bi-house-door"></i>
                            Volver al inicio
                        </a>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
