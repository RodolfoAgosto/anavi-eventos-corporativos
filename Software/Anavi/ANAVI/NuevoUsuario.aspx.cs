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
    public partial class NuevoUsuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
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
            catch (CorruptedDatabaseException)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error de integridad!','Consulte con el administrador.','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
            }
            catch (Exception)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
            }
        }

        protected void ButtonIngresar_Click(object sender, EventArgs e)
        {
            Usuario_TEC vUsuario_TEC = new Usuario_TEC();

            //Modifica el Email para que todos los caracteres sean en minusculas
            txtEmail.Text = txtEmail.Text.ToLower();
            //Quita los espacios en blanco
            txtEmail.Text = txtEmail.Text.Trim();

            Usuario vUsuario_SEG = new Usuario
            {
                Email = txtEmail.Text
            };
            vUsuario_TEC.Consulta(ref vUsuario_SEG);

            if (Convert.ToString(vUsuario_SEG.ID) != "0")
            {
                txtEmail.Text = "";
                lblEmailExistente.Enabled = true;
                lblEmailExistente.Visible = true;
            }
            else
            {
                lblEmailExistente.Enabled = false;
                lblEmailExistente.Visible = false;
                string vTipoUsuario = "";
                if (CheckBoxSoyProveedor.Checked)
                {
                    vTipoUsuario = "Proveedor";
                }
                else
                {
                    vTipoUsuario = "Cliente";
                }
                Sesion_TEC vSesion_TEC = new Sesion_TEC();
                vSesion_TEC.CrearUsuarioExterno(txtEmail.Text, "", vTipoUsuario);
                Response.Redirect("~/Bienvenida.aspx");
            }
        }    

    }

}