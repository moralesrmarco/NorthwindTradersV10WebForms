<%@ Page Title="Editar producto" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Editar.aspx.cs" Inherits="NorthwindTradersV10WebForms.Productos.Editar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:UpdatePanel ID="upInsertarProducto"
        runat="server"
        UpdateMode="Conditional"
        ChildrenTriggers="true">

        <ContentTemplate>

            <div class="card shadow-sm">
                <div class="card-header encabezado-card">
                    <h5 class="mb-0">
                        <i class="bi bi-pencil-square me-2"></i>
                        Editar producto
                    </h5>
                </div>
                <div class="card-body">
                    <asp:Panel ID="pnlMensajeError"
                        runat="server"
                        visible="false"
                        CssClass="alert alert-danger">
                        <asp:Label ID="lblMensajeError" runat="server" />
                    </asp:Panel>
                    <div class="row mb-3">
                        <div class="col-md-3">
                            <label class="form-label small" AssociatedControlID="txtProductID">ID</label>
                            <asp:TextBox ID="txtProductID" runat="server"
                                CssClass="form-control form-control-sm" ReadOnly="true" />                    
                        </div>
                        <div class="col-md-9">
                            <label class="form-label small" AssociatedControlID="txtProductName">Producto</label>
                            <asp:TextBox ID="txtProductName" runat="server"
                                CssClass="form-control form-control-sm" MaxLength="40" />                    
                            <asp:RequiredFieldValidator
                                runat="server"
                                ControlToValidate="txtProductName"
                                ErrorMessage="Ingrese el nombre del producto"
                                ValidationGroup="vgProducto"
                                Display="Dynamic"
                                CssClass="text-danger" />
                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtProductName"
                                ValidationExpression="^[\s\S]{0,40}$"
                                ErrorMessage="El nombre del producto no puede exceder de 40 caracteres"
                                ValidationGroup="vgProducto"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label class="form-label small" AssociatedControlID="ddlCategoria">Categoría</label>
                            <asp:DropDownList ID="ddlCategoria" runat="server"
                                CssClass="form-select form-select-sm" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="ddlCategoria"
                                ErrorMessage="Seleccione la categoría"
                                ValidationGroup="vgProducto"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                        <div class="col-md-6">
                            <label class="form-label small" AssociatedControlID="ddlProveedor">Proveedor</label>
                            <asp:DropDownList ID="ddlProveedor" runat="server"
                                CssClass="form-select form-select-sm" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="ddlProveedor"
                                ErrorMessage="Seleccione el proveedor"
                                ValidationGroup="vgProducto"
                                Display="Dynamic"
                                CssClass="text-danger" />
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label class="form-label small" AssociatedControlID="txtQuantityPerUnit">Cantidad por unidad</label>
                            <asp:TextBox ID="txtQuantityPerUnit" runat="server"
                                CssClass="form-control form-control-sm" MaxLength="20"/>
                            <asp:RegularExpressionValidator
                                runat="server"
                                ControlToValidate="txtQuantityPerUnit"
                                ValidationExpression="^[\s\S]{0,20}$"
                                ErrorMessage="La cantidad por unidad no puede exceder de 20 caracteres"
                                ValidationGroup="vgProducto"
                                Display="Dynamic"
                                CssClass="text-danger"></asp:RegularExpressionValidator>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label small" AssociatedControlID="txtUnitPrice">Precio ($)</label>
                            <asp:TextBox ID="txtUnitPrice" runat="server"
                                CssClass="form-control form-control-sm" TextMode="Number" />
                            <asp:RequiredFieldValidator runat="server"
                                ControlToValidate="txtUnitPrice"
                                ErrorMessage="Proporcione el precio"
                                ValidationGroup="vgProducto"
                                Display="Dynamic"
                                CssClass="text-danger" />
                            <asp:RegularExpressionValidator
                                    runat="server"
                                    ControlToValidate="txtUnitPrice"
                                    ValidationExpression="^\d+(\.\d{1,2})?$"
                                    ErrorMessage="El precio debe tener como máximo dos decimales"
                                    ValidationGroup="vgProducto"
                                    Display="Dynamic"
                                    CssClass="text-danger" />
                            <asp:RangeValidator runat="server" ControlToValidate="txtUnitPrice" ErrorMessage="Ingrese un número valido del 0.01 en adelante" MinimumValue="0.01" MaximumValue="922337203685477.5807" ValidationGroup="vgProducto" CssClass="text-danger" Display="Dynamic" Type="Double"></asp:RangeValidator>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label class="form-label small" AssociatedControlID="txtUnitsInStock">Unidades en stock</label>
                            <asp:TextBox ID="txtUnitsInStock" runat="server"
                                CssClass="form-control form-control-sm" TextMode="Number" />
                                <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUnitsInStock" ErrorMessage="Proporcione las unidades en inventario" ValidationGroup="vgProducto" CssClass="text-danger" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RangeValidator runat="server" ControlToValidate="txtUnitsInStock" ErrorMessage="Ingrese un número entero valido, del 1 al 32,767" MinimumValue="1" MaximumValue="32767" ValidationGroup="vgProducto" CssClass="text-danger" Display="Dynamic" Type="Integer"></asp:RangeValidator>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label small" AssociatedControlID="txtUnitsOnOrder">Unidades en orden</label>
                            <asp:TextBox ID="txtUnitsOnOrder" runat="server"
                                CssClass="form-control form-control-sm" TextMode="Number"/>
                                <asp:RangeValidator runat="server" ControlToValidate="txtUnitsOnOrder" ErrorMessage="Ingrese un número entero valido, del 0 al 32,767" MinimumValue="0" MaximumValue="32767" ValidationGroup="vgProducto" CssClass="text-danger" Display="Dynamic" Type="Integer"></asp:RangeValidator>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <label class="form-label small" AssociatedControlID="txtReorderLevel">Nivel de reorden</label>
                            <asp:TextBox ID="txtReorderLevel" runat="server"
                                CssClass="form-control form-control-sm" TextMode="Number" />
                            <asp:RangeValidator runat="server" ControlToValidate="txtReorderLevel" ErrorMessage="Ingrese un número entero valido, del 0 al 32,767" MinimumValue="0" MaximumValue="32767" ValidationGroup="vgProducto" CssClass="text-danger" Display="Dynamic" Type="Integer"></asp:RangeValidator>
                        </div>
                    </div>

                    <div class="row mb-0">
                        <div class="col-md-6">
                            <label class="form-label small" AssociatedControlID="chkEstatus">Estatus</label>
                        </div>
                    </div>
                    <div class="row mb-3">
                        <div class="col-md-6">
                            <asp:CheckBox ID="chkEstatus" runat="server"
                                Text="Descontinuado" />
                        </div>
                    </div>
                    <div class="d-flex justify-content-start gap-2">
                        <asp:LinkButton ID="btnActualizar" runat="server"
                            Text="Actualizar"
                            CssClass="btn btn-success btn-sm me-1"
                            ToolTip="Actualizar"
                            ValidationGroup="vgProducto"
                            CausesValidation="true"
                            OnClick="btnActualizar_Click">
                            <i class="bi bi-save"></i>
                            <span class="d-none d-md-inline ms-1"> Actualizar</span>
                        </asp:LinkButton>

                        <asp:HyperLink ID="lnkCancelar" runat="server"
                            CssClass="btn btn-cancelar btn-sm me-1"
                            ToolTip="Cancelar">
                            <i class="bi bi-x-circle"></i>
                            <span class="d-none d-md-inline ms-1"> Cancelar</span>
                        </asp:HyperLink>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
