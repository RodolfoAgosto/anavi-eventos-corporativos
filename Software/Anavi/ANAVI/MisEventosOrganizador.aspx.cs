using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using SEGURIDAD;
using BLL_NEGOCIO;

namespace ANAVI
{
    public partial class MisEventosOrganizador : System.Web.UI.Page
    {
        List<Evento> eventosPendientesDeAsignacion;
        List<Evento> eventosAsignados;

        Evento_NEG evento_NEG = new Evento_NEG();

        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["MensajePasswordModificada"] != null)
            {
                bool mensajePasswordModificada = (bool)Session["MensajePasswordModificada"];
                if (mensajePasswordModificada)
                {
                    Session["MensajePasswordModificada"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('Contraseña modificada!', 'La contraseña ha sido actualizada.', 'success');</script>");
                }
            }

            if (! IsPostBack) 
            {
                gvEventosPendientesDeAsignacion.SelectedIndex = 0;
                ActualizarGridViewEventosPendientesDeAsignacion();                
                ActualizarGridViewMisEventos();
            }
            else
            {
            }
            Master.ContentActualizarIdioma += new EventHandler(ActualizarIdioma);
            gvEventosPendientesDeAsignacion_SelectedIndexChanged(null,null);

        }

        private void ActualizarGridViewEventosPendientesDeAsignacion()
        {
            if(! (eventosPendientesDeAsignacion is null))
            {
                eventosPendientesDeAsignacion.Clear();
            }
            gvEventosPendientesDeAsignacion.DataSource = null;
            eventosPendientesDeAsignacion = evento_NEG.ListarPendientesDeAsignacion();
            Session["EventosPendientesDeAsignacion"] = eventosPendientesDeAsignacion;
            gvEventosPendientesDeAsignacion.DataSource = eventosPendientesDeAsignacion;
            gvEventosPendientesDeAsignacion.ShowHeaderWhenEmpty = true;
            gvEventosPendientesDeAsignacion.DataBind();
            mostrarAsignarme();
        }

        private void ActualizarGridViewMisEventos() 
        {
            if (!(eventosAsignados is null))
            {
                eventosAsignados.Clear();
            }
            gvMisEventos.DataSource = null;
            Sesion sesion = (Sesion)Session["Sesion"];
            Usuario usuario = sesion.Usuario;
            eventosAsignados = evento_NEG.Listar(ref usuario);
            Session["EventosAsignadosOrganizador"] = eventosAsignados;
            gvMisEventos.DataSource = eventosAsignados;
            gvMisEventos.ShowHeaderWhenEmpty = true;
            gvMisEventos.DataBind();
        }

