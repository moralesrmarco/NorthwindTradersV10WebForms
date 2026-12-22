using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.IO;
using System.Web;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Categorias
{
    public partial class Editar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Categorias;

        private ICategoriaBLL _categoriaBLL;

        private int CategoriaIDActual
        {
            get
            {
                return ViewState["CategoriaIDActual"] != null
                    ? (int)ViewState["CategoriaIDActual"]
                    : 0;
            }
            set
            {
                ViewState["CategoriaIDActual"] = value;
            }
        }

        private byte[] RowVersionCategoria
        {
            get
            {
                return ViewState["RowVersionCategoria"] as byte[];
            }
            set
            {
                ViewState["RowVersionCategoria"] = value;
            }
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

                int id;

                if (!int.TryParse(Request.QueryString["id"], out id) ||
                    id <= 0)
                {
                    MostrarImagenDefault();
                    MostrarError("No se recibió un identificador de categoría válido.");
                    BloquearEdicion();
                    return;
                }

                CargarCategoria(id);
            }
        }

        private void CargarCategoria(int id)
        {
            Categoria categoria = _categoriaBLL.ObtenerCategoriaPorId(id);

            if (categoria == null)
            {
                MostrarImagenDefault();
                MostrarError("<p><strong>Categoría no encontrada</strong></p>" + StringsCommons.Nefep);
                BloquearEdicion();
                return;
            }

            CategoriaIDActual = categoria.CategoryID;
            RowVersionCategoria = categoria.RowVersion;

            txtCategoryName.Text = categoria.CategoryName;
            txtDescription.Text = categoria.Description;

            imgCategoria.ImageUrl =
                ImagenHelper.ObtenerImagenCategoria(categoria.Picture);

            // Las imágenes de las categorías 1 a 8 están protegidas.
            bool imagenProtegida = id >= 1 && id <= 8;

            pnlImagenProtegida.Visible = imagenProtegida;
            pnlCambiarImagen.Visible = !imagenProtegida;
            pnlImagenDeshabilitada.Visible = false;
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            pnlMensajeError.Visible = false;

            Page.Validate("vgCategoria");

            if (!Page.IsValid)
                return;

            if (CategoriaIDActual <= 0 || RowVersionCategoria == null)
            {
                MostrarImagenDefault();
                MostrarError("No se dispone de la información original de la categoría.");
                BloquearEdicion();
                return;
            }

            // Recuperar la categoría actual para conservar su imagen.
            Categoria categoriaActual =
                _categoriaBLL.ObtenerCategoriaPorId(CategoriaIDActual);

            if (categoriaActual == null)
            {
                MostrarImagenDefault();
                MostrarError(
                    "<p><strong>Categoría no encontrada</strong></p>" + StringsCommons.Nfmfe);

                BloquearEdicion();
                return;
            }

            byte[] imagenCategoria;

            // Las imágenes de las categorías 1 a 8 están protegidas.
            if (CategoriaIDActual >= 1 && CategoriaIDActual <= 8)
            {
                imagenCategoria = categoriaActual.Picture;
            }
            else if (fileImagen.HasFile)
            {
                using (var lector = new BinaryReader(
                    fileImagen.PostedFile.InputStream))
                {
                    imagenCategoria =
                        lector.ReadBytes(fileImagen.PostedFile.ContentLength);
                }

                string mensajeImagen;

                if (!ImagenHelper.ValidarFotografia(
                    imagenCategoria,
                    fileImagen.FileName,
                    out mensajeImagen))
                {
                    MostrarError(mensajeImagen);
                    return;
                }
            }
            else
            {
                // No se seleccionó otra imagen: conservar la almacenada.
                imagenCategoria = categoriaActual.Picture;
            }

            Categoria categoria = new Categoria
            {
                CategoryID = CategoriaIDActual,
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Picture = imagenCategoria,

                // Se conserva la versión original cargada al abrir la página.
                RowVersion = RowVersionCategoria
            };

            ResultadoOperacion resultado =
                _categoriaBLL.Actualizar(categoria);

            if (resultado.Exito)
            {
                string urlRetorno =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Categorias/GestionDeCategorias.aspx"));

                Response.Redirect(urlRetorno);
                return;
            }

            MostrarError(
                "<p>La categoría con Id: <strong>" +
                categoria.CategoryID +
                "</strong> - Nombre de la categoría: <strong>" +
                HttpUtility.HtmlEncode(categoria.CategoryName) +
                "</strong>:</p>" +
                resultado.Mensaje);

            if (resultado.Codigo < 0)
                BloquearEdicion();
        }

        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }

        private void BloquearEdicion()
        {
            btnActualizar.Enabled = false;

            btnActualizar.CssClass =
                "btn btn-outline-success btn-sm disabled";

            txtCategoryName.Enabled = false;
            txtDescription.Enabled = false;
            bool imagenProtegida =
                    CategoriaIDActual >= 1 && CategoriaIDActual <= 8;

            pnlCambiarImagen.Visible = false;

            pnlImagenProtegida.Visible = imagenProtegida;

            pnlImagenDeshabilitada.Visible = !imagenProtegida;
        }
        private void MostrarImagenDefault()
        {
            imgCategoria.ImageUrl =
                ImagenHelper.ObtenerImagenCategoria(null);
        }
    }
}
