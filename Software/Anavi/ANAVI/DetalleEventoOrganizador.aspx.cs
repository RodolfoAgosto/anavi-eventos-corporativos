using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_NEGOCIO;

namespace ANAVI
{
    public partial class DetalleEventoOrganizador : System.Web.UI.Page
    {
        Evento eventoSeleccionado;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {

            }
            else
            {
                eventoSeleccionado = (Evento)Session["eventoSeleccionadoOrganizador"];
                if (eventoSeleccionado.ContratoActual != eventoSeleccionado.ListaDeContratos.Last())
                {
                    eventoSeleccionado.ContratoActual = eventoSeleccionado.ListaDeContratos.First();
                }
                CompletarCampos();
            }
        }

        protected void lbVolver_Click(object sender, EventArgs e)
        {
            Session["DetalleEventoClienteEvento"] = null;
            Response.Redirect("MisEventosOrganizador.aspx");
        }

        public void CompletarCampos()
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

            eventoSeleccionado = (Evento)Session["eventoSeleccionadoOrganizador"];

            //Boton finalizar
            if (eventoSeleccionado.FechaDelEvento < DateTime.Now && eventoSeleccionado.Estado != EstadoEvento.Cancelado && eventoSeleccionado.Estado != EstadoEvento.Cerrado && eventoSeleccionado.Estado != EstadoEvento.Finalizado && eventoSeleccionado.Estado != EstadoEvento.EnCurso && eventoSeleccionado.Estado != EstadoEvento.Generado)
            {
                pnlFinalizarEvento.Visible = true;
            }
            else
            {
                pnlFinalizarEvento.Visible = false;
            }

            //Cliente
            string nombreCliente = eventoSeleccionado.Cliente.Nombre + " " + eventoSeleccionado.Cliente.Apellido;
            lblContenidoCliente.Text = nombreCliente;

            //Teléfono
            lblContenidoTelefono.Text = eventoSeleccionado.Cliente.Telefono;

            //Mail
            lblContenidoMail.Text = eventoSeleccionado.Cliente.Email;

            //FechaDeCreacion
            lblContenidoFechaDeCreacion.Text = eventoSeleccionado.FechaDeCreacion.ToString("dd/MM/yyyy");

            //FechaDelEvento
            lblContenidoFechaDelEvento.Text = eventoSeleccionado.FechaDelEvento.ToString("dd/MM/yyyy");

            //Asistentes
            lblContenidoCantidadDeAsistentes.Text = Convert.ToString(eventoSeleccionado.CantidadDeAsistentes);

            //Presupuesto
            lblContenidoPresupuesto.Text = "$ " + eventoSeleccionado.Presupuesto.ToString("N", formato);

            //ImporteTotal
            lblContenidoImporteTotal.Text = "$ " + eventoSeleccionado.ImporteTotal.ToString("N", formato);

            //Estado
            lblContenidoEstado.Text = Convert.ToString(eventoSeleccionado.Estado);

            //DataBind contratos
            rptPanelContratos.DataSource = eventoSeleccionado.ListaDeContratos;
            rptPanelContratos.DataBind();

            CompletarComentariosEvento();
            ActualizarDetalleContrato();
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
                Label lblTipoDeServicio = (Label)e.Item.FindControl("lblTipoDeServicio");

                bool currentService = false;
                bool unselectedService = false;

                //Actualiza Indice
                int indiceServicio = (int)Session["DetalleContratoIndiceContrato"];
                indiceServicio += 1;
                Session["DetalleContratoIndiceContrato"] = indiceServicio;
                Label lbNumeroServicio = (Label)e.Item.FindControl("lblNumeroServicio");
                Button btnDetalleContrato = (Button)e.Item.FindControl("btnDetalleContrato");
                lbNumeroServicio.Text = indiceServicio.ToString();

                //Actualiza estado del contrato (currentService, unselectedService)
                if (eventoSeleccionado.ContratoActual.Servicio.Tipo == contrato.Servicio.Tipo) //currentService
                {
                    currentService = true;
                    unselectedService = false;
                    ActualizarDetalleContrato();
                }
                else //unselectedService
                {
                    currentService = false;
                    unselectedService = true;
                }

                //Actualiza Tipo de Servicio
                lblTipoDeServicio.Text = contrato.Servicio.DescripcionTipo();
                if (currentService)
                {
                    btnDetalleContrato.Visible = false;
                    lbNumeroServicio.Visible = true;
                    lbNumeroServicio.CssClass = "numberCircleCurrent";
                    lbNumeroServicio.ForeColor = Color.White;
                    lblTipoDeServicio.ForeColor = Color.FromArgb(54, 14, 173); // "#360EAD";
                }
                else if (unselectedService)
                {
                    btnDetalleContrato.Visible = true;
                    lbNumeroServicio.Visible = true;
                    lbNumeroServicio.CssClass = "numberCircleUnSelected";
                    lbNumeroServicio.ForeColor = Color.FromArgb(54, 14, 173);
                    lblTipoDeServicio.ForeColor = Color.FromArgb(54, 14, 173); // "#360EAD";
                };

