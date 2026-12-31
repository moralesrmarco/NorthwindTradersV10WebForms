<%@ Page Title="Productos por encima del precio promedio"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="ProductosPorEncimaDelPrecioPromedio.aspx.cs"
    Inherits="NorthwindTradersV10WebForms.Productos.ProductosPorEncimaDelPrecioPromedio" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container-fluid">

        <div class="card mb-4">
            <div class="card-header pestaña-buscar">
                <h5 class="mb-0">
                    <i class="bi bi-boxes me-2"></i>
                    Productos por encima del precio promedio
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
                EmptyDataText="No se encontraron productos por encima del precio promedio."
                GridLines="None">

                <Columns>

                    <asp:BoundField
                        DataField="Fila"
                        HeaderText="Fila"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Center"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="Producto"
                        HeaderText="Producto"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="Precio"
                        HeaderText="Precio"
                        DataFormatString="{0:C4}"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Right"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="PrecioPromedio"
                        HeaderText="Precio promedio"
                        DataFormatString="{0:C4}"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Right"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="Diferencia"
                        HeaderText="Diferencia con respecto al precio promedio"
                        DataFormatString="{0:C4}"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Right"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="PorcentajeSobrePromedio"
                        HeaderText="Porcentaje sobre el precio promedio"
                        DataFormatString="{0:P4}"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-HorizontalAlign="Right"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="Categoria"
                        HeaderText="Categoría"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-VerticalAlign="Middle" />

                    <asp:BoundField
                        DataField="Proveedor"
                        HeaderText="Proveedor"
                        HeaderStyle-HorizontalAlign="Center"
                        HeaderStyle-VerticalAlign="Middle"
                        ItemStyle-VerticalAlign="Middle" />

                </Columns>

            </asp:GridView>

        </div>

    </div>

    </div>
    </div>
</asp:Content>