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
    public partial class ResumenPorServicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                chartResumen.Series["Series1"].Points.Clear();
                chartResumen.Series["Series1"].Points.AddXY("Traslados", 30);
                chartResumen.Series["Series1"].Points.AddXY("Deco", 20);
                chartResumen.Series["Series1"].Points.AddXY("Catering", 50);
                chartResumen.Series["Series1"].Points.AddXY("Sistema de sonido", 60);
                chartResumen.Series["Series1"].Points.AddXY("Espacio", 70);
                chartResumen.Series["Series1"].Points.AddXY("FotografiaVideo", 90);

            }
            else
            {
                chartResumen.Series["Series1"].Points.Clear();
                chartResumen.Series["Series1"].Points.AddXY("Traslados", 30);
                chartResumen.Series["Series1"].Points.AddXY("Deco", 20);
                chartResumen.Series["Series1"].Points.AddXY("Catering", 50);
                chartResumen.Series["Series1"].Points.AddXY("Sistema de sonido", 60);
                chartResumen.Series["Series1"].Points.AddXY("Espacio", 70);
                chartResumen.Series["Series1"].Points.AddXY("FotografiaVideo", 90);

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
            chartResumen.Series["Series1"].XValueMember = "NombreServicio";
            chartResumen.Series["Series1"].YValueMembers = "ImporteTotal";
            chartResumen.DataSource = informe_NEG.ResumenPorServicio(fechaDesde, fechaHasta);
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