using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Drawing;
using System.Web.UI.WebControls;
using BE;
using BLL_NEGOCIO;
using System.Globalization;

namespace ANAVI
{
    public partial class DetalleEventoCliente1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MensajeCambioProveedor"] != null)
            {
                bool mensajeCambioProveedor = (bool)Session["MensajeCambioProveedor"];
                if (mensajeCambioProveedor)
                {
                    Session["MensajeCambioProveedor"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('Cambio realizado!', 'El evento fue modificado con el nuevo proveedor.', 'success');</script>");
                }
            }

            if (Session["MensajeCalificacionEfectuada"] != null)
            {
                bool mensajeEventoGenerado = (bool)Session["MensajeCalificacionEfectuada"];
                if (mensajeEventoGenerado)
                {
                    Session["MensajeCalificacionEfectuada"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('¡Calificación enviada!', 'El evento ha sido calificado.', 'success');</script>");
                }
            }

            if (Session["MensajeContratoCalificado"] != null)
            {
                bool mensajeEventoGenerado = (bool)Session["MensajeContratoCalificado"];
                if (mensajeEventoGenerado)
                {
                    Session["MensajeContratoCalificado"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('¡Calificación enviada!', 'El contrato ha sido calificado.', 'success');</script>");
                }
            }

            if (IsPostBack)
            {

            }
            else
            {
                CompletarCampos();
            }
        }

        protected void lbVolver_Click(object sender, EventArgs e)
        {
            Session["DetalleEventoClienteEvento"] = null;
            Response.Redirect("MisEventosCliente.aspx");
        }

        private void CompletarCampos()
        {
            Session["DetalleContratoIndiceContrato"] = 0;

            var cultureInfoAR = new System.Globalization.CultureInfo("es-AR");
            cultureInfoAR.NumberFormat.CurrencyDecimalDigits = 0;
            cultureInfoAR.NumberFormat.CurrencyDecimalSeparator = ",";
            cultureInfoAR.NumberFormat.CurrencyGroupSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfoAR;

            NumberFormatInfo formato = new CultureInfo("es-AR").NumberFormat;
            formato.CurrencyGroupSeparator = ".";
            formato.NumberDecimalSeparator = ",";
            formato.NumberDecimalDigits = 0;

            Evento evento = (Evento)Session["DetalleEventoClienteEvento"];

            //Panel Mensaje Calificar 
            bool mostrarPanelMensajeCalificar = true;
            if (evento.Estado == EstadoEvento.Finalizado)
            {
                mostrarPanelMensajeCalificar = true;
                btnCancelarEvento.Visible = false;
            }
            else if (evento.Estado == EstadoEvento.Cerrado)
            {
                mostrarPanelMensajeCalificar = false;
                pnlEventoEventoCerrado.Visible = true;
                ratingEvento.CurrentRating = (int)evento.Calificacion.Puntaje;
                btnCalificarEvento.Visible = false;
                btnAprobarEvento.Visible = false;
                btnCancelarEvento.Visible = false;
            }
            else
            {
                mostrarPanelMensajeCalificar = false;
            }
            pnlMensajeCalificar.Visible = mostrarPanelMensajeCalificar;

            //Fecha del Evento
            lblFechaDelEvento.Text = evento.FechaDelEvento.ToString("dd/MM/yyyy");

            //Estado
            lblEstado.Text = evento.Estado.ToString();

            //Cantidad De Asistentes
            lblCantidadDeAsistentes.Text = evento.CantidadDeAsistentes.ToString();

            //Presupuesto
            lblPresupuesto.Text = "$ " + evento.Presupuesto.ToString("N", formato);

            //Importe
            lblImporte.Text = "$ " + evento.ImporteTotal.ToString("N", formato);

            //DataBind contratos
            rptPanelContratos.DataSource = evento.ListaDeContratos;
            rptPanelContratos.DataBind();

            //Boton aprobar evento 
            bool mostrarBotonAprobarEvento = true;
            foreach (Contrato contrato in evento.ListaDeContratos)
            {
                if (contrato.Estado != EstadoContrato.Pendiente)
                {
                    mostrarBotonAprobarEvento = false;
                }
            }
            if (evento.Estado == EstadoEvento.Pendiente || evento.Estado == EstadoEvento.Cancelado)
            {
                mostrarBotonAprobarEvento = false;
            }
            btnAprobarEvento.Visible = mostrarBotonAprobarEvento;

            //Boton cancelar evento 
            bool mostrarBotonCancelarEvento = true;
            foreach (Contrato contrato in evento.ListaDeContratos)
            {
                if (contrato.Estado != EstadoContrato.Generado)
                {
                    mostrarBotonCancelarEvento = false;
                }
            }
            if (evento.Estado != EstadoEvento.Generado)
            {
                mostrarBotonCancelarEvento = false;
            }
            btnCancelarEvento.Visible = mostrarBotonCancelarEvento;

            //Boton calificar evento 
            bool mostrarBotonCalificarEvento = true;
            if (evento.Estado == EstadoEvento.Finalizado)
            {
                mostrarBotonCalificarEvento = true;
            }
            else
            {
                mostrarBotonCalificarEvento = false;
            }
            btnCalificarEvento.Visible = mostrarBotonCalificarEvento;

            //Label Confirmado
            if (evento.Estado == EstadoEvento.Pendiente)
            {
                pnlEventoConfirmado.Visible = true;
            }
            else
            {
                pnlEventoConfirmado.Visible = false;
            }

            //Comentarios
            CompletarComentarios();

        }

        protected void RepeaterPanelContratos_ItemDataBound(object sender, RepeaterItemEventArgs e)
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
                int indiceServicio = (int)Session["DetalleContratoIndiceContrato"];
                indiceServicio += 1;
                Session["DetalleContratoIndiceContrato"] = indiceServicio;
                Label lblNumeroServicio = (Label)e.Item.FindControl("lblNumeroServicio");
                lblNumeroServicio.Text = indiceServicio.ToString();
                lblNumeroServicio.CssClass = "numberCircleUnSelected";
                lblNumeroServicio.ForeColor = Color.FromArgb(54, 14, 173);

                //Actualiza Tipo de Servicio
                Label lblTipoDeServicio = (Label)e.Item.FindControl("lblTipoDeServicio");
                lblTipoDeServicio.Text = contrato.Servicio.DescripcionTipo();
                lblTipoDeServicio.ForeColor = Color.FromArgb(54, 14, 173);

                //Actualizar boton Aprobar
                Button btnAprobarContrato = (Button)e.Item.FindControl("btnAprobarContrato");
                Button btnCambiarProveedor = (Button)e.Item.FindControl("btnCambiarProveedor");

                //Imagen contrato aprobado
                Control imgDeAcuerdo = (Control)e.Item.FindControl("imgDeAcuerdo");

                //Label estado
                Panel pnlEventoRechazado = (Panel)e.Item.FindControl("pnlEventoRechazado");

                //Mensaje contrato confirmado
                Panel pnlEventoConfirmado = (Panel)e.Item.FindControl("pnlEventoConfirmado");

                //Mensaje contrato cerrado
                Panel pnlEventoContratoCerrado = (Panel)e.Item.FindControl("pnlEventoContratoCerrado");
                Label lblMensajeCerrado = (Label)e.Item.FindControl("lblMensajeCerrado");
                AjaxControlToolkit.Rating rating = (AjaxControlToolkit.Rating)e.Item.FindControl("rating");

                if (contrato.Estado == EstadoContrato.Aprobado)
                {
                    pnlEventoConfirmado.Visible = false;
                    imgDeAcuerdo.Visible = false;

                    btnCambiarProveedor.Visible = true;
                    btnAprobarContrato.Visible = true;
                }
                else if (contrato.Estado == EstadoContrato.Pendiente)
                {
                    lblNumeroServicio.CssClass = "numberCircleUnSelected";
                    lblNumeroServicio.ForeColor = Color.FromArgb(54, 14, 173);
                    pnlEventoConfirmado.Visible = true;
                    imgDeAcuerdo.Visible = true;
                    lblNumeroServicio.Visible = false;
                    lblTipoDeServicio.ForeColor = Color.FromArgb(76, 175, 80); //#4caf50;
                    btnAprobarContrato.Visible = false;
                    btnCambiarProveedor.Visible = false;
                }
                else if (contrato.Estado == EstadoContrato.Rechazado)
                {
                    lblNumeroServicio.CssClass = "numberCircleUnSelected";
                    lblNumeroServicio.ForeColor = Color.FromArgb(54, 14, 173);
                    pnlEventoConfirmado.Visible = false;
                    pnlEventoRechazado.Visible = true;
                    imgDeAcuerdo.Visible = false;
                    lblNumeroServicio.Visible = true;
                    lblTipoDeServicio.ForeColor = Color.FromArgb(76, 175, 80); //#4caf50;
                    btnAprobarContrato.Visible = false;
                    btnCambiarProveedor.Visible = true;                    
                }
                else if (contrato.Estado == EstadoContrato.Finalizado)
                {
                    lblNumeroServicio.CssClass = "numberCircleUnSelected";
                    lblNumeroServicio.ForeColor = Color.FromArgb(54, 14, 173);
                    pnlEventoConfirmado.Visible = false;
                    pnlEventoRechazado.Visible = false;
                    imgDeAcuerdo.Visible = false;
                    lblNumeroServicio.Visible = true;
                    lblTipoDeServicio.ForeColor = Color.FromArgb(54, 14, 173); //#4caf50;
                    btnAprobarContrato.Visible = false;
                    btnCambiarProveedor.Visible = false;
                }
                else if (contrato.Estado == EstadoContrato.Cerrado)
                {
                    lblNumeroServicio.CssClass = "numberCircleUnSelected";
                    lblNumeroServicio.ForeColor = Color.FromArgb(54, 14, 173);
                    pnlEventoConfirmado.Visible = false;
                    pnlEventoRechazado.Visible = false;
                    imgDeAcuerdo.Visible = false;
                    lblNumeroServicio.Visible = true;
                    lblTipoDeServicio.ForeColor = Color.FromArgb(54, 14, 173); //#4caf50;
                    btnAprobarContrato.Visible = false;
                    btnCambiarProveedor.Visible = false;
                    pnlEventoContratoCerrado.Visible = true;
                    rating.CurrentRating = (int)contrato.Calificacion.Puntaje;                   
                }
                else
                {
                    pnlEventoConfirmado.Visible = false;
                    imgDeAcuerdo.Visible = false;
                    btnAprobarContrato.Visible = false;
                }

                //Boton aprobar contrato
                bool mostratBotonAprobarContrato = false;
                if (contrato.Estado == EstadoContrato.Aprobado)
                {
                    mostratBotonAprobarContrato = true;
                }
                Panel pnlAprobarContrato = (Panel)e.Item.FindControl("pnlAprobarContrato");
                pnlAprobarContrato.Visible = mostratBotonAprobarContrato;

                //Boton calificar contrato
                bool mostratBotonCalificarContrato = false;
                if (contrato.Estado == EstadoContrato.Finalizado)
                {
                    mostratBotonCalificarContrato = true;
                }
                Button btnCalificarContrato = (Button)e.Item.FindControl("btnCalificarContrato");
                btnCalificarContrato.Visible = mostratBotonCalificarContrato;

                //Actualiza Nombre del Servicio
                Label lblNombreServicio = (Label)e.Item.FindControl("lblNombreServicio");
                lblNombreServicio.Text = String.Format("{0:n0}", servicio.Nombre);

                //Actualiza Precio del Servicio
                Label lblPrecioServicio = (Label)e.Item.FindControl("lblPrecioServicio");
                lblPrecioServicio.Text = "$" + String.Format("{0:n0}", contrato.Importe);

                //Actualiza Capacidad
                Label lblCapacidad = (Label)e.Item.FindControl("lblCapacidad");
                lblCapacidad.Text = String.Format("{0:n0}", servicio.CapacidadDeAsistentes);

            }

        }

