using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Categorias
{
    public partial class Eliminar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Categorias;

        private ICategoriaBLL _categoriaBLL;

        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
        }

        protected int CategoriaIDActual
        {
            get
            {
                return ViewState["CategoriaIDActual"] == null
                    ? 0
                    : Convert.ToInt32(ViewState["CategoriaIDActual"]);
            }
            set { ViewState["CategoriaIDActual"] = value; }
        }

        protected byte[] RowVersionCategoria
        {
            get { return ViewState["RowVersionCategoria"] as byte[]; }
            set { ViewState["RowVersionCategoria"] = value; }
        }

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
                lnkCancelar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Categorias/GestionDeCategorias.aspx"));

                ReturnUrl = lnkCancelar.NavigateUrl;

                int categoriaId;

                if (!int.TryParse(Request.QueryString["id"], out categoriaId) ||
                    categoriaId <= 0)
                {
                    MostrarImagenDefault();
                    MostrarError(
                        "El identificador de la categoría no es válido.");

                    BloquearEliminacion();
                    return;
                }

                Categoria categoriaActual =
                    _categoriaBLL.ObtenerCategoriaPorId(categoriaId);

                if (categoriaActual == null)
                {
                    MostrarImagenDefault();
                    MostrarErrorCategoria();
                    BloquearEliminacion();
                    return;
                }

                CategoriaIDActual = categoriaActual.CategoryID;
                RowVersionCategoria = categoriaActual.RowVersion;

                CargarCategoria(categoriaActual);
            }
        }

        private void CargarCategoria(Categoria categoria)
        {
            txtCategoryID.Text =
                categoria.CategoryID.ToString();

            txtCategoryName.Text =
                categoria.CategoryName;

            txtDescription.Text =
                categoria.Description;

            lblCategoryIDConfirmacion.Text =
                Server.HtmlEncode(categoria.CategoryID.ToString());

            lblCategoryNameConfirmacion.Text =
                Server.HtmlEncode(categoria.CategoryName);

            if (categoria.Picture != null &&
                categoria.Picture.Length > 0)
            {
                imgCategoria.ImageUrl =
                    ImagenHelper.ObtenerImagenCategoria(categoria.Picture);
            }
            else
            {
                MostrarImagenDefault();
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (CategoriaIDActual <= 0)
            {
                MostrarImagenDefault();
                MostrarError(
                    "No fue posible recuperar el identificador original de la categoría.");

                BloquearEliminacion();
                return;
            }

            if (RowVersionCategoria == null ||
                RowVersionCategoria.Length != 8)
            {
                MostrarImagenDefault();
                MostrarError(
                    "No fue posible recuperar la versión original de la categoría.");

                BloquearEliminacion();
                return;
            }

            Categoria categoria = new Categoria
            {
                CategoryID = CategoriaIDActual,
                RowVersion = RowVersionCategoria
            };

            ResultadoOperacion resultado =
                _categoriaBLL.Eliminar(categoria);

            if (resultado.Exito)
            {
                string script =
                    "window.location.href = '" +
                    HttpUtility.JavaScriptStringEncode(ReturnUrl) +
                    "';";

                ScriptManager.RegisterStartupScript(
                    upEliminarCategoria,
                    upEliminarCategoria.GetType(),
                    "Redireccionar",
                    script,
                    true);

                return;
            }

            MostrarError(
                "<p>La categoría con ID: <strong>" +
                CategoriaIDActual +
                "</strong> - Nombre: <strong>" +
                Server.HtmlEncode(txtCategoryName.Text) +
                "</strong>:</p>" +
                resultado.Mensaje);

            if (resultado.Codigo < 0)
                BloquearEliminacion();
        }

        private void MostrarErrorCategoria()
        {
            CategoriaIDActual = 0;
            RowVersionCategoria = null;

            MostrarError(
                "<p><strong>Categoría no encontrada</strong></p>" +
                StringsCommons.Nefep);
        }

        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }

        private void BloquearEliminacion()
        {
            btnEliminar.Enabled = false;

            btnEliminar.CssClass =
                "btn btn-outline-danger btn-sm me-1 disabled";
        }

        private void MostrarImagenDefault()
        {
            imgCategoria.ImageUrl =
                ResolveUrl("~/Images/Categorias.png");

            imgCategoria.Visible = true;
        }
    }
}
