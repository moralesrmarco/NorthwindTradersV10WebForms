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
    public partial class Insertar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Categorias;

        private ICategoriaBLL _categoriaBLL;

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
                imgCategoria.ImageUrl =
                    ResolveUrl("~/Images/Categorias.png");

                lnkCancelar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Categorias/GestionDeCategorias.aspx"));
            }
        }

        protected void btnInsertar_Click(object sender, EventArgs e)
        {
            pnlMensajeError.Visible = false;

            Page.Validate("vgCategoria");

            if (!Page.IsValid)
                return;

            byte[] imagenCategoria;
            string nombreArchivo;

            if (fileImagen.HasFile)
            {
                using (var lector = new BinaryReader(
                    fileImagen.PostedFile.InputStream))
                {
                    imagenCategoria =
                        lector.ReadBytes(fileImagen.PostedFile.ContentLength);
                }

                nombreArchivo = fileImagen.FileName;
            }
            else
            {
                string rutaImagen =
                    Server.MapPath("~/Images/Categorias.png");

                imagenCategoria = File.ReadAllBytes(rutaImagen);
                nombreArchivo = "Categorias.png";
            }

            string mensajeImagen;

            if (!ImagenHelper.ValidarFotografia(
                imagenCategoria,
                nombreArchivo,
                out mensajeImagen))
            {
                MostrarError(mensajeImagen);
                return;
            }

            Categoria categoria = new Categoria
            {
                CategoryName = txtCategoryName.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Picture = imagenCategoria
            };

            ResultadoOperacion resultado =
                _categoriaBLL.Insertar(categoria);

            if (!resultado.Exito)
            {
                MostrarError(resultado.Mensaje);

                if (resultado.Codigo <= 0)
                    BloquearInsercion();

                return;
            }

            string urlRetorno =
                NavegacionHelper.ObtenerReturnUrl(
                    Request,
                    ResolveUrl("~/Categorias/GestionDeCategorias.aspx"));

            Response.Redirect(urlRetorno);
        }

        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }

        private void BloquearInsercion()
        {
            btnInsertar.Enabled = false;

            btnInsertar.CssClass =
                "btn btn-outline-success btn-sm disabled";
        }
    }
}