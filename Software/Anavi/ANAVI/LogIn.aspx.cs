using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_NEGOCIO;
using BLL_TECNICA;


namespace ANAVI
{
    public partial class LogIn : System.Web.UI.Page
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
               if (IsPostBack)
               {
               }
               else
               {                  
                  //GestorIntegridad_TEC gestorIntegridad_TEC = new GestorIntegridad_TEC();
                  //gestorIntegridad_TEC.VerificarIntegridad();                  
               }
               MasterPage masterPage = this.Master;
               masterPage.FindControl("btnUsuario").Visible = false;
               masterPage.FindControl("imgIniciarSesion").Visible = false;        
            }
        
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                //Se declaran las variables del tipo string y se remplazan los caracteres ; y -- para evitar sql inyection.
                string vUsuario = txtInputUsuario.Text.Replace(";", "").Replace("--", "");
                string vPassword = txtInputPassword.Text.Replace(";", "").Replace("--", "");

                RespuestaAcceso vRespuestaAcceso;

                Sesion_TEC vSesionTEC = new Sesion_TEC();
                Usuario_TEC vUsuario_TEC = new Usuario_TEC();

                Usuario vUsuario_SEG = new Usuario();
                Sesion sesion = new Sesion();

                if (txtInputUsuario.Text.Contains("@"))
                {
                    vRespuestaAcceso = vSesionTEC.IniciarSesionEmail(vUsuario, vPassword);
                    vUsuario_SEG.Email = vUsuario;
                }
                else
                {
                    vRespuestaAcceso = vSesionTEC.IniciarSesionNombreUsuario(vUsuario, vPassword);
                    vUsuario_SEG.NombreUsuario = vUsuario;
                }

                switch (vRespuestaAcceso)
                {
                    case RespuestaAcceso.AccesoValido:
                        Session.Add("Sesion", sesion);
                        vUsuario_TEC.Consulta(ref vUsuario_SEG);
                        sesion.Usuario = vUsuario_SEG;
                        RegitrarEnBitacoraInicioDeSesion();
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
                        break;
                    case RespuestaAcceso.AccesoValidoMail:
                        Session.Add("Sesion", sesion);
                        vUsuario_TEC.Consulta(ref vUsuario_SEG);
                        sesion.Usuario = vUsuario_SEG;
                        RegitrarEnBitacoraInicioDeSesion();
                        Response.Redirect("CambiarPasswordEmailCheck");
                        break;
                    case RespuestaAcceso.Reintentar:
                        lblTxtInputPassword.Text = "";
                        lblInputUsuario.Text = "";
                        lblTxtInputPassword.Text = "Revisá tu clave.";
                        rfvPassword.Text = "";
                        break;
                    case RespuestaAcceso.UsuarioBloqueado:
                        lblTxtInputPassword.Text = "";
                        lblInputUsuario.Text = "El usuario se encuentra bloqueado.";
                        lblTxtInputPassword.Text = "";
                        break;
                    case RespuestaAcceso.UsuarioDeshabilitado:
                        lblTxtInputPassword.Text = "";
                        lblInputUsuario.Text = "El usuario no está habilitado.";
                        lblTxtInputPassword.Text = "";
                        break;
                    case RespuestaAcceso.UsuarioInexistente:
                        txtInputUsuario.Text = "";
                        lblTxtInputPassword.Text = "";
                        lblInputUsuario.Text = "Revisá tu e-mail o usuario.";
                        break;
                    default:
                        // code block
                        break;
                }

            }
            catch (CorruptedDatabaseException ex)
            {
                Session["MensajeErrorDeIntegridad"] = (string)ex.MensajePersonalizado;
                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                if(sesion != null)
                {
                    Usuario usuarioSesion = sesion.Usuario;
                    bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                }
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.MensajePersonalizado;
                bitacora.TipoDeObjeto = "Data Base";
                bitacora.IdentificadorDeObjeto = "LogIn - btnIngresar_Click";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);

                IngresarPorContingencia();                                
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "Administracion de Perfiles de Usuarios";
                bitacora.IdentificadorDeObjeto = "";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        protected void IngresarPorContingencia()
        {
            Sesion sesion = new Sesion();

            //Esta variable exceptuara las validaciones de integridad.
            bool verificarIntegridad = false;
            Session["VerificarIntegridad"] = (bool)verificarIntegridad;

            string vUsuario = txtInputUsuario.Text.Replace(";", "").Replace("--", "");
            string vPassword = txtInputPassword.Text.Replace(";", "").Replace("--", "");

            RespuestaAcceso vRespuestaAcceso;

            Sesion_TEC vSesionTEC = new Sesion_TEC();
            vSesionTEC.VerificarIntegridad = false;

            Usuario_TEC vUsuario_TEC = new Usuario_TEC();
            vUsuario_TEC.VerificarIntegridad = false;

            Usuario vUsuario_SEG = new Usuario();
            Sesion sesionContingencia = new Sesion();

            if (txtInputUsuario.Text.Contains("@"))
            {
                vRespuestaAcceso = vSesionTEC.IniciarSesionEmail(vUsuario, vPassword);
                vUsuario_SEG.Email = vUsuario;
            }
            else
            {
                vRespuestaAcceso = vSesionTEC.IniciarSesionNombreUsuario(vUsuario, vPassword);
                vUsuario_SEG.NombreUsuario = vUsuario;
            }

            switch (vRespuestaAcceso)
            {
                case RespuestaAcceso.AccesoValido:
                    Session.Add("Sesion", sesion);
                    vUsuario_TEC.Consulta(ref vUsuario_SEG);
                    sesion.Usuario = vUsuario_SEG;
                    RegitrarEnBitacoraInicioDeSesion();
                    switch (sesion.Usuario.TipoUsuario)
                    {
                        case "Cliente":
                            Session["MensajeErrorDeIntegridad"] = "Consulte con el administrador.";
                            Response.Redirect("~/Inicio.aspx");
                            break;
                        case "Proveedor":
                            Session["MensajeErrorDeIntegridad"] = "Consulte con el administrador.";
                            Response.Redirect("~/Inicio.aspx");
                            break;
                        case "Empleado":
                            Response.Redirect("~/Integridad.aspx");
                            break;
                    }
                    break;
                case RespuestaAcceso.AccesoValidoMail:
                    Session.Add("Sesion", sesion);
                    vUsuario_TEC.Consulta(ref vUsuario_SEG);
                    sesion.Usuario = vUsuario_SEG;
                    RegitrarEnBitacoraInicioDeSesion();
                    switch (sesion.Usuario.TipoUsuario)
                    {
                        case "Cliente":
                            Response.Redirect("~/Inicio.aspx");
                            break;
                        case "Proveedor":
                            Response.Redirect("~/Inicio.aspx");
                            break;
                        case "Empleado":
                            Response.Redirect("~/Integridad.aspx");
                            break;
                    }
                    break;
                case RespuestaAcceso.Reintentar:
                    lblTxtInputPassword.Text = "";
                    lblInputUsuario.Text = "";
                    lblTxtInputPassword.Text = "Revisá tu clave.";
                    rfvPassword.Text = "";
                    break;
                case RespuestaAcceso.UsuarioBloqueado:
                    lblTxtInputPassword.Text = "";
                    lblInputUsuario.Text = "El usuario se encuentra bloqueado.";
                    lblTxtInputPassword.Text = "";
                    break;
                case RespuestaAcceso.UsuarioDeshabilitado:
                    lblTxtInputPassword.Text = "";
                    lblInputUsuario.Text = "El usuario no está habilitado.";
                    lblTxtInputPassword.Text = "";
                    break;
                case RespuestaAcceso.UsuarioInexistente:
                    txtInputUsuario.Text = "";
                    lblTxtInputPassword.Text = "";
                    lblInputUsuario.Text = "Revisá tu e-mail o usuario.";
                    break;
                default:
                    // code block
                    break;
            }
        
        }

        private void RegitrarEnBitacoraInicioDeSesion()
        {
            Sesion sesion = (Sesion)Session["Sesion"];
            Usuario usuario = sesion.Usuario;
            Bitacora vBitacora = new Bitacora
            {
                CodigoUsuario = usuario.NombreUsuario,
                CodigoBitacora = "0004",
                Informacion = "El usuario " + usuario.NombreUsuario + " - " + usuario.Nombre + " " + usuario.Apellido + " ha iniciado una sesión.",
                TipoDeObjeto = "Sesion",
                IdentificadorDeObjeto = usuario.NombreUsuario
            };
            if (usuario.NombreUsuario == null)
            {
                vBitacora.Informacion = "El usuario " + usuario.Email + " ha iniciado una sesión.";
                vBitacora.IdentificadorDeObjeto = usuario.Email;
            }
            Bitacora_TEC vBitacoraTEC = new Bitacora_TEC();
            vBitacoraTEC.RegistrarEnBitacora(vBitacora);
        }

        protected void btnCrearCuenta_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/NuevoUsuario.aspx");
        }

        protected void btnGenerarPassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/GenerarPassword.aspx");
        }

        protected void IbtnLogoAnavi_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    
    }

}