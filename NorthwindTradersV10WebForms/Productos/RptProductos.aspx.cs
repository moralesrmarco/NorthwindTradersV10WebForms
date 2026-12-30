using Microsoft.Reporting.WebForms;
using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class RptProductos : PaginaReporteBase
    {
        protected override int PermisoRequerido
        {
            get { return Permisos.Productos; }
        }
        private IProductoBLL _productoBLL;
        private ICategoriaBLL _categoriaBLL;
        private IProveedorBLL _proveedorBLL;

        protected override bool EsSolicitudDeReporte
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Request.QueryString["formato"]);
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            var container =
                (IUnityContainer)Application["UnityContainer"];

            _productoBLL = container.Resolve<IProductoBLL>();
            _categoriaBLL = container.Resolve<ICategoriaBLL>();
            _proveedorBLL = container.Resolve<IProveedorBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && !EsSolicitudDeReporte)
            {
                CargarCombos();

                ddlOrdenTodos.SelectedValue = "ProductName";
                ddlDireccionTodos.SelectedValue = "ASC";

                ddlOrdenBuscar.SelectedValue = "ProductName";
                ddlDireccionBuscar.SelectedValue = "ASC";
            }
        }

        private void CargarCombos()
        {
            CargarCamposOrden(ddlOrdenTodos);
            CargarCamposOrden(ddlOrdenBuscar);

            CargarDirecciones(ddlDireccionTodos);
            CargarDirecciones(ddlDireccionBuscar);

            ddlCategoria.DataSource =
                _categoriaBLL.ObtenerCategoriasConTodasCbo();

            ddlCategoria.DataTextField = "Text";
            ddlCategoria.DataValueField = "Value";
            ddlCategoria.DataBind();

            ddlProveedor.DataSource =
                _proveedorBLL.ObtenerProveedoresConTodosCbo();

            ddlProveedor.DataTextField = "Text";
            ddlProveedor.DataValueField = "Value";
            ddlProveedor.DataBind();
        }

        private void CargarCamposOrden(DropDownList ddl)
        {
            ddl.Items.Clear();

            ddl.Items.Add(new ListItem("ID", "ProductID"));
            ddl.Items.Add(new ListItem("Producto", "ProductName"));
            ddl.Items.Add(new ListItem("Cantidad por unidad", "QuantityPerUnit"));
            ddl.Items.Add(new ListItem("Precio", "UnitPrice"));
            ddl.Items.Add(new ListItem("Unidades en inventario", "UnitsInStock"));
            ddl.Items.Add(new ListItem("Unidades en pedido", "UnitsOnOrder"));
            ddl.Items.Add(new ListItem("Nivel de reorden", "ReorderLevel"));
            ddl.Items.Add(new ListItem("Estatus", "Discontinued"));
            ddl.Items.Add(new ListItem("Categoría", "CategoryName"));
            ddl.Items.Add(new ListItem("Proveedor", "CompanyName"));
        }

        private void CargarDirecciones(DropDownList ddl)
        {
            ddl.Items.Clear();

            ddl.Items.Add(new ListItem("Ascendente", "ASC"));
            ddl.Items.Add(new ListItem("Descendente", "DESC"));
        }

        protected override void GenerarReporte()
        {
            if (!TryObtenerFormatoReporte(out string formato))
                return;

            string pestana = Request.QueryString["pestana"] ?? "#todos";

            ProductosBuscarDto criterios = ObtenerCriteriosReporte(pestana);

            List<ProductoDto> productos =
                _productoBLL.ObtenerProductosRpt(criterios);

            var (titulo, subtitulo) =
                ConstruirTituloSubtitulo(pestana, criterios);

            ReportParameter[] parametros =
            {
                new ReportParameter("titulo", titulo),
                new ReportParameter("subtitulo", subtitulo)
            };

            byte[] archivo =
                GeneradorReportesHelper.GenerarArchivo(
                    Server.MapPath(
                        "~/Reportes/Productos/RptProductos.rdlc"),
                    "DataSet1",
                    productos,
                    formato,
                    parametros);

            EnviarArchivoReporte(archivo, formato, "Productos");
        }

        private ProductosBuscarDto ObtenerCriteriosReporte(string pestana)
        {
            bool todos = pestana == "#todos";

            return new ProductosBuscarDto
            {
                IdIni = todos
                    ? null
                    : ObtenerId(Request.QueryString["idIni"]),

                IdFin = todos
                    ? null
                    : ObtenerId(Request.QueryString["idFin"]),

                Producto = todos
                    ? string.Empty
                    : (Request.QueryString["producto"] ?? string.Empty).Trim(),

                Categoria = todos
                    ? 0
                    : ObtenerId(Request.QueryString["categoria"]) ?? 0,

                Proveedor = todos
                    ? 0
                    : ObtenerId(Request.QueryString["proveedor"]) ?? 0,

                OrdenadoPor = Request.QueryString["ordenadoPor"] ?? "ProductName",
                AscDesc = Request.QueryString["ascDesc"] ?? "ASC"
            };
        }

        private int? ObtenerId(string valor)
        {
            int id;

            if (int.TryParse(valor, out id) && id > 0)
                return id;

            return null;
        }

        private (string Titulo, string Subtitulo) ConstruirTituloSubtitulo(
            string pestana,
            ProductosBuscarDto criterios)
        {
            string titulo = "» Reporte de todos los productos «";
            string subtitulo = string.Empty;

            if (pestana == "#todos")
            {
                subtitulo =
                    "Ordenado por: [ " +
                    ObtenerTextoOrden(criterios.OrdenadoPor) +
                    " ] [ " +
                    ObtenerTextoDireccion(criterios.AscDesc) +
                    " ]";

                return (titulo, subtitulo);
            }

            titulo = "» Reporte filtrado de productos «";
            subtitulo = "Filtrado por: ";

            if (criterios.IdIni.HasValue &&
                criterios.IdFin.HasValue)
            {
                subtitulo +=
                    " [ ID: " +
                    criterios.IdIni.Value.ToString("N0") +
                    " al " +
                    criterios.IdFin.Value.ToString("N0") +
                    " ] ";
            }

            if (!string.IsNullOrWhiteSpace(criterios.Producto))
            {
                subtitulo +=
                    " [ Producto: " + criterios.Producto + " ] ";
            }

            if (criterios.Categoria.HasValue && criterios.Categoria.Value > 0)
            {
                string categoria =
                    ObtenerTextoCombo(
                        _categoriaBLL.ObtenerCategoriasConTodasCbo(),
                        criterios.Categoria.Value);

                if (!string.IsNullOrEmpty(categoria))
                    subtitulo += " [ Categoría: " + categoria + " ] ";
            }

            if (criterios.Proveedor.HasValue && criterios.Proveedor.Value > 0)
            {
                string proveedor =
                    ObtenerTextoCombo(
                        _proveedorBLL.ObtenerProveedoresConTodosCbo(),
                        criterios.Proveedor.Value);

                if (!string.IsNullOrEmpty(proveedor))
                    subtitulo += " [ Proveedor: " + proveedor + " ] ";
            }

            if (subtitulo == "Filtrado por: ")
            {
                titulo = "» Reporte de todos los productos «";
                subtitulo = string.Empty;
            }

            subtitulo +=
                " Ordenado por: [ " +
                ObtenerTextoOrden(criterios.OrdenadoPor) +
                " ] [ " +
                ObtenerTextoDireccion(criterios.AscDesc) +
                " ]";

            return (titulo, subtitulo);
        }

        private string ObtenerTextoCombo(
            IEnumerable<ComboItemDto> elementos,
            int valor)
        {
            ComboItemDto elemento = elementos.FirstOrDefault(
                x => x.Value == valor.ToString());

            return elemento == null ? string.Empty : elemento.Text;
        }

        private string ObtenerTextoOrden(string valor)
        {
            switch (valor)
            {
                case "ProductID": return "ID";
                case "ProductName": return "Producto";
                case "QuantityPerUnit": return "Cantidad por unidad";
                case "UnitPrice": return "Precio";
                case "UnitsInStock": return "Unidades en inventario";
                case "UnitsOnOrder": return "Unidades en pedido";
                case "ReorderLevel": return "Nivel de reorden";
                case "Discontinued": return "Estatus";
                case "CategoryName": return "Categoría";
                case "CompanyName": return "Proveedor";
                default: return "Producto";
            }
        }

        private string ObtenerTextoDireccion(string valor)
        {
            return string.Equals(
                valor,
                "DESC",
                StringComparison.OrdinalIgnoreCase)
                    ? "Descendente"
                    : "Ascendente";
        }
    }
}