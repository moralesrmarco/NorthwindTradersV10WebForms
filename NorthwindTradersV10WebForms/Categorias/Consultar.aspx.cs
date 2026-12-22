using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.Categorias
{
    public partial class Consultar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Categorias;

        private ICategoriaBLL _categoriaBLL;

        protected Categoria CategoriaActual { get; set; }

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _categoriaBLL = container.Resolve<ICategoriaBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lnkRegresar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Categorias/GestionDeCategorias.aspx"));

                int categoriaId;

                if (!int.TryParse(Request.QueryString["id"], out categoriaId) ||
                    categoriaId <= 0)
                {
                    MostrarImagenDefault();
                    MostrarError("El identificador de la categoría no es válido.");
                    return;
                }

                CategoriaActual =
                    _categoriaBLL.ObtenerCategoriaPorId(categoriaId);

                if (CategoriaActual == null)
                {
                    MostrarErrorCategoria();
                    MostrarImagenDefault();
                    return;
                }

                CargarDatosCategoria();
            }
        }

        private void CargarDatosCategoria()
        {
            txtCategoryID.Text =
                CategoriaActual.CategoryID.ToString();

            txtCategoryName.Text =
                CategoriaActual.CategoryName;

            txtDescription.Text =
                CategoriaActual.Description;

            if (CategoriaActual.Picture != null &&
                CategoriaActual.Picture.Length > 0)
            {
                imgCategoria.ImageUrl =
                    ImagenHelper.ObtenerImagenCategoria(
                        CategoriaActual.Picture);

            }
            else
            {
                MostrarImagenDefault();
            }
        }

        private void MostrarErrorCategoria()
        {
            CategoriaActual = null;

            MostrarError(
                "<p><strong>Categoría no encontrada</strong></p>" +
                StringsCommons.Nefep);
        }

        private void MostrarError(string mensaje)
        {
            litMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }
        private void MostrarImagenDefault()
        {
            imgCategoria.ImageUrl =
                ResolveUrl("~/Images/Categorias.png");
            imgCategoria.Visible = true;
        }
    }
}
