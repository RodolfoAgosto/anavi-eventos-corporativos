using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL_NEGOCIO;
using BE;
using System.Globalization;

namespace ANAVI
{
    public partial class MisContratosProveedor : System.Web.UI.Page
    {
        List<Contrato> contratos;
                
        Contrato_NEG contrato_NEG = new Contrato_NEG();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {

            }
            else
            {
                gvMisContratos.SelectedIndex = 0;
                ActualizarGridViewMisContratos();
                gvMisContratos_SelectedIndexChanged(null, null);
                CompletarDetalle();
            }
            Sesion sesion = (Sesion)Session["sesion"];
            Usuario usuario = sesion.Usuario;
            if (usuario.Nombre != "" && usuario.Apellido != "")
            {
                PrincipalProveedor principalProveedorMaestra = (PrincipalProveedor)Page.Master;
                Button btnUsuario;
                btnUsuario = (Button)principalProveedorMaestra.FindControl("btnUsuario");
                btnUsuario.Text = usuario.Nombre + " " + usuario.Apellido;
            }
        }

        protected void ActualizarGridViewMisContratos()
        {
            if (!(contratos is null))
            {
                contratos.Clear();
            }
            gvMisContratos.DataSource = null;
            Sesion sesion = (Sesion)Session["Sesion"];
            Usuario usuario = sesion.Usuario;
            contratos = contrato_NEG.ListarPorProveedor(ref usuario);
            Session["ContratosPorProveedor"] = contratos;
            if (contratos == null  || contratos.Count ==0)
            {
                Session["MensajeSinContratos"] = true;
                Response.Redirect("MiCuentaProveedor");
            }
            gvMisContratos.DataSource = contratos;
            gvMisContratos.ShowHeaderWhenEmpty = true;
            gvMisContratos.DataBind();
        }
         
