using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Data;
using System.Web.UI.WebControls;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class ProductosPorEncimaDelPrecioPromedio : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Productos;
        private IProductoBLL _productoBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            var container =
                (IUnityContainer)Application["UnityContainer"];

            _productoBLL = container.Resolve<IProductoBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarProductos();
            }
        }

        private void CargarProductos()
        {
            DataTable productos =
                _productoBLL.ObtenerProductosPorEncimaDelPrecioPromedio();

            gvProductos.DataSource = productos;
            gvProductos.DataBind();
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (gvProductos.HeaderRow != null)
            {
                gvProductos.HeaderRow.TableSection =
                    TableRowSection.TableHeader;
            }
        }
    }
}