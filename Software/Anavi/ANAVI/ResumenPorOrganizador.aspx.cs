using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_NEGOCIO;

namespace ANAVI
{
    public partial class ResumenPorOrganizador : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {

            }
            else
            {
                //Inicio Fecha Desde
                txtDesde.Text = DateTime.Today.AddMonths(-1).ToString("yyyy-MM-dd");
                //Inicio Fecha Hasta
                txtHasta.Text = DateTime.Today.ToString("yyyy-MM-dd");
                DateTime fechaDesde = System.DateTime.Now.AddMonths(-1);
                DateTime fechaHasta = System.DateTime.Now;
                Actualizar(fechaDesde, fechaHasta);
            }
        }

        protected void Actualizar(DateTime fechaDesde, DateTime fechaHasta)
        {
            Informe_NEG informe_NEG = new Informe_NEG();
            chartResumen.Series["Series1"].XValueMember = "NombreCompleto";
            chartResumen.Series["Series1"].YValueMembers = "ImporteTotal";
            chartResumen.DataSource = informe_NEG.ResumenPorOrganizador(fechaDesde, fechaHasta);
            chartResumen.DataBind();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            DateTime fechaDesde = Convert.ToDateTime(txtDesde.Text);
            DateTime fechaHasta = Convert.ToDateTime(txtHasta.Text);

            Actualizar(fechaDesde, fechaHasta);
        }
    }
}