                //Actualizar Estado del Servicio
                Label lbEstado = (Label)e.Item.FindControl("lblEstado");
                switch (contrato.Estado)
                {
                    case EstadoContrato.Nuevo:
                        lbEstado.CssClass = "badge badge-pill badge-warning";
                        break;
                    case EstadoContrato.Generado:
                        lbEstado.CssClass = "badge badge-pill badge-warning";
                        break;
                    case EstadoContrato.EnCurso:
                        lbEstado.CssClass = "badge badge-pill badge-success";
                        break;
                    case EstadoContrato.Aprobado:
                        lbEstado.CssClass = "badge badge-pill badge-success";
                        break;
                    case EstadoContrato.Pendiente:
                        lbEstado.CssClass = "badge badge-pill badge-success";
                        break;
                    case EstadoContrato.Cancelado:
                        lbEstado.CssClass = "badge badge-pill badge-secondary";
                        break;
                    case EstadoContrato.Finalizado:
                        lbEstado.CssClass = "badge badge-pill badge-secondary";
                        break;
                    case EstadoContrato.Rechazado:
                        lbEstado.CssClass = "badge badge-pill badge-danger";
                        break;
                    case EstadoContrato.Cerrado:
                        lbEstado.CssClass = "badge badge-pill badge-secondary";
                        break;
                    default:
                        break;
                }
                lbEstado.Text = contrato.Estado.ToString();

                //Actualiza Nombre del Servicio
                Label lbNombreServicio = (Label)e.Item.FindControl("lblNombreServicio");
                lbNombreServicio.Text = String.Format("{0:n0}", servicio.Nombre);

                //Actualiza Precio del Servicio
                Label lbPrecioServicio = (Label)e.Item.FindControl("lblPrecioServicio");
                lbPrecioServicio.Text = "$" + String.Format("{0:n0}", servicio.PrecioMinimo);

