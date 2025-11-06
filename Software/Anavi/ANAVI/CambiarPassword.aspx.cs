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
    public partial class CambiarPassword : System.Web.UI.Page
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
                }
            }
            else
            {
            }
        }

        protected void btnCambiar_Click(object sender, EventArgs e)
        {
            try
            {
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuario = sesion.Usuario;
                Sesion_TEC sesion_TEC = new Sesion_TEC();

                RespuestaAcceso vRespuestaAcceso;
                vRespuestaAcceso = sesion_TEC.IniciarSesionNombreUsuario(usuario.NombreUsuario, txtInputPassword.Text);

                switch (vRespuestaAcceso)
                {
                    case RespuestaAcceso.AccesoValido:
                        usuario.Password = GestorCriptografia_TEC.Hash(txtPassword.Text);
                        Usuario_TEC usuario_TEC = new Usuario_TEC();
                        usuario_TEC.Modificacion(ref usuario);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('Modificación exitosa!','El contrasela ha sido modificada.','success').then((value) => { window.location ='CambiarPasswordEmailCheck.aspx'; });", true);
                        txtInputPassword.Text = "";
                        lblTxtInputPassword.Text = "";
                        txtPassword.Text = "";
                        lblPassword.Text = "";
                        txtReingresarPassword.Text = "";
                        lblReingresarPassword.Text = "";
                        break;
                    case RespuestaAcceso.Reintentar:
                        txtInputPassword.Text = "";
                        lblTxtInputPassword.Text = "Revisá tu clave.";
                        rfvPassword.Text = "";
                        break;
                    case RespuestaAcceso.UsuarioBloqueado:
                        txtInputPassword.Text = "";
                        lblTxtInputPassword.Text = "El usuario se encuentra bloqueado.";
                        txtPassword.Text = "";
                        lblPassword.Text = "";
                        txtReingresarPassword.Text = "";
                        lblReingresarPassword.Text = "";
                        break;
                    case RespuestaAcceso.UsuarioDeshabilitado:
                        txtInputPassword.Text = "";
                        lblTxtInputPassword.Text = "El usuario no está habilitado.";
                        txtPassword.Text = "";
                        lblPassword.Text = "";
                        txtReingresarPassword.Text = "";
                        lblReingresarPassword.Text = "";
                        break;
                    default:
                        // code block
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