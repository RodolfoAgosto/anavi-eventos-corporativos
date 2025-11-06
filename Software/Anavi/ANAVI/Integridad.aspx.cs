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
    public partial class Integridad : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Valida si la pagina debe mostrar el mensaje de error de integridad.
            string mensajeErrorDeIntegridad = (string)Session["MensajeErrorDeIntegridad"];
            if (mensajeErrorDeIntegridad != null)
            {
                //Mensaje
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡La base de datos no es consistente!','" + mensajeErrorDeIntegridad + "','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
                Session["mensajeErrorDeIntegridad"] = null;
            }
        }

        protected void btnForzarIntegridad_Click(object sender, EventArgs e)
        {
            GestorIntegridad_TEC gestorIntegridad_TEC = new GestorIntegridad_TEC();
            gestorIntegridad_TEC.ForzarRestauracion();
            ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Restauración exitosa!','La integridad de la base ha sido restaurada.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
        }
    
    }
}