        protected void gvEventosPendientesDeAsignacion_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvEventosPendientesDeAsignacion, "Select$" + e.Row.RowIndex);
            }
            if (e.Row.RowType == DataControlRowType.Header)
            {
                Idioma idioma = (Idioma)Session["IdiomaActual"];
                List<Traduccion> traducciones = idioma.ListaTraducciones;
                e.Row.Cells[0].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVPendDeAsig_FechaDeCreacion").MensajeTraducido;
                e.Row.Cells[1].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVPendDeAsig_Cliente").MensajeTraducido;
                e.Row.Cells[2].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVPendDeAsig_FechaDelEvento").MensajeTraducido;
                e.Row.Cells[3].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVPendDeAsig_CantDeAsist").MensajeTraducido;
                e.Row.Cells[4].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVPendDeAsig_Presupuesto").MensajeTraducido;
                e.Row.Cells[5].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVPendDeAsig_ImporteTotal").MensajeTraducido;

            }
        }

        protected void gvEventosPendientesDeAsignacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            mostrarAsignarme();
        }

        private void mostrarAsignarme()
        {
            gvEventosPendientesDeAsignacion.AlternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            gvEventosPendientesDeAsignacion.RowStyle.BackColor = System.Drawing.Color.FromArgb(245, 243, 240);
            eventosPendientesDeAsignacion = (List<Evento>)Session["EventosPendientesDeAsignacion"];
            gvEventosPendientesDeAsignacion.DataSource = eventosPendientesDeAsignacion;
            gvEventosPendientesDeAsignacion.ShowHeaderWhenEmpty = true;
            gvEventosPendientesDeAsignacion.DataBind();
            foreach (GridViewRow row in gvEventosPendientesDeAsignacion.Rows)
            {
                if (row.RowIndex == gvEventosPendientesDeAsignacion.SelectedIndex)
                {
                    row.BackColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.BorderColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
                    row.BorderStyle = BorderStyle.None;
                    row.Font.Bold = false;                    
                    row.Cells[6].Visible = true;
                    Idioma idioma = (Idioma)Session["IdiomaActual"];
                    List<Traduccion> listaTraducciones = idioma.ListaTraducciones;
                    Button button = (Button)row.Cells[6].FindControl("btnAsignarme");
                    if (button != null)
                    {
                        Traduccion traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                        {
                            return pTraduccion.Codigo == "MisEventosOrganizador_btnAsignarme";
                        });
                        button.Text = traduccion.MensajeTraducido;                       
                    }
                }
                else
                {
                    row.Cells[6].Visible = false;
                }
            }

        }
        
        protected void btnAsignarme_Click(object sender, EventArgs e)
        {
            //Determine the RowIndex of the Row whose Button was clicked.
            int rowIndex = ((sender as Button).NamingContainer as GridViewRow).RowIndex;

            //Get the value of column from the DataKeys using the RowIndex.
            int id = Convert.ToInt32(gvEventosPendientesDeAsignacion.DataKeys[rowIndex].Values[0]);

            Evento eventoSeleccionado = buscarEnEventosPendientesDeAsignacion(id);

            if (eventoSeleccionado != null)
            {
                Sesion sesion  = (Sesion)Session["Sesion"];
                Usuario usuario = sesion.Usuario;
                eventoSeleccionado.Organizador = usuario;
                eventoSeleccionado.Estado = EstadoEvento.EnCurso;
                foreach (Contrato contrato in eventoSeleccionado.ListaDeContratos)
                {
                    contrato.Estado = EstadoContrato.EnCurso;
                }
                Evento_NEG evento_NEG = new Evento_NEG();
                evento_NEG.ModificarEvento(ref eventoSeleccionado);
                ActualizarGridViewEventosPendientesDeAsignacion();
                ActualizarGridViewMisEventos();
                //ClientScript.RegisterStartupScript( UpdatePanelEventosPendientes, this.GetType(), "", "<script> swal('Asignación correcta!', 'El evento te fue asignado correctamente.', 'success');</script>");
                ScriptManager.RegisterClientScriptBlock(UpdatePanelEventosPendientes, this.GetType(), "script", "swal('Asignación correcta!', 'El evento te fue asignado correctamente.', 'success');", true);
            }
        
        }

        protected void btnVerDetalle_Click(object sender, EventArgs e)
        {
            //Determine the RowIndex of the Row whose Button was clicked.
            int rowIndex = ((sender as Button).NamingContainer as GridViewRow).RowIndex;

            //Get the value of column from the DataKeys using the RowIndex.
            int id = Convert.ToInt32(gvMisEventos.DataKeys[rowIndex].Values[0]);

            Evento eventoSeleccionado = buscarEnEventosAsignadosOrganizador(id);

            if (eventoSeleccionado != null)
            {
                Sesion sesion = (Sesion)Session["Sesion"];
                Session["eventoSeleccionadoOrganizador"] = eventoSeleccionado;
                Response.Redirect("DetalleEventoOrganizador.aspx");
            }        
        }
        
        private Evento buscarEnEventosPendientesDeAsignacion(int ID)
        {
            List<Evento> eventos = (List<Evento>)Session["EventosPendientesDeAsignacion"];
            Evento evento = null;
            foreach (Evento eventoColeccion in eventos)
            {
                if(eventoColeccion.ID == ID)
                {
                    evento = eventoColeccion;
                }
            }
            return evento;
        }

        private Evento buscarEnEventosAsignadosOrganizador(int ID)
        {
            eventosAsignados = (List<Evento>)Session["EventosAsignadosOrganizador"];
            Evento evento = null;
            foreach (Evento eventoColeccion in eventosAsignados)
            {
                if (eventoColeccion.ID == ID)
                {
                    evento = eventoColeccion;
                }
            }
            return evento;
        }

        protected void ActualizarIdioma(object sender, EventArgs e)
        {
            Idioma idioma = (Idioma)Session["IdiomaActual"];
            List<Traduccion> listaTraducciones = idioma.ListaTraducciones;
            ActualizarGridViewMisEventos();

            #region Traducciones de esta pagina

            //Eventos
            if (lblEventos != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "MisEventosOrganizador_lblEventos";
                });
                lblEventos.Text = traduccion.MensajeTraducido;
            }

            //Pendientes de Asignación
            if (lblPendientesDeAsignacion != null)
            {
                Traduccion traduccion;
                traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "MisEventosOrganizador_lblPendientesDeAsignacion";
                });
                lblPendientesDeAsignacion.Text = traduccion.MensajeTraducido;
            }

            //Mis Eventos
            if (lblMisEventos != null)
            {
                Traduccion traduccion = listaTraducciones.Find(delegate (Traduccion pTraduccion)
                {
                    return pTraduccion.Codigo == "MisEventosOrganizador_lblMisEventos";
                });
                lblMisEventos.Text = traduccion.MensajeTraducido;
            }

            //GVEventos Pendientes
            ActualizarGridViewEventosPendientesDeAsignacion();

            #endregion
       
        }

        protected void gvMisEventos_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            Idioma idioma = (Idioma)Session["IdiomaActual"];
            List<Traduccion> traducciones = idioma.ListaTraducciones;
            //Encabezados
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVMisEventos_FechaDeCreacion").MensajeTraducido;
                e.Row.Cells[1].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVMisEventos_Cliente").MensajeTraducido;
                e.Row.Cells[2].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVMisEventos_FechaDelEvento").MensajeTraducido;
                e.Row.Cells[3].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVMisEventos_CantDeAsist").MensajeTraducido;
                e.Row.Cells[4].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVMisEventos_Presupuesto").MensajeTraducido;
                e.Row.Cells[5].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVMisEventos_ImporteTotal").MensajeTraducido;
                e.Row.Cells[6].Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVMisEventos_Estado").MensajeTraducido;
            }
            //Filas (Botón Ver Detalle)
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Button button = (Button)e.Row.Cells[7].FindControl("btnVerDetalle");
                button.Text = traducciones.Find(item => item.Codigo == "MisEventosOrganizador_GVMisEventos_VerDetalle").MensajeTraducido;
            }
        }
    
    } 

}
