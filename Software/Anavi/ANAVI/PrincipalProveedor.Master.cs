using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL_TECNICA;
using BE;

namespace ANAVI
{
    public partial class PrincipalProveedor : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Idioma_TEC idioma_TEC = new Idioma_TEC();
            List<Idioma> idiomas = idioma_TEC.ListarIdiomas();
            ddlIdioma.DataSource = idiomas;
            ddlIdioma.DataValueField = "Nombre";
            ddlIdioma.DataBind();
            Sesion sesion = (Sesion)Session["Sesion"];
            if (sesion != null && sesion.Usuario != null)
            {
                btnUsuario.Text = sesion.Usuario.Nombre + " " + sesion.Usuario.Apellido;
                if (btnUsuario.Text == " ")
                {
                    btnUsuario.Text = "Usuario";
                }
            }
        }

        protected void ibtnLogoAnavi_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("MiCuentaProveedor.aspx");
        }

    }
}