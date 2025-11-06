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
    public partial class WebFormIdioma : System.Web.UI.Page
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
                  validarAcceso = sesion_TEC.Validar("Idioma", vSesion);
                  if (!validarAcceso)
                  {
                     Response.Redirect("Inicio.aspx");
                  }
                  else
                  {
                     if (IsPostBack)
                     {

                     }
                     else
                     {
                        ActualizarDropDownListIdiomas();
                     }
                  }
               }
            }

        }

        protected void ActualizarDropDownListIdiomas()
        {
           ddlIdiomas.DataSource = null;
           List<Idioma> listaIdiomasApplication = (List<Idioma>)Application["ListaDeIdiomas"];
           List<Idioma> listaIdiomasEditables = new List<Idioma>();
           foreach (Idioma item in listaIdiomasApplication)
           {
              Idioma idiomaClone = (Idioma)item.Clone();
              listaIdiomasEditables.Add(idiomaClone);
           }
           Session["ListaDeIdiomasEditables"] = listaIdiomasEditables;
           ddlIdiomas.DataSource = listaIdiomasEditables;
           ddlIdiomas.DataValueField = "Nombre";
           ddlIdiomas.DataBind();
           string nombreIdioma = ddlIdiomas.SelectedItem.Text;
           seleccionarIdioma();
        }

        protected void btnAceptarCrearIdioma_Click(object sender, EventArgs e)
        {
           if (tbNombre.Text == "")
           {
              ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Faltan datos!', 'Complete el nombre del idioma.', 'error')</script>");
           }
           else
           {
              Idioma_TEC idioma_TEC = new Idioma_TEC();
              Idioma idioma = new Idioma
              {
                 Nombre = tbNombre.Text
              };
              idioma_TEC.Alta(idioma);
              tbNombre.Text = "";
              ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Alta exitosa!', 'El idioma ha sido creado.', 'success');</script>");
              List<Idioma> listaIdiomas = idioma_TEC.ListarIdiomas();
              Application["ListaDeIdiomas"] = listaIdiomas;
              ActualizarDropDownListIdiomas();
           }

        }

        private void ActualizarDataGridTraducciones(ref Idioma pIdioma)
        {
           gvTraducciones.DataSource = null;
           gvTraducciones.DataSource = pIdioma.ListaTraducciones;
           gvTraducciones.ShowHeaderWhenEmpty = true;
           gvTraducciones.DataBind();
        }

        protected void ddlIdiomas_SelectedIndexChanged(object sender, EventArgs e)
        {
           seleccionarIdioma();
        }

        protected void seleccionarIdioma()
        {
           List<Idioma> vListaIdiomas = (List<Idioma>)Session["ListaDeIdiomasEditables"];
           Control control = null;
           string controlName = Page.Request.Params["__EVENTTARGET"];
           if (!String.IsNullOrEmpty(controlName))
           {
              control = Page.FindControl(controlName);
              if (controlName == "ctl00$cph$ddlIdiomas" || controlName == "ctl00$cph$btnGuardarCambios")
              {
                 foreach (Idioma i in vListaIdiomas)
                 {
                    if (i.Nombre == ddlIdiomas.SelectedItem.Text)
                    {
                       Idioma idioma1 = i;
                       Session["IdiomaSeleccionado"] = idioma1.Clone();
                    }
                 }
              }
           }
           else
           {
              foreach (Idioma i in vListaIdiomas)
              {
                 if (i.Nombre == ddlIdiomas.SelectedItem.Text)
                 {
                    Idioma idioma1 = i;
                    Session["IdiomaSeleccionado"] = idioma1.Clone();
                 }
              }
           }
           Idioma idioma = (Idioma)Session["IdiomaSeleccionado"];
           ActualizarDataGridTraducciones(ref idioma);

        }

        protected void gvTraducciones_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvTraducciones, "Select$" + e.Row.RowIndex);
            }
        }

        protected void gvTraducciones_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvTraducciones.EditIndex = -1;
            seleccionarIdioma();
        }

        protected void gvTraducciones_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvTraducciones.EditIndex = e.NewEditIndex;
            seleccionarIdioma();
        }

        protected void gvTraducciones_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            Idioma idioma = (Idioma)Session["IdiomaSeleccionado"];
            List<Traduccion> ListaTraducciones = idioma.ListaTraducciones;
            foreach (GridViewRow row in gvTraducciones.Rows)
            {
                if (row.RowIndex == e.RowIndex)
                {
                    foreach (Traduccion t in ListaTraducciones)
                    {
                        Label lblColumnaCodigo = (Label)(row.FindControl("lblColumnaCodigo"));
                        if ( lblColumnaCodigo.Text == t.Codigo)
                        {
                            Session["TraduccionSeleccionada"] = t;
                        }
                    }
                }
            }
            GridViewRow fila = gvTraducciones.Rows[e.RowIndex];
            Traduccion traduccion = (Traduccion)Session["TraduccionSeleccionada"];
            TextBox textBox = (TextBox)fila.FindControl("txtColumnaMensajeTraducido");
            traduccion.MensajeTraducido = textBox.Text;
            idioma.ListaTraducciones.Find(item => item.Codigo == traduccion.Codigo).MensajeTraducido = traduccion.MensajeTraducido;
            gvTraducciones.EditIndex = -1;
            ActualizarDataGridTraducciones(ref idioma);
        }
                
        protected void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            Idioma_TEC idioma_TEC = new Idioma_TEC();
            Idioma idioma = (Idioma)Session["IdiomaSeleccionado"];
            idioma_TEC.Actualizar(idioma);
            List<Idioma> idiomasApplicacion = idioma_TEC.ListarIdiomas();
            Application["ListaDeIdiomas"] = idiomasApplicacion;
            ActualizarDropDownListIdiomas();
            //Mensaje Cambios Ok
            Idioma idiomaActual = (Idioma)Session["IdiomaActual"];
            List<Traduccion> traducciones = idiomaActual.ListaTraducciones;
            string mensajeTitulo = traducciones.Find(item => item.Codigo == "Idioma_MensajeActualizacion_mensajeTitulo").MensajeTraducido;
            string mensajeContenido = traducciones.Find(item => item.Codigo == "Idioma_MensajeActualizacion_mensajeContenido").MensajeTraducido;
            ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('" + mensajeTitulo + "', '" + mensajeContenido + "', 'success');</script>");
        }

    }

}