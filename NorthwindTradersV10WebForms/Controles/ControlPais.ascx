<%@ Control Language="C#"
    AutoEventWireup="true"
    CodeBehind="ControlPais.ascx.cs"
    Inherits="NorthwindTradersV10WebForms.Controles.ControlPais" %>

<div class="col-md-4 mb-3 position-relative" data-control-paises="true">

    <asp:Label ID="lblPais"
        runat="server"
        AssociatedControlID="txtPais"
        CssClass="form-label small">
        País
    </asp:Label>

    <asp:TextBox ID="txtPais"
        runat="server"
        MaxLength="15"
        CssClass="form-control form-control-sm"
        placeholder="Seleccione o escriba un país"
        autocomplete="off"
        data-pais-input="true" />

    <asp:Literal ID="litPaises"
        runat="server" />

    <div class="list-group position-absolute w-100 shadow-sm"
        data-paises-lista="true"
        style="z-index: 1050; max-height: 200px; overflow-y: auto; display: none;">
    </div>

    <asp:RequiredFieldValidator
        ID="rfvPais"
        runat="server"
        ControlToValidate="txtPais"
        ErrorMessage="Seleccione o escriba un país"
        Display="Dynamic"
        CssClass="text-danger" />

    <asp:RegularExpressionValidator
        ID="revPais"
        runat="server"
        ControlToValidate="txtPais"
        ValidationExpression="^[\s\S]{0,15}$"
        ErrorMessage="El país no puede exceder de 15 caracteres"
        Display="Dynamic"
        CssClass="text-danger" />

</div>
