using BE;
using BLL_TECNICA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ANAVI
{
    public partial class Bienvenida : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Si existe una sesion activa se redirige a la pagina correspondiente
            Sesion vSesion = (Sesion)Session["Sesion"];
            if (vSesion != null)
            {
                switch (vSesion.Usuario.TipoUsuario)
                {
                    case "Cliente":
                        Response.Redirect("~/PrincipalCliente.aspx");
                        break;
                    case "Proveedor":
                        Response.Redirect("~/MiCuentaProveedor.aspx");
                        break;
                    case "Empleado":
                        Response.Redirect("~/MisEventosOrganizador.aspx");
                        break;
                }
            }
            else
            {
                Idioma_TEC idioma_TEC = new Idioma_TEC();
                List<Idioma> idiomas = idioma_TEC.ListarIdiomas();
                ddlIdioma.DataSource = idiomas;
                ddlIdioma.DataValueField = "Nombre";
                ddlIdioma.DataBind();
            }
        }

        protected void ibtnLogoAnavi_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }

        protected void btnInicio_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/LogIn.aspx");
        }

        protected void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            Response.Redirect("LogIn.aspx");
        }

    }

}