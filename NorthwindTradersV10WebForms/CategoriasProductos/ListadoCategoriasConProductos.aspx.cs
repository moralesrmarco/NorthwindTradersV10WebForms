using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Unity;

namespace NorthwindTradersV10WebForms.CategoriasProductos
{
    public partial class ListadoCategoriasConProductos : PaginaBase
    {
        protected override int[] PermisosPermitidos =>
            new[] { Permisos.Productos, Permisos.Categorias };

        private ICategoriasProductosBLL _categoriasProductosBLL;

        private string _categoriaAnterior;

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _categoriasProductosBLL =
                container.Resolve<ICategoriasProductosBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCategoriasConProductos();
            }
        }

        private void CargarCategoriasConProductos()
        {
            var categoriasConProductos =
                _categoriasProductosBLL.ObtenerCategoriasConProductosRpt();

            if (categoriasConProductos != null &&
                categoriasConProductos.Count > 0)
            {
                _categoriaAnterior = null;

                rptCategoriasProductos.DataSource =
                    categoriasConProductos;

                rptCategoriasProductos.DataBind();

                pnlListado.Visible = true;
                pnlSinRegistros.Visible = false;
            }
            else
            {
                pnlListado.Visible = false;
                pnlSinRegistros.Visible = true;
            }
        }

        protected void rptCategoriasProductos_ItemDataBound(
            object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var categoriaProducto = e.Item.DataItem;

                string categoriaActual =
                    DataBinder.Eval(categoriaProducto, "CategoryName") as string;

                PlaceHolder phCategoria =
                    (PlaceHolder)e.Item.FindControl("phCategoria");

                phCategoria.Visible =
                    !string.Equals(
                        _categoriaAnterior,
                        categoriaActual,
                        StringComparison.Ordinal);

                _categoriaAnterior = categoriaActual;
            }
        }
    }
}