        protected void gvMisContratos_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvMisContratos, "Select$" + e.Row.RowIndex);

                if (e.Row.Cells[7].Text == "$ 0,00")
                {
                    e.Row.Cells[7].Text = "No definido";
                }
                
                Label lbNombre = (Label)e.Row.Cells[3].FindControl("FirstNameLabel");
                Label lbApellido = (Label)e.Row.Cells[3].FindControl("LastNameLabel");

                if (lbNombre.Text == "")
                {
                    lbNombre.Text = "No asignado";
                    lbApellido.Text = "";
                }
            }

        }

        protected void gvMisContratos_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvMisContratos.AlternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            gvMisContratos.RowStyle.BackColor = System.Drawing.Color.FromArgb(245, 243, 240);
            contratos = (List<Contrato>)Session["ContratosPorProveedor"];
            gvMisContratos.DataSource = contratos;
            gvMisContratos.ShowHeaderWhenEmpty = true;
            gvMisContratos.DataBind();

            int idContratoSeleccionado = Convert.ToInt32(gvMisContratos.SelectedDataKey.Value);
            foreach (Contrato contrato in contratos)
            {
                if (contrato.ID == idContratoSeleccionado)
                {
                    gvMisContratos.SelectedRow.BackColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    gvMisContratos.SelectedRow.BorderColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    gvMisContratos.SelectedRow.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
                    gvMisContratos.SelectedRow.BorderStyle = BorderStyle.None;
                    gvMisContratos.SelectedRow.Font.Bold = false;

                    Contrato contratoSeleccionado = contrato;
                    Session["ContratoSeleccionado"] = contratoSeleccionado;
                    break;
                }
            }
            CompletarDetalle();
        }

        protected void CompletarDetalle() 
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

            Contrato contratoSeleccionado = (Contrato)Session["ContratoSeleccionado"];
            switch (contratoSeleccionado.Estado)
            {
                case EstadoContrato.Nuevo:
                    lblEstado.CssClass = "badge badge-pill badge-warning";
                    break;
                case EstadoContrato.Generado:
                    lblEstado.CssClass = "badge badge-pill badge-warning";
                    break;
                case EstadoContrato.EnCurso:
                    lblEstado.CssClass = "badge badge-pill badge-success";
                    break;
                case EstadoContrato.Aprobado:
                    lblEstado.CssClass = "badge badge-pill badge-success";
                    break;
                case EstadoContrato.Pendiente:
                    lblEstado.CssClass = "badge badge-pill badge-success";
                    break;
                case EstadoContrato.Cancelado:
                    lblEstado.CssClass = "badge badge-pill badge-secondary";
                    break;
                case EstadoContrato.Finalizado:
                    lblEstado.CssClass = "badge badge-pill badge-secondary";
                    break;
                case EstadoContrato.Cerrado:
                    lblEstado.CssClass = "badge badge-pill badge-secondary";
                    break;
                default:
                    break;
            }
            lblEstado.Text = contratoSeleccionado.Estado.ToString();
            if(contratoSeleccionado.Evento.Organizador is null)
            {
                lblContactoContenido.Text = "Pendiente de asignación";
                lblTelefonoContenido.Text = "Pendiente de asignación";
                lblMailContenido.Text = "Pendiente de asignación";
            }
            else
            {
                lblContactoContenido.Text = contratoSeleccionado.Evento.Organizador.Nombre + " " + contratoSeleccionado.Evento.Organizador.Apellido;
                lblTelefonoContenido.Text = contratoSeleccionado.Evento.Organizador.Telefono;
                lblMailContenido.Text = contratoSeleccionado.Evento.Organizador.Email;
            }
            lblContenidoFechaDeCreacion.Text = contratoSeleccionado.Evento.FechaDeCreacion.ToString("dd/MM/yyyy");
            lblContenidoFechaDelEvento.Text = contratoSeleccionado.Evento.FechaDelEvento.ToString("dd/MM/yyyy");
            lblContenidoCantidadDeAsistentes.Text = String.Format("{0:n0}", contratoSeleccionado.Evento.CantidadDeAsistentes);
            lblContenidoServicio.Text = contratoSeleccionado.Servicio.Nombre;
            lblContenidoImporteTotal.Text = "$ " + contratoSeleccionado.Importe.ToString("N", formato);
            if (contratoSeleccionado.Estado == EstadoContrato.EnCurso)
            {
                btnAprobarContrato.Visible = true;
                btnModificarPrecio.Visible = true;
                btnCancelarContrato.Visible = true;
            }
            else if (contratoSeleccionado.Estado == EstadoContrato.Rechazado)
            {
                btnAprobarContrato.Visible = false;
                btnModificarPrecio.Visible = false;
                btnCancelarContrato.Visible = false;
                lblEstado.CssClass = "badge badge-pill badge-danger";
            }
            else if (contratoSeleccionado.Estado == EstadoContrato.Cancelado)
            {
                btnAprobarContrato.Visible = false;
                btnModificarPrecio.Visible = false;
                btnCancelarContrato.Visible = false;
            }
            else if (contratoSeleccionado.Estado == EstadoContrato.Pendiente)
            {
                btnAprobarContrato.Visible = false;
                btnModificarPrecio.Visible = false;
                btnCancelarContrato.Visible = false;
            }
            else
            {
                btnAprobarContrato.Visible = false;
                btnModificarPrecio.Visible = false;
            }

            CompletarComentarios();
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
                comentario.Detalle = tbComentarioNuevoContrato.Text;
                comentario.Fecha = DateTime.Now;
                Contrato contratoSeleccionado = (Contrato)Session["ContratoSeleccionado"];
                contratoSeleccionado.Comentarios.Add(comentario);
                comentario_NEG.Alta(ref comentario, ref contratoSeleccionado);
                CompletarComentarios();
                tbComentarioNuevoContrato.Text = "";
            }
        }

        protected void CompletarComentarios()
        {
            Contrato contrato = (Contrato)Session["ContratoSeleccionado"];
            tbComentariosContrato.Text = "";
            if (contrato.Comentarios != null)
            {
                foreach (Comentario c in contrato.Comentarios)
                {
                    tbComentariosContrato.Text += c.Autor;
                    tbComentariosContrato.Text += Environment.NewLine;
                    tbComentariosContrato.Text += c.Fecha;
                    tbComentariosContrato.Text += Environment.NewLine;
                    tbComentariosContrato.Text += c.Detalle;
                    tbComentariosContrato.Text += Environment.NewLine;
                    tbComentariosContrato.Text += "**********************************************************************";
                    tbComentariosContrato.Text += Environment.NewLine;
                }
            }
        }

        protected void btnHiddenCancel_Click(object sender, EventArgs e)
        {
            PanelImporteSoloLectura.Visible = true;
            btnModificarPrecio.Visible = true;
            PanelImporteEditando.Visible = false;
            PanelImporteEditandoBotones.Visible = false;
            tbImporte.Text = "";
        }

        protected void btnHiddenConfirm_Click(object sender, EventArgs e)
        {
            Contrato contratoSeleccionado = (Contrato)Session["ContratoSeleccionado"];
            contratoSeleccionado.Importe = Convert.ToInt32(tbImporte.Text);
            Contrato_NEG contrato_NEG = new Contrato_NEG();
            contrato_NEG.Modificar(ref contratoSeleccionado);
            PanelImporteSoloLectura.Visible = true;
            btnModificarPrecio.Visible = true;
            PanelImporteEditando.Visible = false;
            PanelImporteEditandoBotones.Visible = false;
            lblContenidoImporteTotal.Text ="$ " + contratoSeleccionado.Importe.ToString();
            tbImporte.Text = "";
        }

        protected void btnModificarPrecio_Click(object sender, EventArgs e)
        {
            PanelImporteSoloLectura.Visible = false;
            btnModificarPrecio.Visible = false;
            PanelImporteEditando.Visible = true;
            PanelImporteEditandoBotones.Visible = true;
            tbImporte.Text = "";
        }

        protected void btnAprobarContrato_Click(object sender, EventArgs e)
        {
            Contrato contratoSeleccionado = (Contrato)Session["ContratoSeleccionado"];
            contratoSeleccionado.Estado = EstadoContrato.Aprobado;
            Contrato_NEG contrato_NEG = new Contrato_NEG();
            contrato_NEG.Modificar(ref contratoSeleccionado);
            Evento_NEG evento_NEG = new Evento_NEG();
            Evento evento = contratoSeleccionado.Evento;
            evento_NEG.ModificarEvento(ref evento);
            gvMisContratos.SelectedIndex = 0;
            ActualizarGridViewMisContratos();
            gvMisContratos_SelectedIndexChanged(null, null);
            CompletarDetalle();
            ScriptManager.RegisterClientScriptBlock(UpdatePanel1, this.GetType(), "script", "swal('Contrato aprobado!', 'El contrato fue aprobado correctamente.', 'success');", true);

        }

        protected void btnCancelarContrato_Click(object sender, EventArgs e)
        {
            Contrato contratoSeleccionado = (Contrato)Session["ContratoSeleccionado"];
            contratoSeleccionado.Estado = EstadoContrato.Rechazado;
            Contrato_NEG contrato_NEG = new Contrato_NEG();
            contrato_NEG.Modificar(ref contratoSeleccionado);
            gvMisContratos.SelectedIndex = 0;
            ActualizarGridViewMisContratos();
            gvMisContratos_SelectedIndexChanged(null, null);
            CompletarDetalle();
            ScriptManager.RegisterClientScriptBlock(UpdatePanel1, this.GetType(), "script", "swal('¡Contrato rechazado!', 'El contrato fue rechazado correctamente.', 'success');", true);

        }

    }

}