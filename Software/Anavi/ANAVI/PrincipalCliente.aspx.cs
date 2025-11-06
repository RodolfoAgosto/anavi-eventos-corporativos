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
    public partial class PrincipalCliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["MensajeEventoGenerado"] != null)
            {
                bool mensajeEventoGenerado = (bool)Session["MensajeEventoGenerado"];
                if (mensajeEventoGenerado)
                {
                    Session["MensajeEventoGenerado"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('El evento ha sido generado con éxito!', 'El evento ha sido creado.', 'success');</script>");
                }
            }

            if (Session["MensajePasswordModificada"] != null)
            {
                bool mensajePasswordModificada = (bool)Session["MensajePasswordModificada"];
                if (mensajePasswordModificada)
                {
                    Session["MensajePasswordModificada"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('Contraseña modificada!', 'La contraseña ha sido actualizada.', 'success');</script>");
                }
            }

            if (Session["MensajeSinEventos"] != null)
            {
                bool mensajeSinEventos = (bool)Session["MensajeSinEventos"];
                if (mensajeSinEventos)
                {
                    Session["MensajeSinEventos"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('Todavia no generaste ningún evento!', 'Seleccioná tus requisitos y presioná en buscar.', 'error');</script>");
                }
            }

            if (IsPostBack)
            {

            }
            else
            {
                tbFechaEvento.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd"); ;
                tbFechaEvento.Text = DateTime.Today.ToString("yyyy-MM-dd");
                tbPresupuesto.Text = "600000";
                tbCantidadAsistentes.Text = "300";
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            Evento evento = new Evento();

            evento.FechaDeCreacion = DateTime.Now;
            if(tbFechaEvento.Text != "")
            {
                evento.FechaDelEvento = Convert.ToDateTime(tbFechaEvento.Text);
            }
            if(tbCantidadAsistentes.Text != "")
            {
                evento.CantidadDeAsistentes = Convert.ToInt32(tbCantidadAsistentes.Text);
            }
            if(tbPresupuesto.Text != "")
            {
                evento.Presupuesto = Convert.ToDouble(tbPresupuesto.Text);
            }
            Sesion sesion = (Sesion)Session["Sesion"];
            evento.Cliente = sesion.Usuario;
            evento.ListaDeContratos = new List<Contrato>();

            if (cbSistemaSonido.Checked)
            {
                Contrato nuevoContrato = new Contrato();
                nuevoContrato.Evento = evento;
                nuevoContrato.Servicio = new Servicio();
                nuevoContrato.Servicio.Tipo = TipoDeServicio.SistemaDeSonido;
                Servicio_NEG servicio_NEG = new Servicio_NEG();
                Servicio servicio = nuevoContrato.Servicio;
                servicio_NEG.ConsultaPorcentajeDeReferencia(ref servicio);
                evento.ContratoActual = nuevoContrato;
                evento.ListaDeContratos.Add(nuevoContrato);
            }
            if (cbTraslados.Checked)
            {
                Contrato nuevoContrato = new Contrato();
                nuevoContrato.Evento = evento;
                nuevoContrato.Servicio = new Servicio();
                nuevoContrato.Servicio.Tipo = TipoDeServicio.Traslados;
                Servicio_NEG servicio_NEG = new Servicio_NEG();
                Servicio servicio = nuevoContrato.Servicio;
                servicio_NEG.ConsultaPorcentajeDeReferencia(ref servicio);
                if (evento.ListaDeContratos.Count > 0)
                {
                    evento.ListaDeContratos.Last().Siguiente = nuevoContrato;
                    nuevoContrato.Anterior = evento.ListaDeContratos.Last();
                }
                else
                {
                    evento.ContratoActual = nuevoContrato;
                }
                evento.ListaDeContratos.Add(nuevoContrato);
            }
            if (cbDeco.Checked)
            {
                Contrato nuevoContrato = new Contrato();
                nuevoContrato.Evento = evento;
                nuevoContrato.Servicio = new Servicio();
                nuevoContrato.Servicio.Tipo = TipoDeServicio.Deco;
                Servicio_NEG servicio_NEG = new Servicio_NEG();
                Servicio servicio = nuevoContrato.Servicio;
                servicio_NEG.ConsultaPorcentajeDeReferencia(ref servicio);
                if (evento.ListaDeContratos.Count > 0)
                {
                    evento.ListaDeContratos.Last().Siguiente = nuevoContrato;
                    nuevoContrato.Anterior = evento.ListaDeContratos.Last();
                }
                else
                {
                    evento.ContratoActual = nuevoContrato;
                }
                evento.ListaDeContratos.Add(nuevoContrato);

            }
            if (cbFotografiaVideo.Checked)
            {
                Contrato nuevoContrato = new Contrato();
                nuevoContrato.Evento = evento; 
                nuevoContrato.Servicio = new Servicio();
                nuevoContrato.Servicio.Tipo = TipoDeServicio.FotografiaVideo;
                Servicio_NEG servicio_NEG = new Servicio_NEG();
                Servicio servicio = nuevoContrato.Servicio;
                servicio_NEG.ConsultaPorcentajeDeReferencia(ref servicio);
                if (evento.ListaDeContratos.Count > 0)
                {
                    evento.ListaDeContratos.Last().Siguiente = nuevoContrato;
                    nuevoContrato.Anterior = evento.ListaDeContratos.Last();
                }
                else
                {
                    evento.ContratoActual = nuevoContrato;
                }
                evento.ListaDeContratos.Add(nuevoContrato);

            }
            if (cbAnimacion.Checked)
            {
                Contrato nuevoContrato = new Contrato();
                nuevoContrato.Evento = evento;
                nuevoContrato.Servicio = new Servicio();
                nuevoContrato.Servicio.Tipo = TipoDeServicio.Animacion;
                Servicio_NEG servicio_NEG = new Servicio_NEG();
                Servicio servicio = nuevoContrato.Servicio;
                servicio_NEG.ConsultaPorcentajeDeReferencia(ref servicio);
                if (evento.ListaDeContratos.Count > 0)
                {
                    evento.ListaDeContratos.Last().Siguiente = nuevoContrato;
                    nuevoContrato.Anterior = evento.ListaDeContratos.Last();
                }
                else
                {
                    evento.ContratoActual = nuevoContrato;
                }
                evento.ListaDeContratos.Add(nuevoContrato);

            }
            if (cbEspacio.Checked)
            {
                Contrato nuevoContrato = new Contrato();
                nuevoContrato.Evento = evento;
                nuevoContrato.Servicio = new Servicio();
                nuevoContrato.Servicio.Tipo = TipoDeServicio.Espacio;
                Servicio_NEG servicio_NEG = new Servicio_NEG();
                Servicio servicio = nuevoContrato.Servicio;
                servicio_NEG.ConsultaPorcentajeDeReferencia(ref servicio);
                if (evento.ListaDeContratos.Count > 0)
                {
                    evento.ListaDeContratos.Last().Siguiente = nuevoContrato;
                    nuevoContrato.Anterior = evento.ListaDeContratos.Last();
                }
                else
                {
                    evento.ContratoActual = nuevoContrato;
                }
                evento.ListaDeContratos.Add(nuevoContrato);
            }
            if (cbCatering.Checked)
            {
                Contrato nuevoContrato = new Contrato();
                nuevoContrato.Evento = evento;
                nuevoContrato.Servicio = new Servicio();
                nuevoContrato.Servicio.Tipo = TipoDeServicio.Catering;
                Servicio_NEG servicio_NEG = new Servicio_NEG();
                Servicio servicio = nuevoContrato.Servicio;
                servicio_NEG.ConsultaPorcentajeDeReferencia(ref servicio);
                if (evento.ListaDeContratos.Count > 0)
                {
                    evento.ListaDeContratos.Last().Siguiente = nuevoContrato;
                    nuevoContrato.Anterior = evento.ListaDeContratos.Last();
                }
                else
                {
                    evento.ContratoActual = nuevoContrato;
                }
                evento.ListaDeContratos.Add(nuevoContrato);
            }
            evento.DistanciaMaxima = Convert.ToInt32(tbDistancia.Text);

            evento.Estado = EstadoEvento.Nuevo;
            Session["PrincipalClienteEvento"]= evento;
 
            Response.Redirect("~/NuevoEvento.aspx");        
        }
    
    }
}