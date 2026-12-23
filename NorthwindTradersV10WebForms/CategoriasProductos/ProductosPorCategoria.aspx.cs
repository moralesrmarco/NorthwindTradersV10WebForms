using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.CategoriasProductos
{
    public partial class ProductosPorCategoria : PaginaBase
    {
        protected override int[] PermisosPermitidos =>
            new[] { Permisos.Productos, Permisos.Categorias };

        private ICategoriaBLL _categoriaBLL;
        private ICategoriasProductosBLL _categoriasProductosBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _categoriaBLL = container.Resolve<ICategoriaBLL>();
            _categoriasProductosBLL =
                container.Resolve<ICategoriasProductosBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lnkRegresar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/CategoriasProductos/BuscarCategoriasProductos.aspx"));

                int id;

                if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
                {
                    MostrarImagenDefault();
                    MostrarError("Identificador de categoría no válido.");
                    return;
                }

                CargarProductosPorCategoria(id);
            }
        }

        private void CargarProductosPorCategoria(int categoriaId)
        {
            Categoria categoria =
                _categoriaBLL.ObtenerCategoriaPorId(categoriaId);

            if (categoria == null)
            {
                MostrarImagenDefault();
                MostrarError(
                    "<p><strong>Categoría no encontrada.</strong></p>" + StringsCommons.Nefep);

                return;
            }

            // Mostrar información de la categoría.
            txtCategoryID.Text = categoria.CategoryID.ToString();
            txtCategoryName.Text = categoria.CategoryName;

            imgCategoria.ImageUrl =
                ImagenHelper.ObtenerImagenCategoria(categoria.Picture);

            // Obtener productos asociados.
            var productos =
                _categoriasProductosBLL.ObtenerProductosPorCategoriaId(
                    categoria.CategoryID);

            if (productos != null && productos.Count > 0)
            {
                rptProductos.DataSource = productos;
                rptProductos.DataBind();

                pnlProductos.Visible = true;
                pnlSinProductos.Visible = false;
            }
            else
            {
                pnlProductos.Visible = false;
                pnlSinProductos.Visible = true;
            }
        }

        private void MostrarError(string mensaje)
        {
            pnlMensajeError.Visible = true;
            lblMensajeError.Text = mensaje;

            pnlProductos.Visible = false;
            pnlSinProductos.Visible = false;
        }
        private void MostrarImagenDefault()
        {
            imgCategoria.ImageUrl =
                ResolveUrl("~/Images/Categorias.png");
        }
    }
}