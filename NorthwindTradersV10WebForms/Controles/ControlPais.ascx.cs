using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.UI;

namespace NorthwindTradersV10WebForms.Controles
{
    public partial class ControlPais : UserControl
    {
        public string Texto
        {
            get { return txtPais.Text; }
            set { txtPais.Text = value ?? string.Empty; }
        }

        public string GrupoValidacion
        {
            get { return (string)ViewState["GrupoValidacion"] ?? string.Empty; }
            set { ViewState["GrupoValidacion"] = value; }
        }
        public bool Habilitado
        {
            get { return txtPais.Enabled; }
            set { txtPais.Enabled = value; }
        }

        public void CargarPaises(IEnumerable<string> paises)
        {
            StringBuilder opciones = new StringBuilder();

            opciones.Append(
                "<div data-paises=\"true\" style=\"display:none;\">");

            if (paises != null)
            {
                foreach (string pais in paises)
                {
                    if (!string.IsNullOrWhiteSpace(pais))
                    {
                        opciones.Append("<span data-pais=\"")
                            .Append(HttpUtility.HtmlAttributeEncode(pais))
                            .Append("\"></span>");
                    }
                }
            }

            opciones.Append("</div>");

            litPaises.Text = opciones.ToString();
        }

        protected override void OnPreRender(System.EventArgs e)
        {
            base.OnPreRender(e);

            rfvPais.ValidationGroup = GrupoValidacion;
            revPais.ValidationGroup = GrupoValidacion;
        }
    }
}
