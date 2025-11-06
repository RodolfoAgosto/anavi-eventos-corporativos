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
    public partial class CambiarPasswordEmailCheck : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Si existe una sesion activa se redirige a la pagina correspondiente
            Sesion vSesion = (Sesion)Session["Sesion"];
            if (vSesion == null)
            {
                Response.Redirect("~/Inicio.aspx");
            }
            if (vSesion.Usuario.EmailCheck == true)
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
                MasterPage masterPage = this.Master;
                masterPage.FindControl("btnUsuario").Visible = false;
                masterPage.FindControl("imgIniciarSesion").Visible = false;
            }
        }

        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            try
            {
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuario = sesion.Usuario;
                usuario.EmailCheck = true;
                usuario.Password = GestorCriptografia_TEC.Hash(txtPassword.Text);
                Usuario_TEC usuario_TEC = new Usuario_TEC();
                usuario_TEC.Modificacion(ref usuario);
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('Modificación exitosa!','El usuario ha sido modificado.','success').then((value) => { window.location ='CambiarPasswordEmailCheck.aspx'; });", true);
                Session["MensajePasswordModificada"] = (bool)true;
                switch (sesion.Usuario.TipoUsuario)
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
            catch (Exception ex)
            {
                string exe = ex.Message;
                throw;
            }
        }
    }
}