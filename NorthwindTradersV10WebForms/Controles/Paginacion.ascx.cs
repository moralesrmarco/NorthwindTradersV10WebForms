using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace NorthwindTradersV10WebForms.Controles
{
    public partial class Paginacion : System.Web.UI.UserControl
    {
        public int PageIndex
        {
            get => ViewState["PageIndex"] == null
                ? 1
                : (int)ViewState["PageIndex"];

            set => ViewState["PageIndex"] = value;
        }
        public int TotalPages
        {
            get => ViewState["TotalPages"] == null
                ? 1
                : (int)ViewState["TotalPages"];

            set => ViewState["TotalPages"] = value;
        }
        public int TotalRegistros
        {
            get => ViewState["TotalRegistros"] == null
                ? 0
                : (int)ViewState["TotalRegistros"];

            set => ViewState["TotalRegistros"] = value;
        }
        public event EventHandler PageChanged;
        private List<int> ObtenerNumerosPagina()
        {
            int paginaInicial;

            if (TotalPages <= 5)
            {
                paginaInicial = 1;
            }
            else if (PageIndex <= 3)
            {
                paginaInicial = 1;
            }
            else if (PageIndex >= TotalPages - 2)
            {
                paginaInicial = TotalPages - 4;
            }
            else
            {
                paginaInicial = PageIndex - 2;
            }

            return Enumerable.Range(paginaInicial, Math.Min(5, TotalPages))
                             .ToList();
        }
        public void ActualizarPaginacion()
        {
            // Información de paginación
            lblPaginacion.Text =
                $"Página {PageIndex} de {TotalPages} | Total de registros: {TotalRegistros}";

            // Números de página
            rptPaginas.DataSource = ObtenerNumerosPagina();
            rptPaginas.DataBind();

            // Botones de navegación
            btnPrimeraPagina.Enabled = PageIndex > 1;
            btnPrimeraPagina.CssClass = PageIndex > 1
                ? "btn btn-outline-primary btn-pagina"
                : "btn btn-outline-primary btn-pagina disabled";

            btnPaginaAnterior.Enabled = PageIndex > 1;
            btnPaginaAnterior.CssClass = PageIndex > 1
                ? "btn btn-outline-primary btn-pagina"
                : "btn btn-outline-primary btn-pagina disabled";

            btnPaginaSiguiente.Enabled = PageIndex < TotalPages;
            btnPaginaSiguiente.CssClass = PageIndex < TotalPages
                ? "btn btn-outline-primary btn-pagina"
                : "btn btn-outline-primary btn-pagina disabled";

            btnUltimaPagina.Enabled = PageIndex < TotalPages;
            btnUltimaPagina.CssClass = PageIndex < TotalPages
                ? "btn btn-outline-primary btn-pagina"
                : "btn btn-outline-primary btn-pagina disabled";
        }
        protected void btnPrimeraPagina_Click(object sender, EventArgs e)
        {
            PageIndex = 1;
            PageChanged?.Invoke(this, EventArgs.Empty);
        }
        protected void btnPaginaAnterior_Click(object sender, EventArgs e)
        {
            if (PageIndex > 1)
            {
                PageIndex--;
                PageChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        protected void btnPaginaSiguiente_Click(object sender, EventArgs e)
        {
            if (PageIndex < TotalPages)
            {
                PageIndex++;
                PageChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        protected void btnUltimaPagina_Click(object sender, EventArgs e)
        {
            PageIndex = TotalPages;
            PageChanged?.Invoke(this, EventArgs.Empty);
        }
        protected void rptPaginas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "IrPagina")
            {
                PageIndex = Convert.ToInt32(e.CommandArgument);
                PageChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}