        protected void CompletarComentarios()
        {
            Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
            txtComentario.Text = "";
            foreach (Comentario c in evento.Comentarios)
            {
                txtComentario.Text += c.Autor;
                txtComentario.Text += Environment.NewLine;
                txtComentario.Text += c.Fecha;
                txtComentario.Text += Environment.NewLine;
                txtComentario.Text += c.Detalle;
                txtComentario.Text += Environment.NewLine;
                txtComentario.Text += "**********************************************************************";
                txtComentario.Text += Environment.NewLine;
            }
        }

        protected void rptPanelContratos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName.Equals("btnAprobarContrato"))
            {
                Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
                foreach (Contrato contrato in evento.ListaDeContratos)
                {
                    if (contrato.ID == Convert.ToInt32(e.CommandArgument.ToString()))
                    {
                        Contrato contrato1 = contrato;
                        contrato.Estado = EstadoContrato.Pendiente;
                        Contrato_NEG contrato_NEG = new Contrato_NEG();
                        contrato_NEG.Modificar(ref contrato1);
                        CompletarCampos();
                        //Mensaje
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Contrato aprobado!','El contrato fue aprobado correctamente.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
                    }
                }
            };
            if (e.CommandName.Equals("btnCambiarProveedor"))
            {
                Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
                foreach (Contrato contratoForEach in evento.ListaDeContratos)
                {
                    if (contratoForEach.ID == Convert.ToInt32(e.CommandArgument.ToString()))
                    {
                        Contrato contratoCambiar = contratoForEach;

                        //Crear un contrato nuevo
                        Contrato contratoNuevo = new Contrato();
                        Servicio servicio = new Servicio();
                        servicio.Tipo = contratoCambiar.Servicio.Tipo;
                        servicio.PorcentajeDeReferencia = contratoCambiar.Servicio.PorcentajeDeReferencia;
                        contratoNuevo.Servicio = servicio;  
                        contratoNuevo.Anterior = contratoCambiar.Anterior;
                        contratoNuevo.Siguiente = contratoCambiar.Siguiente;
                        contratoNuevo.Evento = contratoCambiar.Evento;
                        contratoNuevo.Estado = EstadoContrato.Generado;
                        
                        //Remueve de la lista el contrato a cancelar y agrega el nuevo contrato
                        int indice = evento.ListaDeContratos.IndexOf(contratoCambiar);
                        evento.ListaDeContratos.Remove(contratoCambiar);
                        evento.ListaDeContratos.Insert(indice, contratoNuevo);

                        //Selecciono el contrato a cambiar como contrato actual
                        evento.ContratoActual = contratoNuevo;

                        //Guardar en variables el nuevo contrato y el contrato a eliminar
                        Session["DetalleEventoClienteContratoNuevo"] = contratoNuevo;
                        Session["DetalleEventoClienteContratoCancelar"] = contratoCambiar;
                        break;
                    }
                }
                Response.Redirect("CambiarProveedor.aspx");
            };
            if (e.CommandName.Equals("btnCalificarContrato"))
            {
                Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
                foreach (Contrato contrato in evento.ListaDeContratos)
                {
                    if (contrato.ID == Convert.ToInt32(e.CommandArgument.ToString()))
                    {
                        Contrato contratoActual = contrato;

                        //Selecciono el contrato a cambiar como contrato actual
                        evento.ContratoActual = contratoActual;

                        break;
                    }
                }
                Response.Redirect("CalificacionContrato.aspx");
            };
        }

        protected void btnAgregarComentarioNuevo_Click(object sender, EventArgs e)
        {
            if (IsValid)
            {
                Comentario comentario = new Comentario();
                Comentario_NEG comentario_NEG = new Comentario_NEG();
                Sesion sesion = (Sesion)Session["Sesion"];
                comentario.Autor = sesion.Usuario.Nombre + " " + sesion.Usuario.Apellido;
                comentario.ID_Autor = sesion.Usuario.ID;
                comentario.EsNuevo = true;
                comentario.Detalle = txtComentarioNuevo.Text;
                comentario.Fecha = DateTime.Now;
                Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
                evento.Comentarios.Add(comentario);
                comentario_NEG.Alta(ref comentario, ref evento);
                txtComentario.Text = "";
                txtComentarioNuevo.Text = "";
                CompletarComentarios();
            }
        }

        protected void btnAprobarEvento_Click(object sender, EventArgs e)
        {
            Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
            evento.Estado = EstadoEvento.Pendiente;
            Evento_NEG evento_NEG = new Evento_NEG();
            evento_NEG.ModificarEvento(ref evento);
            CompletarCampos();
            ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('¡Evento aprobado!', 'El evento fue aprobado con éxito.', 'success');</script>");
        }

        protected void btnCalificarEvento_Click(object sender, EventArgs e)
        {            
            Response.Redirect("CalificacionEvento.aspx");
        }

        protected void btnCancelarEvento_Click(object sender, EventArgs e)
        {
            Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
            evento.Estado = EstadoEvento.Cancelado;
            Evento_NEG evento_NEG = new Evento_NEG();
            foreach (Contrato contratoForEach in evento.ListaDeContratos)
            {
                contratoForEach.Estado = EstadoContrato.Cancelado;
            }
            evento_NEG.ModificarEvento(ref evento);
            Session["MensajeEventoCancelado"] = (bool)true;
            Response.Redirect("MisEventosCliente");

        }
    }
}