                //Actualiza Capacidad
                Label lbCapacidad = (Label)e.Item.FindControl("lblCapacidad");
                lbCapacidad.Text = String.Format("{0:n0}", servicio.CapacidadDeAsistentes);

            }

        }

        protected void RepeaterPanelContratos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName.Equals("btnDetalleContrato"))
            {
                eventoSeleccionado = (Evento)Session["eventoSeleccionadoOrganizador"];
                List<Contrato> contratos = eventoSeleccionado.ListaDeContratos;
                string tipoDeServicio = (string)e.CommandArgument;
                foreach (Contrato c in contratos)
                {
                    Contrato contrato1 = c;
                    if (c.Servicio.Tipo.ToString() == tipoDeServicio)
                    {
                        eventoSeleccionado.ContratoActual = contrato1;
                    }
                }

                Session["DetalleContratoIndiceContrato"] = 0;
                rptPanelContratos.DataSource = eventoSeleccionado.ListaDeContratos;
                rptPanelContratos.DataBind();
                ActualizarDetalleContrato();
            };
        }

        protected void ActualizarDetalleContrato()
        {
            var cultureInfoAR = new System.Globalization.CultureInfo("es-AR");
            cultureInfoAR.NumberFormat.CurrencyDecimalDigits = 0;
            cultureInfoAR.NumberFormat.CurrencyDecimalSeparator = ",";
            cultureInfoAR.NumberFormat.CurrencyGroupSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfoAR;

            NumberFormatInfo formato = new CultureInfo("es-AR").NumberFormat;
            formato.CurrencyGroupSeparator = ".";
            formato.NumberDecimalSeparator = ",";
            formato.NumberDecimalDigits = 0;

            Evento evento = (Evento)Session["eventoSeleccionadoOrganizador"];
            Contrato contrato = evento.ContratoActual;

            lblRazonSocial.Text = contrato.Servicio.Usuario.RazonSocial;
            lblDomicilio.Text = contrato.Servicio.Usuario.Domicilio;

            lblNombreContenido.Text = contrato.Servicio.Usuario.Nombre;
            lblApellidoContenido.Text = contrato.Servicio.Usuario.Apellido;
            lblTelefonoContenido.Text = contrato.Servicio.Usuario.Telefono;
            lblMailContenido.Text = contrato.Servicio.Usuario.Email;


            lblPrecioMinimoContenido.Text = "$ " + contrato.Servicio.PrecioMinimo.ToString("N", formato);
            lblAsistentesContenido.Text = String.Format("{0:n0}", contrato.Servicio.CapacidadDeAsistentes);
            lblPrecioFinalContenido.Text = "$ " + contrato.Importe.ToString("N", formato);

            CompletarComentariosContrato();
        }

        protected void CompletarComentariosContrato()
        {
            txtComentariosContrato.Text = "";
            Evento evento = (Evento)Session["eventoSeleccionadoOrganizador"];
            Contrato contrato = evento.ContratoActual;
            foreach (Comentario comentario in contrato.Comentarios)
            {
                txtComentariosContrato.Text += comentario.Autor;
                txtComentariosContrato.Text += Environment.NewLine;
                txtComentariosContrato.Text += comentario.Fecha;
                txtComentariosContrato.Text += Environment.NewLine;
                txtComentariosContrato.Text += comentario.Detalle;
                txtComentariosContrato.Text += Environment.NewLine;
                txtComentariosContrato.Text += "**********************************************************************";
                txtComentariosContrato.Text += Environment.NewLine;
            }
        }

        protected void CompletarComentariosEvento()
        {
            Evento evento = (Evento)Session["eventoSeleccionadoOrganizador"];
            txtComentariosEvento.Text = "";
            foreach (Comentario comentario in evento.Comentarios)
            {
                txtComentariosEvento.Text += comentario.Autor;
                txtComentariosEvento.Text += Environment.NewLine;
                txtComentariosEvento.Text += comentario.Fecha;
                txtComentariosEvento.Text += Environment.NewLine;
                txtComentariosEvento.Text += comentario.Detalle;
                txtComentariosEvento.Text += Environment.NewLine;
                txtComentariosEvento.Text += "**********************************************************************";
                txtComentariosEvento.Text += Environment.NewLine;
            }
        }

        protected void btnAgregarComentarioNuevoContrato_Click(object sender, EventArgs e)
        {
            if (IsValid)
            {
                Comentario comentario = new Comentario();
                Comentario_NEG comentario_NEG = new Comentario_NEG();
                Sesion sesion = (Sesion)Session["Sesion"];
                comentario.Autor = sesion.Usuario.Nombre + " " + sesion.Usuario.Apellido;
                comentario.ID_Autor = sesion.Usuario.ID;
                comentario.EsNuevo = true;
                comentario.Detalle = txtComentarioNuevoContrato.Text;
                comentario.Fecha = DateTime.Now;
                eventoSeleccionado = (Evento)Session["eventoSeleccionadoOrganizador"];
                Contrato contratoSeleccionado = eventoSeleccionado.ContratoActual;
                contratoSeleccionado.Comentarios.Add(comentario);
                comentario_NEG.Alta(ref comentario, ref contratoSeleccionado);
                txtComentarioNuevoContrato.Text = "";
                txtComentariosContrato.Text = "";
                CompletarComentariosContrato();
            }
        }

        protected void btnAgregarComentarioNuevoEvento_Click(object sender, EventArgs e)
        {
            if (IsValid)
            {
                Comentario comentario = new Comentario();
                Comentario_NEG comentario_NEG = new Comentario_NEG();
                Sesion sesion = (Sesion)Session["Sesion"];
                comentario.Autor = sesion.Usuario.Nombre + " " + sesion.Usuario.Apellido;
                comentario.ID_Autor = sesion.Usuario.ID;
                comentario.EsNuevo = true;
                comentario.Detalle = txtComentarioNuevoEvento.Text;
                comentario.Fecha = DateTime.Now;
                Evento eventoSeleccionado = (Evento)Session["eventoSeleccionadoOrganizador"];
                eventoSeleccionado.Comentarios.Add(comentario);
                comentario_NEG.Alta(ref comentario, ref eventoSeleccionado);
                txtComentariosEvento.Text = "";
                txtComentarioNuevoEvento.Text = "";
                CompletarComentariosEvento();
            }
        }

        protected void btnFinalizar_Click(object sender, EventArgs e)
        {
            Evento eventoSeleccionado = (Evento)Session["eventoSeleccionadoOrganizador"];
            eventoSeleccionado.Estado = EstadoEvento.Finalizado;
            foreach (Contrato contrato in eventoSeleccionado.ListaDeContratos)
            {
                contrato.Estado = EstadoContrato.Finalizado;
            }
            Evento_NEG evento_NEG = new Evento_NEG();
            evento_NEG.ModificarEvento(ref eventoSeleccionado);
            CompletarCampos();
            ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('¡Evento Finalizado!', 'El evento fue finalizado correctamente.', 'success');</script>");
        }

    }
}