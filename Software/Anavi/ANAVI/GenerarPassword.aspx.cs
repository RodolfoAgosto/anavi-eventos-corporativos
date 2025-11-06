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
    public partial class GenerarPassword : System.Web.UI.Page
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
                MasterPage masterPage = this.Master;
                masterPage.FindControl("btnUsuario").Visible = false;
                masterPage.FindControl("imgIniciarSesion").Visible = false;
            }
        
        }

        protected void btnGenerarPassword_Click(object sender, EventArgs e)
        {
            //Se declaran las variables del tipo string y se remplazan los caracteres ; y --
            //para evitar sql inyection.
            string vUsuario = txtInputUsuario.Text.Replace(";", "").Replace("--", "");            
            RespuestaGenerarPassword vRespuestaGenerarPassword;
            Sesion_TEC vSesionTEC = new Sesion_TEC();

            if (txtInputUsuario.Text.Contains("@"))
            {
                vRespuestaGenerarPassword = vSesionTEC.GenerarPasswordEmail(vUsuario);
            }
            else
            {
                vRespuestaGenerarPassword = vSesionTEC.GenerarPasswordNombreUsuario(vUsuario);
            }
            switch (vRespuestaGenerarPassword)
            {
                case RespuestaGenerarPassword.PasswordGenerada:
                    pnlReseteo.Visible = false;
                    pnlMailEnviado.Visible = true;
                    break;
                case RespuestaGenerarPassword.UsuarioBloqueado:
                    lblTextBoxInputUsuario.Text = "El usuario se encuentra bloqueado.";
                    break;
                case RespuestaGenerarPassword.UsuarioDeshabilitado:
                    lblTextBoxInputUsuario.Text = "El usuario no está habilitado.";
                    break;
                case RespuestaGenerarPassword.UsuarioInexistente:
                    txtInputUsuario.Text = "";
                    lblTextBoxInputUsuario.Text = "Revisá tu e-mail o usuario.";
                    break;
                default:
                    // code block
                    break;
            }
        
        }

        protected void btnReintentar_Click(object sender, EventArgs e)
        {
            Response.Redirect("LogIn.aspx");
        }

    }
}