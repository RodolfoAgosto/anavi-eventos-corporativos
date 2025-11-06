using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_TECNICA;

namespace ANAVI
{
    public partial class WebFormBitacora : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            txtDesde.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
            txtHasta.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
            if (IsPostBack)
            {
                //Valida que la Fecha Desde no sea mayor a la Fecha Hasta
                DateTime fechaDesde;
                if (txtDesde.Text == "")
                {
                   fechaDesde = System.DateTime.Now.AddMonths(-1);
                }
                else
                {
                   fechaDesde = Convert.ToDateTime(txtDesde.Text);
                }
                DateTime fechaHasta = Convert.ToDateTime(txtHasta.Text);
                if (fechaDesde > fechaHasta)
                {
                    txtDesde.Text = fechaHasta.AddDays(-1).ToString("yyyy-MM-dd");
                }
            }
            else
            {
                //Inicio Fecha Desde
                txtDesde.Text = DateTime.Today.AddMonths(-1).ToString("yyyy-MM-dd");
                actualizarGVBitacora();
                //Inicio Fecha Hasta
                txtHasta.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            actualizarGVBitacora();
        }

        protected void actualizarGVBitacora()  
        {
            Bitacora vBitacora = new Bitacora();
            Bitacora_TEC vBitacoraTEC = new Bitacora_TEC();
            List<Bitacora> vListaDeBitacoras;

            //Fecha Desde
            if (txtDesde.Text != "")
            {
                vBitacora.Fecha = Convert.ToDateTime(txtDesde.Text);
            }
            else
            {
                vBitacora.Fecha = Convert.ToDateTime(System.DateTime.Now.AddYears(-10));
            }
            //Tipo
            if (rblTipo.SelectedItem.Text == "Actualización")
            {
                vBitacora.Tipo = "Actualizacion";
            }
            else if (rblTipo.SelectedItem.Text == "Evento")
            {
                vBitacora.Tipo = "Evento";
            }
            else if (rblTipo.SelectedItem.Text == "Excepción")
            {
                vBitacora.Tipo = "Excepción";
            }
            else if (rblTipo.SelectedItem.Text == "Todos")
            {
                vBitacora.Tipo = null;
            }
            //Codifo Usuario
            if (txtCodigoUsuario.Text != "")
            {
                vBitacora.CodigoUsuario = txtCodigoUsuario.Text;
            }
            //Codigo Bitacora
            if (txtCodigoBitacora.Text != "")
            {
                vBitacora.CodigoBitacora = txtCodigoBitacora.Text;
            }
            //Tipo de Objeto
            if (txtTipoObjeto.Text != "")
            {
                vBitacora.TipoDeObjeto = txtTipoObjeto.Text;
            }
            //Identificado de Objeto
            if (txtIdentificadorObjeto.Text != "")
            {
                vBitacora.IdentificadorDeObjeto = txtIdentificadorObjeto.Text;
            }
            //Fecha Hasta
            DateTime fHasta = Convert.ToDateTime("01/01/2050");
            if (txtHasta.Text != "")
            {
                fHasta = Convert.ToDateTime(txtHasta.Text).AddDays(1);
            }

            vListaDeBitacoras = vBitacoraTEC.ListarBitacoras(vBitacora, fHasta);

            gvBitacora.DataSource = null;
            gvBitacora.DataSource = vListaDeBitacoras;
            gvBitacora.DataBind();
        }

    }
}