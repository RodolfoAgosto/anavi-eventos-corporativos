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
    public partial class CambiosUsuario : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Validar Permisos
            Sesion vSesion = (Sesion)Session["Sesion"];
            if (vSesion == null)
            {
                Response.Redirect("Inicio.aspx");
            }
            else
            {
                if (vSesion.Usuario.TipoUsuario == "Cliente" || vSesion.Usuario.TipoUsuario == "Proveedor")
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
                    bool validarAcceso = false;
                    Sesion_TEC sesion_TEC = new Sesion_TEC();
                    validarAcceso = sesion_TEC.Validar("Gestion de Permisos", vSesion);
                    if (!validarAcceso)
                    {
                        Response.Redirect("Inicio.aspx");
                    }
                    else
                    {                        
                        if (IsPostBack)
                        {
                            // TabName.Value = Request.Form[TabName.Value];
                        }
                        else
                        {
                            Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                            Usuario usuario = (Usuario)Session["UsuarioSeleccionado"];
                            if (usuario != null)
                            {
                                List<UsuarioBitacora> usuarioBitacoras= bitacora_TEC.ListarCambios(ref usuario);
                                gvResultados.DataSource = usuarioBitacoras;
                                gvResultados.ShowHeaderWhenEmpty = true;
                                gvResultados.DataBind();
                            }
                        }
                    }
                }
            }

        }

        protected void lbVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdministracionDePerfilesDeUsuarios.aspx");
        }

    }
}