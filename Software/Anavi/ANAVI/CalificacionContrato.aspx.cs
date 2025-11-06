using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL_NEGOCIO;
using BE;

namespace ANAVI
{
    public partial class CalificacionContrato : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           txtComentarios.Attributes.Add("onkeyup", "countChars(this);");
           Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
           if(evento != null) 
           {
                lblNombreServicio.Text = evento.ContratoActual.Servicio.Nombre;
           }
           txtComentarios.Attributes["maxlength"] = "1500";
        }
       
        protected void lbVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect("DetalleEventoCliente.aspx");
        }

        protected void btnEnviar_Click(object sender, EventArgs e)
        {
            Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
            if (evento != null)
            {
                Calificacion calificacion = new Calificacion();
                calificacion.FechaDeCreacion = DateTime.Now;
                calificacion.Puntaje = (Calificacion.TipoPuntaje)rating.CurrentRating;
                calificacion.Comentario = txtComentarios.Text;
                evento.ContratoActual.Calificacion = calificacion;
                Contrato_NEG contrato_NEG = new Contrato_NEG();
                Contrato contrato = evento.ContratoActual;
                contrato_NEG.AltaCalificacion(ref contrato);
                Session["MensajeContratoCalificado"] = (bool)true;
                Response.Redirect("DetalleEventoCliente.aspx");
            }

        }
    }
}