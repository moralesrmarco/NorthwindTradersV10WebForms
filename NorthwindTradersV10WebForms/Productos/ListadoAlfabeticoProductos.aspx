<%@ Page Title="Consulta alfabética de productos"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ListadoAlfabeticoProductos.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Productos.ListadoAlfabeticoProductos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h5 class="mb-0">
                    <i class="bi bi-boxes me-2"></i>
                    Consulta alfabética de productos
                </h5>
            </div>
            <div class="card-body">


        <div class="table-responsive">

            <asp:GridView ID="gvProductos"
                runat="server"
                AutoGenerateColumns="False"
                CssClass="table table-striped table-bordered align-middle"
                HeaderStyle-CssClass="encabezado-tabla text-center align-middle"
                UseAccessibleHeader="true"
                ShowHeaderWhenEmpty="true"
                EmptyDataText="No se encontraron productos."
                GridLines="None">

                <Columns>

                    <asp:BoundField
                        DataField="ProductID"
                        HeaderText="ID"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="ProductName"
                        HeaderText="Producto"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="QuantityPerUnit"
                        HeaderText="Cantidad por unidad"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="UnitPrice"
                        HeaderText="Precio"
                        DataFormatString="{0:C2}"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Right"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="UnitsInStock"
                        HeaderText="Unidades en inventario"
                        DataFormatString="{0:N0}"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="UnitsOnOrder"
                        HeaderText="Unidades en pedido"
                        DataFormatString="{0:N0}"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="ReorderLevel"
                        HeaderText="Nivel de reorden"
                        DataFormatString="{0:N0}"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:TemplateField
                        HeaderText="Estatus"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle">

                        <ItemTemplate>
                            <asp:Label
                                runat="server"
                                Text='<%# Convert.ToBoolean(Eval("Discontinued")) ? "Descontinuado" : "Activo" %>'
                                CssClass='<%# Convert.ToBoolean(Eval("Discontinued")) ? "badge bg-danger small" : "badge bg-success small" %>' />
                        </ItemTemplate>

                    </asp:TemplateField>

                    <asp:BoundField
                        DataField="CategoryName"
                        HeaderText="Categoría"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" />


                    <asp:BoundField
                        DataField="CompanyName"
                        HeaderText="Proveedor"
                        HeaderStyle-CssClass="text-start"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-VerticalAlign="Middle" />

                </Columns>

            </asp:GridView>

        </div>

    </div>
    </div>
    </div>
</asp:Content>