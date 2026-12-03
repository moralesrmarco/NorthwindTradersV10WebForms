<%@ Page Title="Acceso Denegado"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="AccessDenied.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Account.AccessDenied" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <div class="container-fluid text-center">

        <img src="<%= ResolveUrl("~/Images/LogoNorthwindGde.png") %>"
            alt="Logo Northwind Traders"
            class="img-fluid" />

        <p>&nbsp;</p>

        <img src="<%= ResolveUrl("~/Images/NorthwindTradersAccesoDenegado.png") %>"
            alt="Acceso Denegado"
            class="img-fluid" />

        <p class="mt-3 fs-5">
            No tienes permisos para acceder a esta página.
        </p>

    </div>

</asp:Content>