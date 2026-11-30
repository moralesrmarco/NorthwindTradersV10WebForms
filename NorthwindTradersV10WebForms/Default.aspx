<%@ Page Title="Iniciar sesión" Language="C#" MasterPageFile="~/Login.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NorthwindTradersV10WebForms.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-page">
        <div class="login-card">
            <div class="login-header">
                <div class="login-logo">
                    <img src="<%: ResolveUrl("~/images/LogoNorthwind.png") %>" alt="Logo Northwind Traders" class="img-fluid" />
                </div>
                <h1>Northwind Traders</h1>
                <p>Inicia sesión para acceder al sistema</p>
            </div>
            <asp:Label ID="lblMensaje" runat="server"
                CssClass="alert alert-danger d-block"
                Visible="false">
            </asp:Label>
            <div class="mb-3">
                <label for="txtUsuario" class="form-label">Usuario</label>
                <div class="input-group">
                    <span class="input-group-text"><i class="bi bi-person"></i></span>
                    <input type="text" id="txtUsuario" runat="server"
                        class="form-control"
                        placeholder="Ingresa tu usuario"
                        autocomplete="username" 
                        Value="Guest"/>
                </div>
            </div>
            <div class="mb-3">
                <label for="txtPassword" class="form-label">Contraseña</label>
                <div class="input-group">
                    <span class="input-group-text"><i class="bi bi-lock"></i></span>
                    <asp:TextBox ID="txtPassword" runat="server" Text="123456" TextMode="Password" CssClass="form-control" placeholder="Ingresa tu contraseña" autocomplete="current-password" />
                    <button type="button" class="btn btn-outline-secondary" id="btnMostrarPassword">
                        <i class="bi bi-eye-slash" id="iconPassword"></i>
                    </button>
                </div>
            </div>
            <div class="login-options">
                <div class="form-check">
                    <asp:CheckBox ID="chkRecordarme" runat="server" />
                    <label for="<%= chkRecordarme.ClientID %>" class="form-check-label">Recordarme</label>
                </div>
                <a href="#">¿Olvidaste tu contraseña?</a>
            </div>
            <button type="submit" id="btnIngresar" runat="server" OnServerClick="btnIngresar_ServerClick" class="btn btn-primary login-button w-100">
                <i class="bi bi-box-arrow-in-right"></i> Iniciar sesión
            </button>
        </div>
    </div>

    <script>
        document.addEventListener("DOMContentLoaded", function () {
            const password = document.getElementById("<%= txtPassword.ClientID %>");
            const boton = document.getElementById("btnMostrarPassword");
            const icono = document.getElementById("iconPassword");
            password.value = "123456"; // Establecer el valor predeterminado
            boton.addEventListener("click", function () {
                if (password.type === "password") {
                    password.type = "text";
                    icono.classList.replace("bi-eye-slash", "bi-eye");
                } else {
                    password.type = "password";
                    icono.classList.replace("bi-eye", "bi-eye-slash");
                }
            });
        });
    </script>
</asp:Content>