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
    public partial class Empleado : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Sesion vSesion = (Sesion)Session["Sesion"];
            if (vSesion != null)
            {
                btnSesion.Text = "Cerrar Sesión";
                HabilitarPermisos();
            }

            if (IsPostBack)
            {
            }
            else
            {
                List<Idioma> listaIdiomas = (List<Idioma>)Application["ListaDeIdiomas"];
                ddlIdioma.DataSource = listaIdiomas;
                ddlIdioma.DataValueField = "Nombre";
                ddlIdioma.DataBind();
                ddlIdioma_SelectedIndexChanged(null, null);
            }

            ActualizarIdioma();
        }

        public event EventHandler ContentActualizarIdioma;

        protected void HabilitarPermisos()
        {
            Sesion sesion = (Sesion)Session["Sesion"];
            Sesion_TEC sesion_TEC = new Sesion_TEC();
            bool vHabilitado = false;

            lblNombreUsuarioMenu.Text = sesion.Usuario.Nombre + " " + sesion.Usuario.Apellido;
            //Modulo Clientes
            vHabilitado = sesion_TEC.Validar("Modulo Clientes", sesion);
            if (!vHabilitado)
            {
                if (this.FindControl("pnlClientes") != null)
                {
                    this.FindControl("pnlClientes").Visible = false;
                }
            }
            //Modulo Eventos
            vHabilitado = sesion_TEC.Validar("Modulo Eventos", sesion);
            if (!vHabilitado)
            {
                if (this.FindControl("pnlEventos") != null)
                {
                    this.FindControl("pnlEventos").Visible = false;
                }
            }

            //Modulo Sistemas
            bool habilitarModuloSistemas = false;

            vHabilitado = sesion_TEC.Validar("Gestion de Permisos", sesion);
            if (!vHabilitado)
            {
                if (this.FindControl("pnlGestionDePermisos") != null)
                {
                    this.FindControl("pnlGestionDePermisos").Visible = false;
                }
            }
            else
            {
                habilitarModuloSistemas = true;
            }

            vHabilitado = sesion_TEC.Validar("Backup Restore", sesion);
            if (!vHabilitado)
            {                
                if (this.FindControl("pnlBackUpRestore") != null)
                {
                    this.FindControl("pnlBackUpRestore").Visible = false;
                }
            }
            else
            {
                habilitarModuloSistemas = true;
            }

            vHabilitado = sesion_TEC.Validar("Integridad", sesion);
            if (!vHabilitado)
            {
                if (this.FindControl("pnlIntegridad") != null)
                {
                    this.FindControl("pnlIntegridad").Visible = false;
                }
            }
            else
            {
                habilitarModuloSistemas = true;
            }

            vHabilitado = sesion_TEC.Validar("Bitacora", sesion);
            if (!vHabilitado)
            {
                if (this.FindControl("pnlBitacora") != null)
                {
                    this.FindControl("pnlBitacora").Visible = false;
                }
            }
            else
            {
                habilitarModuloSistemas = true;
            }

            vHabilitado = sesion_TEC.Validar("Idioma", sesion);
            if (!vHabilitado)
            {
                if (this.FindControl("pnlIdioma") != null)
                {
                    this.FindControl("pnlIdioma").Visible = false;
                }
            }
            else
            {
                habilitarModuloSistemas = true;
            }
                       
            if (!habilitarModuloSistemas)
            {
                if (this.FindControl("pnlSistema") != null)
                {
                    this.FindControl("pnlSistema").Visible = false;
                }
            }

            //Modulo Informes
            bool habilitarModuloInformes = false;

            vHabilitado = sesion_TEC.Validar("Resumen Organizador", sesion);
            if (!vHabilitado)
            {
                if (this.FindControl("pnlResumenPorOrganizador") != null)
                {
                    this.FindControl("pnlResumenPorOrganizador").Visible = false;
                }
            }
            else
            {
                habilitarModuloInformes = true;
            }

            vHabilitado = sesion_TEC.Validar("Resumen Servicio", sesion);
            if (!vHabilitado)
            {
                if (this.FindControl("pnlResumenPorServicio") != null)
                {
                    this.FindControl("pnlResumenPorServicio").Visible = false;
                }
            }
            else
            {
                habilitarModuloInformes = true;
            }
            
            if (!habilitarModuloInformes)
            {
                if (this.FindControl("pnlInformes") != null)
                {
                    this.FindControl("pnlInformes").Visible = false;
                }
            }

        }

        protected void ActualizarIdioma()
        {
            Idioma idioma = (Idioma)Session["IdiomaActual"];
            List<Traduccion> listaTraducciones = idioma.ListaTraducciones;

            #region Tracciones de esta pagina

            //Cerrar Sesión
            if (this.FindControl("btnSesion") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_Encabezado_Sesion";
                });
                btnSesion.Text = traduccion.MensajeTraducido;
            }
            
            //Ayuda
            if (this.FindControl("lbtnAyuda") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_Encabezado_Ayuda";
                });
                lbtnAyuda.Text = traduccion.MensajeTraducido;
            }

            //Cambiar Password
            if (this.FindControl("hlCambiarPassword") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_Cambiar_Password";
                });
                hlCambiarPassword.Text = traduccion.MensajeTraducido;
            }

            //Mi Reputación
            if (this.FindControl("hlMiReputacion") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_MiReputacion";
                });
                hlMiReputacion.Text = traduccion.MensajeTraducido;
            }

            //Clientes
            if (this.FindControl("hlClientes") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_Clientes";
                });
                hlClientes.Text = traduccion.MensajeTraducido;
            }

            //Eventos
            if (this.FindControl("hlEventos") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_Eventos";
                });
                hlEventos.Text = traduccion.MensajeTraducido;
            }

            //Sistema
            if (this.FindControl("lblSistema") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_Sistema";
                });
                lblSistema.Text = traduccion.MensajeTraducido;
            }

            //Informes
            if (this.FindControl("lblInformes") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_Informes";
                });
                lblInformes.Text = traduccion.MensajeTraducido;
            }

            //Gestion de Permisos
            if (this.FindControl("hlGestionDePermisos") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_GestionDePermisos";
                });
                hlGestionDePermisos.Text = traduccion.MensajeTraducido;
            }

            //Verificar Integridad
            if (this.FindControl("hlIntegridad") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_VerificarIntegridad";
                });
                hlIntegridad.Text = traduccion.MensajeTraducido;
            }

            //Bitacora
            if (this.FindControl("hlBitacora") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_Bitacora";
                });
                hlBitacora.Text = traduccion.MensajeTraducido;
            }

            //Idiomas
            if (this.FindControl("hlIdioma") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_Idiomas";
                });
                hlIdioma.Text = traduccion.MensajeTraducido;
            }

            //Resúmen por Organizador
            if (this.FindControl("hlResumenPorOrganizador") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_ResumenPorOrganizador";
                });
                hlResumenPorOrganizador.Text = traduccion.MensajeTraducido;
            }

            //Resúmen por Servicios
            if (this.FindControl("hlResumenPorServicio") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_MenuPrin_ResumenPorServicio";
                });
                hlResumenPorServicio.Text = traduccion.MensajeTraducido;
            }

            //Atención al Cliente
            if (this.FindControl("lblAtencionAlCliente") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_lblAtencionAlCliente";
                });
                lblAtencionAlCliente.Text = traduccion.MensajeTraducido;
            }

            //Lunes a viernes
            if (this.FindControl("lblHorarios") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_lblHorarios";
                });
                lblHorarios.Text = traduccion.MensajeTraducido;
            }

            //Sabados
            if (this.FindControl("lblHorarios2") != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "EmpleadoMaster_lblHorarios2";
                });
                lblHorarios2.Text = traduccion.MensajeTraducido;
            }

            #endregion

            if (ContentActualizarIdioma != null)
            {
                ContentActualizarIdioma(this, EventArgs.Empty);
            }

        }

        protected void ibtnLogoAnavi_Click(object sender, ImageClickEventArgs e)
        {
            Sesion sesion = (Sesion)Session["Sesion"];
            Usuario usuario = sesion.Usuario;
            switch (usuario.TipoUsuario)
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
                default:
                    break;
            }
        }

        protected void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            Sesion vSesion = (Sesion)Session["Sesion"];
            if (vSesion != null)
            {
                Session.Clear();
                Response.Redirect("~/Inicio.aspx");
            }
            else
            {
                Response.Redirect("~/LogIn.aspx");
            }
        }
  
        protected void ddlIdioma_SelectedIndexChanged(object sender, EventArgs e)
        {
            Control control = null;
            string controlName = Page.Request.Params["__EVENTTARGET"]; 
            if (!String.IsNullOrEmpty(controlName)) { 
                control = Page.FindControl(controlName);

                //if (controlName != "ctl00$cph$gvEventosPendientesDeAsignacion")
                if (controlName == "ctl00$ddlIdioma")
                {
                    List<Idioma> ListaIdiomas = (List<Idioma>)Application["ListaDeIdiomas"];
                    foreach (Idioma i in ListaIdiomas)
                    {
                        if (i.Nombre == ddlIdioma.SelectedItem.Text)
                        {
                            Session["IdiomaActual"] = i;
                        }
                    }
                    ActualizarIdioma();
                }
                else
                {
                    Idioma idiomaActual = (Idioma)Session["IdiomaActual"];
                    foreach (ListItem item in ddlIdioma.Items)
                    {
                        if (idiomaActual.Nombre == item.Text)
                        {
                            item.Selected = true;
                        }
                        else
                        {
                            item.Selected = false;
                        }
                    }
                }

            }
            else
            {
                Idioma idiomaActual = (Idioma)Session["IdiomaActual"];
                foreach (ListItem item in ddlIdioma.Items)
                {
                    if (idiomaActual.Nombre == item.Text)
                    {
                        item.Selected = true;
                    }
                    else
                    {
                        item.Selected = false;
                    }
                }

            }
        }

        protected void btnCerrarSesion_Click(object sender, ImageClickEventArgs e)
        {
            Sesion sesion = (Sesion)Session["Sesion"];
            if (sesion != null)
            {
                Sesion_TEC sesion_TEC = new Sesion_TEC();
                Usuario usuario = sesion.Usuario;
                sesion_TEC.CerrarSesion(ref usuario);
                Session.Abandon();
                Session["Sesion"] = null;
            }
            Response.Redirect("Inicio.aspx");
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Sesion sesion = (Sesion)Session["Sesion"];
            if (sesion != null)
            {
                Sesion_TEC sesion_TEC = new Sesion_TEC();
                Usuario usuario = sesion.Usuario;
                sesion_TEC.CerrarSesion(ref usuario);
                Session.Abandon();
                Session["Sesion"] = null;
            }
            Response.Redirect("Inicio.aspx");
        }

    }

}