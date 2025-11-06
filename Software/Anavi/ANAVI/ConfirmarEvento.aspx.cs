using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Threading;
using BE;
using BLL_NEGOCIO;
using BLL_TECNICA;
using System.Globalization;
using System.Drawing;

namespace ANAVI
{
    public partial class ConfirmarEvento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            RefrescarPagina();
        }

        protected void RefrescarPagina()
        {
            Evento evento = (Evento)Session["PrincipalClienteEvento"];
            _ = new Evento_NEG();
            Session["NuevoEventoIndiceServicio"] = 0;

            NumberFormatInfo formato = new CultureInfo("es-AR").NumberFormat;
            formato.CurrencyGroupSeparator = ".";
            formato.NumberDecimalSeparator = ",";
            formato.NumberDecimalDigits = 0;

            string cultureName = "es-AR";
            Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureName);

            //Requisitos del cliente            
            if (evento != null)
            {
                lblFechaEvento.Text = evento.FechaDelEvento.ToString("dddd, dd MMMM yyyy");
                lblCantidadAsistentes.Text = evento.CantidadDeAsistentes.ToString("N", formato) + " invitados";
                lblPresupuesto.Text = "$ " + evento.Presupuesto.ToString("N", formato);
            }

            //Contratos
            #region DataBind

            //DataBind service
            rptPanelServicios.DataSource = evento.ListaDeContratos;
            rptPanelServicios.DataBind();

            #endregion

            //Total evento
            double totalEvento = 0;
            foreach (Contrato c in evento.ListaDeContratos)
            {
                totalEvento += c.Servicio.PrecioMinimo;
            }
            lbImporteTotal.Text += totalEvento.ToString("N", formato);
           
        }
                            
        protected void RepeaterPanelServicios_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var cultureInfoAR = new System.Globalization.CultureInfo("es-AR");
            cultureInfoAR.NumberFormat.CurrencyDecimalDigits = 0;
            cultureInfoAR.NumberFormat.CurrencyDecimalSeparator = ",";
            cultureInfoAR.NumberFormat.CurrencyGroupSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfoAR;

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Contrato contrato = (Contrato)e.Item.DataItem;
                Servicio servicio = contrato.Servicio;

                //Actualiza Número de Servicio
                int indiceServicio = (int)Session["NuevoEventoIndiceServicio"];
                indiceServicio += 1;
                Session["NuevoEventoIndiceServicio"] = indiceServicio;
                Label lblNumeroServicio = (Label)e.Item.FindControl("lblNumeroServicio");
                lblNumeroServicio.Text = indiceServicio.ToString();
                lblNumeroServicio.CssClass = "numberCircleUnSelected";
                lblNumeroServicio.ForeColor = Color.FromArgb(54, 14, 173);

                //Actualiza Tipo de Servicio
                Label lblTipoDeServicio = (Label)e.Item.FindControl("lblTipoDeServicio");
                lblTipoDeServicio.Text = contrato.Servicio.DescripcionTipo();
                lblTipoDeServicio.ForeColor = Color.FromArgb(54, 14, 173);

                //Actualiza Nombre del Servicio
                Label lblNombreServicio = (Label)e.Item.FindControl("lblNombreServicio");
                lblNombreServicio.Text = String.Format("{0:n0}", servicio.Nombre);

                //Actualiza Precio del Servicio
                Label lblPrecioServicio = (Label)e.Item.FindControl("lblPrecioServicio");
                lblPrecioServicio.Text = "$" + String.Format("{0:n0}", servicio.PrecioMinimo);

                //Actualiza Capacidad
                Label lblCapacidad = (Label)e.Item.FindControl("lblCapacidad");
                lblCapacidad.Text = String.Format("{0:n0}", servicio.CapacidadDeAsistentes);

            }
        }
        
        protected void GenerarEvento(object sender, EventArgs e)
        {
            Evento evento = (Evento)Session["PrincipalClienteEvento"];
            Evento_NEG evento_NEG = new Evento_NEG();
            bool respuesta = false;

            //Comentario
            Comentario comentario = new Comentario();
            Sesion sesion = (Sesion)Session["Sesion"];
            comentario.ID_Autor = sesion.Usuario.ID; 
            comentario.Autor = evento.Cliente.Nombre + " " + evento.Cliente.Apellido;
            comentario.Detalle = txtComentarios.Text;
            comentario.Fecha = DateTime.Now;
            comentario.EsNuevo = true;
            evento.Comentarios.Add(comentario);

            respuesta = evento_NEG.GenerarEvento(evento);
            if (respuesta)
            {
                Session["MensajeEventoGenerado"] = true;
                Response.Redirect("~/PrincipalCliente.aspx");
            }
            else
            { 
                ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('Uops! Algo salió mal.', 'Vuelva a intentarlo mas tarde.', 'error')</script>");
            };
        }

        protected void lblVolver_Click(object sender, EventArgs e)
        {
            Evento evento = (Evento)Session["PrincipalClienteEvento"];
            evento.ContratoActual = evento.ListaDeContratos.Last();
            evento.ContratoActual.Servicio.ID = 0;
            evento.ContratoActual.Servicio.Usuario = null;
            Response.Redirect("NuevoEvento.aspx");
        }
    }
}