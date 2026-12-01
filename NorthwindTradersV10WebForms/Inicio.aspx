<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Inicio.aspx.cs" Inherits="NorthwindTradersV10WebForms.Inicio" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container text-center py-4">

    <img src="<%: ResolveUrl("~/images/LogoNorthwindGde.png") %>"
         alt="Logo Northwind Traders"
         class="img-fluid" />

    <p>&nbsp;</p>

    <img src="<%: ResolveUrl("~/images/NorthwindTradersBienvenido.png") %>"
         alt="Bienvenido a Northwind Traders"
         class="img-fluid" />

    <p class="mt-3 fs-5">
        <i class="bi bi-person-circle"></i>
        <%: ((NorthwindTradersV10WebForms.SiteMaster)Master).NombreUsuario %>
        (<%: ((NorthwindTradersV10WebForms.SiteMaster)Master).Usuario %>)    </p>
</div>

</asp:Content>
