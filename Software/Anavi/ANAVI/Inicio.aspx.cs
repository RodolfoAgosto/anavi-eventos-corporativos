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
    public partial class Inicio : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Valida si la pagina debe mostrar el mensaje de error de integridad.
            string mensajeErrorDeIntegridad = (string)Session["MensajeErrorDeIntegridad"];                                                               
            if (mensajeErrorDeIntegridad != null)
            {
                //Mensaje
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡La base de datos no es consistente!','" + mensajeErrorDeIntegridad + "','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
                Session.Abandon();
            }

            Idioma_TEC idioma_TEC = new Idioma_TEC();
            List<Idioma> idiomas = idioma_TEC.ListarIdiomas();
            ddlIdioma.DataSource = idiomas;
            ddlIdioma.DataValueField = "Nombre";
            ddlIdioma.DataBind();

            Sesion sesion = (Sesion)Session["Sesion"];
            if(sesion != null)
            {
                Sesion_TEC sesion_TEC = new Sesion_TEC();
                Usuario usuario = sesion.Usuario;
                sesion_TEC.CerrarSesion(ref usuario);
                Session.Abandon();
                Session["Sesion"] = null;
            }
        }

        protected void ibtnLogoAnavi_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }

        protected void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            Response.Redirect("LogIn.aspx");
        }
    
    }
}