using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_NEGOCIO;

namespace ANAVI
{
    public partial class MiReputacionOrganizador1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var cultureInfoAR = new System.Globalization.CultureInfo("en-US");
            cultureInfoAR.NumberFormat.CurrencyDecimalDigits = 0;
            cultureInfoAR.NumberFormat.CurrencyDecimalSeparator = ",";
            cultureInfoAR.NumberFormat.CurrencyGroupSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfoAR;

            Sesion sesion = (Sesion)Session["Sesion"];
            Usuario usuario = sesion.Usuario;
            //Puntaje Promedio
            lblPuntajePromedio.Text = String.Format("{0:0.0}", usuario.PromedioPuntaje);
            //Rating
            double promedioPuntaje = Math.Round(usuario.PromedioPuntaje);
            rating.CurrentRating = (int)Math.Round(promedioPuntaje);
            //Leyenda total opiniones
            Calificacion_NEG calificacion_NEG = new Calificacion_NEG();
            calificacion_NEG.AgregarCalificaciones(ref usuario);
            lblPromedio.Text= "Promedio entre " + usuario.ListaCalificacion.Count +  " opiniones";

            double totalCalificaciones = (double)usuario.ListaCalificacion.Count;
            double total5Estrellas = 0;
            double total4Estrellas = 0;
            double total3Estrellas = 0;
            double total2Estrellas = 0;
            double total1Estrella = 0;
            foreach (Calificacion calificacion in usuario.ListaCalificacion)
            {
                switch (calificacion.Puntaje)
                {
                    case Calificacion.TipoPuntaje.Malo:
                        total1Estrella += 1;
                        break;
                    case Calificacion.TipoPuntaje.Regular:
                        total2Estrellas += 1;
                        break;
                    case Calificacion.TipoPuntaje.Bueno:
                        total3Estrellas += 1;
                        break;
                    case Calificacion.TipoPuntaje.MuyBueno:
                        total4Estrellas += 1;
                        break;
                    case Calificacion.TipoPuntaje.Excelente:
                        total5Estrellas += 1;
                        break;
                    default:
                        break;
                }

            }
            int porcetaje5Estrellas = (int)((total5Estrellas / totalCalificaciones) * 100);
            int porcetaje4Estrellas = (int)((total4Estrellas / totalCalificaciones) * 100);
            int porcetaje3Estrellas = (int)((total3Estrellas / totalCalificaciones) * 100);
            int porcetaje2Estrellas = (int)((total2Estrellas / totalCalificaciones) * 100);
            int porcetaje1Estrella = (int)((total1Estrella / totalCalificaciones) * 100);

            barra5Estrellas.Attributes["style"] = "width: " + porcetaje5Estrellas.ToString() + "%;";
            barra4Estrellas.Attributes["style"] = "width: " + porcetaje4Estrellas.ToString() + "%;";
            barra3Estrellas.Attributes["style"] = "width: " + porcetaje3Estrellas.ToString() + "%;";
            barra2Estrellas.Attributes["style"] = "width: " + porcetaje2Estrellas.ToString() + "%;";
            barra1Estrella.Attributes["style"] = "width: " + porcetaje1Estrella.ToString() + "%;";

            lblTotal5Estrellas.Text = total5Estrellas.ToString();
            lblTotal4Estrellas.Text = total4Estrellas.ToString();
            lblTotal3Estrellas.Text = total3Estrellas.ToString();
            lblTotal2Estrellas.Text = total2Estrellas.ToString();
            lblTotal1Estrella.Text = total1Estrella.ToString();
                        
            //Solapa opiniones Positivas y Negativas
            List<Calificacion> calificacionesPositivas = new List<Calificacion>();
            List<Calificacion> calificacionesNegativas = new List<Calificacion>();
            foreach (Calificacion calificacion1 in usuario.ListaCalificacion)
            {
                switch (calificacion1.Puntaje)
                {
                    case Calificacion.TipoPuntaje.Malo:
                        calificacionesNegativas.Add(calificacion1);
                        break;
                    case Calificacion.TipoPuntaje.Regular:
                        calificacionesNegativas.Add(calificacion1);
                        break;
                    case Calificacion.TipoPuntaje.Bueno:
                        calificacionesPositivas.Add(calificacion1);
                        break;
                    case Calificacion.TipoPuntaje.MuyBueno:
                        calificacionesPositivas.Add(calificacion1);
                        break;
                    case Calificacion.TipoPuntaje.Excelente:
                        calificacionesPositivas.Add(calificacion1);
                        break;
                    default:
                        break;
                }
            }

            //Solapa todas
            if (usuario.ListaCalificacion.Count == 0)
            {
                panelTodas.Visible = true;
            }
            else
            {
                panelTodas.Visible = false;
                RepeaterTodas.DataSource = usuario.ListaCalificacion;
                RepeaterTodas.DataBind();
            }

            //Solapa positivas
            if (calificacionesPositivas.Count == 0)
            {
                panelPositivas.Visible = true;
            }
            else
            {
                panelPositivas.Visible = false;
                RepeaterPositivas.DataSource = calificacionesPositivas;
                RepeaterPositivas.DataBind();
            }

            //Solapa negativas
            if (calificacionesNegativas.Count == 0)
            {
                panelNegativas.Visible = true;
            }
            else
            {
                panelNegativas.Visible = false;
                RepeaterNegativas.DataSource = calificacionesNegativas;
                RepeaterNegativas.DataBind();
            }

        }

        protected void RepeaterTodas_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Calificacion calificacion = (Calificacion)e.Item.DataItem;
         
                //Calificacion
                AjaxControlToolkit.Rating rating = (AjaxControlToolkit.Rating)e.Item.FindControl("rating");
                rating.CurrentRating = (int)calificacion.Puntaje;

                //descripcionPuntaje
                Label lbDescripcionPuntaje = (Label)e.Item.FindControl("lblDescripcionPuntaje");
                lbDescripcionPuntaje.Text = calificacion.Puntaje.ToString();

                //Comentarios
                Label lbComentarios = (Label)e.Item.FindControl("lblComentarios");
                lbComentarios.Text = calificacion.Comentario;

            }
        }

        protected void RepeaterNegativas_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Calificacion calificacion = (Calificacion)e.Item.DataItem;

                //Calificacion
                AjaxControlToolkit.Rating rating = (AjaxControlToolkit.Rating)e.Item.FindControl("rating");
                rating.CurrentRating = (int)calificacion.Puntaje;

                //descripcionPuntaje
                Label lbDescripcionPuntaje = (Label)e.Item.FindControl("lblDescripcionPuntaje");
                lbDescripcionPuntaje.Text = calificacion.Puntaje.ToString();

                //Comentarios
                Label lbComentarios = (Label)e.Item.FindControl("lblComentarios");
                lbComentarios.Text = calificacion.Comentario;

            }
        }

        protected void RepeaterPositivas_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Calificacion calificacion = (Calificacion)e.Item.DataItem;

                //Calificacion
                AjaxControlToolkit.Rating rating = (AjaxControlToolkit.Rating)e.Item.FindControl("rating");
                rating.CurrentRating = (int)calificacion.Puntaje;

                //descripcionPuntaje
                Label lblDescripcionPuntaje = (Label)e.Item.FindControl("lblDescripcionPuntaje");
                lblDescripcionPuntaje.Text = calificacion.Puntaje.ToString();

                //Comentarios
                Label lblComentarios = (Label)e.Item.FindControl("lblComentarios");
                lblComentarios.Text = calificacion.Comentario;

            }
        }

    }
}