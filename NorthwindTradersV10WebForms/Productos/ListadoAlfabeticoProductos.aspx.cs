using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Collections.Generic;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class ListadoAlfabeticoProductos : PaginaBase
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
            ProductosBuscarDto criterios = new ProductosBuscarDto
            {
                IdIni = null,
                IdFin = null,
                Producto = string.Empty,
                Categoria = 0,
                Proveedor = 0,
                OrdenadoPor = "ProductName",
                AscDesc = "ASC"
            };

            List<ProductoDto> productos =
                _productoBLL.ObtenerProductosRpt(criterios);

            gvProductos.DataSource = productos;
            gvProductos.DataBind();
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            if (gvProductos.HeaderRow != null)
            {
                gvProductos.HeaderRow.TableSection =
                    System.Web.UI.WebControls.TableRowSection.TableHeader;
            }
        }
    }
}