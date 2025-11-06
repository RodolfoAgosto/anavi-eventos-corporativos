using BE;
using BLL_NEGOCIO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ANAVI
{
    public partial class CambiarProveedor : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Session["DetalleEventoClienteContratoNuevo"] El contrato nuevo a seleccionar.;
            //Session["DetalleEventoClienteContratoCancelar"] = El contrato que se desea cambiar;

            if (IsPostBack)
            {

            }
            else
            {
                ActualizarBusqueda();
            }

        }

        protected void lbVolver_Click(object sender, EventArgs e)
        {
            //El contrato a Cancelar vuelve a estar incluido en el evento.
            Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
            Contrato contrato = (Contrato)Session["DetalleEventoClienteContratoCancelar"];
            int indice = evento.ListaDeContratos.IndexOf(evento.ContratoActual);
            evento.ListaDeContratos.Remove(evento.ContratoActual);
            evento.ListaDeContratos.Insert(indice, contrato);
            evento.ContratoActual = contrato;

            Session["DetalleEventoClienteContratoNuevo"] = null;
            Session["DetalleEventoClienteContratoCancelar"] = null;
            Response.Redirect("DetalleEventoCliente.aspx");
        }

        #region Panel Evento

        protected void RepeaterPanelEvento_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var cultureInfoAR = new System.Globalization.CultureInfo("es-AR");
            cultureInfoAR.NumberFormat.CurrencyDecimalDigits = 0;
            cultureInfoAR.NumberFormat.CurrencyDecimalSeparator = ",";
            cultureInfoAR.NumberFormat.CurrencyGroupSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfoAR;

            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                //Variables
                Contrato contrato = (Contrato)e.Item.DataItem;
                Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
                Control imgDeAcuerdo = e.Item.FindControl("imgDeAcuerdo");
                Label lblTipoDeServicio = (Label)e.Item.FindControl("lblTipoDeServicio");

                bool selectedService = false;
                bool currentService = false;
                bool unselectedService = false;

                //Actualiza Indice
                int indiceServicio = (int)Session["CambiarProveedorIndiceServicio"];
                indiceServicio += 1;
                Session["CambiarProveedorIndiceServicio"] = indiceServicio;
                Label lblNumeroServicio = (Label)e.Item.FindControl("lblNumeroServicio");
                lblNumeroServicio.Text = indiceServicio.ToString();

                //Actualiza estado del contrato (selectedService, currentService, unselectedService)
                if (contrato.Servicio.ID != 0) //selectedService
                {
                    selectedService = true;
                    currentService = false;
                    unselectedService = false;
                }
                else if (evento.ContratoActual.Servicio.Tipo == contrato.Servicio.Tipo) //currentService
                {
                    selectedService = false;
                    currentService = true;
                    unselectedService = false;
                }
                else //unselectedService
                {
                    selectedService = false;
                    currentService = false;
                    unselectedService = true;
                }

                //Actualiza Tipo de Servicio
                lblTipoDeServicio.Text = contrato.Servicio.DescripcionTipo();
                if (selectedService)
                {
                    imgDeAcuerdo.Visible = true;
                    lblNumeroServicio.Visible = false;
                    lblTipoDeServicio.ForeColor = Color.FromArgb(76, 175, 80); //#4caf50;
                }
                else if (currentService)
                {
                    imgDeAcuerdo.Visible = false;
                    lblNumeroServicio.Visible = true;
                    lblNumeroServicio.CssClass = "numberCircleCurrent";
                    lblNumeroServicio.ForeColor = Color.White;
                    lblTipoDeServicio.ForeColor = Color.FromArgb(54, 14, 173); // "#360EAD";
                }
                else if (unselectedService)
                {
                    imgDeAcuerdo.Visible = false;
                    lblNumeroServicio.Visible = true;
                    lblNumeroServicio.CssClass = "numberCircleUnSelected";
                    lblNumeroServicio.ForeColor = Color.FromArgb(54, 14, 173);
                    lblTipoDeServicio.ForeColor = Color.FromArgb(54, 14, 173); // "#360EAD";
                };

                //Actualiza descripcion de servicios
                Panel pnlSelected = (Panel)e.Item.FindControl("pnlSelected");
                Panel pnlUnselected = (Panel)e.Item.FindControl("pnlUnselected");
                //PanelSelected
                Label lblNombreServicio = (Label)e.Item.FindControl("lblNombreServicio");
                Label lblPrecioServicio = (Label)e.Item.FindControl("lblPrecioServicio");
                Label lblCapacidad = (Label)e.Item.FindControl("lblCapacidad");
                //Panel PanelUnselected
                Label lblPrecioMaximo = (Label)e.Item.FindControl("lblPrecioMaximo");
                Label lblPrecioMinimo = (Label)e.Item.FindControl("lblPrecioMinimo");

                if (selectedService)
                {
                    pnlSelected.Visible = true;
                    pnlUnselected.Visible = false;
                    lblNombreServicio.Text = contrato.Servicio.Nombre;
                    lblPrecioServicio.Text = "$" + String.Format("{0:n0}", contrato.Servicio.PrecioMinimo);
                    lblCapacidad.Text = String.Format("{0:n0}", contrato.Servicio.CapacidadDeAsistentes);
                }
                else if (currentService)
                {
                    pnlSelected.Visible = false;
                    pnlUnselected.Visible = true;
                    lblPrecioMinimo.Visible = true;
                    lblPrecioMaximo.Visible = true;
                    if (contrato.Servicio.PrecioMaximoRecomendado <= 0 | contrato.Servicio.PrecioMinimoRecomendado <= 0)
                    {
                        lblPrecioMaximo.Text = "Presupuesto excedido";
                        lblPrecioMinimo.Text = "";
                    }
                    else
                    {
                        lblPrecioMaximo.Text = "Máx. $" + String.Format("{0:n0}", contrato.Servicio.PrecioMaximoRecomendado);
                        lblPrecioMinimo.Text = "Mín. $" + String.Format("{0:n0}", contrato.Servicio.PrecioMinimoRecomendado);
                    }
                }
                else if (unselectedService)
                {
                    pnlSelected.Visible = false;
                    pnlUnselected.Visible = true;
                    lblPrecioMinimo.Visible = true;
                    lblPrecioMaximo.Visible = true;
                    lblPrecioMaximo.Text = "Máx. $" + String.Format("{0:n0}", contrato.Servicio.PrecioMaximoRecomendado);
                    lblPrecioMinimo.Text = "Mín. $" + String.Format("{0:n0}", contrato.Servicio.PrecioMinimoRecomendado);
                };
            }
        }
        
        #endregion

        protected void ActualizarBusqueda()
        {
            Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
            Sesion sesion = (Sesion)Session["Sesion"];
            evento.Cliente = sesion.Usuario;
            Evento_NEG evento_NEG = new Evento_NEG();
            List<Servicio> servicios = evento_NEG.EjecutarBusqueda(evento);
            Session["CambiarProveedorListaDeServicios"] = servicios;
            Session["CambiarProveedorIndiceServicio"] = 0;

            foreach (Contrato contrato in evento.ListaDeContratos)
            {
                if (contrato == evento.ContratoActual)
                {
                    contrato.Servicio.PendienteDeSeleccion = true;
                }
                else
                {
                    contrato.Servicio.PendienteDeSeleccion = false;
                }
            }

            evento_NEG.CalcularImportesSugeridos(ref evento);

            #region Paginacion

            _pgsource.DataSource = servicios;
            _pgsource.AllowPaging = true;
            // Number of items to be displayed in the Repeater
            _pgsource.PageSize = _pageSize;
            _pgsource.CurrentPageIndex = CurrentPage;
            // Keep the Total pages in View State
            ViewState["TotalPages"] = _pgsource.PageCount;
            // Enable First, Last, Previous, Next buttons
            liPrevious.Visible = !_pgsource.IsFirstPage;
            liPrevious.Disabled = _pgsource.IsFirstPage;
            liNext.Visible = !_pgsource.IsLastPage;
            liNext.Disabled = !_pgsource.IsLastPage;
            liFirst.Visible = !_pgsource.IsFirstPage;
            liFirst.Disabled = !_pgsource.IsFirstPage;
            liLast.Visible = !_pgsource.IsLastPage;
            liLast.Disabled = !_pgsource.IsLastPage;

            #endregion

            #region DataBind

            //DataBind service
            RepeaterServicios.DataSource = _pgsource;
            RepeaterServicios.DataBind();

            //DataBind Event Panel
            RepeaterPanelEvento.DataSource = evento.ListaDeContratos;
            RepeaterPanelEvento.DataBind();

            #endregion

            // Call the function to do paging
            HandlePaging();

        }

        #region Paginacion

        private void HandlePaging()
        {
            var dt = new DataTable();
            dt.Columns.Add("PageIndex"); //Start from 0
            dt.Columns.Add("PageText"); //Start from 1

            _firstIndex = CurrentPage - 5;
            if (CurrentPage > 5)
                _lastIndex = CurrentPage + 5;
            else
                _lastIndex = 10;

            // Check last page is greater than total page then reduced it to total no. of page is last index
            if (_lastIndex > Convert.ToInt32(ViewState["TotalPages"]))
            {
                _lastIndex = Convert.ToInt32(ViewState["TotalPages"]);
                _firstIndex = _lastIndex - 10;
            }

            if (_firstIndex < 0)
                _firstIndex = 0;

            // Now creating page number based on above first and last page index
            for (var i = _firstIndex; i < _lastIndex; i++)
            {
                var dr = dt.NewRow();
                dr[0] = i;
                dr[1] = i + 1;
                dt.Rows.Add(dr);
            }

            rPagination.DataSource = dt;
            rPagination.DataBind();
        }
        protected void lbFirst_Click(object sender, EventArgs e)
        {
            CurrentPage = 0;
            ActualizarBusqueda();
        }
        protected void lbLast_Click(object sender, EventArgs e)
        {
            CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
            ActualizarBusqueda();
        }
        protected void lbPrevious_Click(object sender, EventArgs e)
        {
            CurrentPage -= 1;
            ActualizarBusqueda();
        }
        protected void lbNext_Click(object sender, EventArgs e)
        {
            CurrentPage += 1;
            ActualizarBusqueda();
        }
        protected void rPagination_ItemCommand(Object Sender, RepeaterCommandEventArgs e)
        {
            if (!e.CommandName.Equals("newPage")) return;
            CurrentPage = Convert.ToInt32(e.CommandArgument.ToString());
            ActualizarBusqueda();
        }
        protected void rPagination_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
        {
            var lnkPage = (LinkButton)e.Item.FindControl("lbPaging");
            System.Web.UI.HtmlControls.HtmlGenericControl liPage = (System.Web.UI.HtmlControls.HtmlGenericControl)e.Item.FindControl("liPaging");

            if (lnkPage.CommandArgument == CurrentPage.ToString())
            {
                liPage.Attributes.Add("class", "page-item active");
            }
            else
            {
                liPage.Attributes.Add("class", "page-item");
            }

        }

        readonly PagedDataSource _pgsource = new PagedDataSource();
        int _firstIndex, _lastIndex;
        private int _pageSize = 5;
        private int CurrentPage
        {
            get
            {
                if (ViewState["CurrentPage"] == null)
                {
                    return 0;
                }
                return ((int)ViewState["CurrentPage"]);
            }
            set
            {
                ViewState["CurrentPage"] = value;
            }
        }

        #endregion

        #region RepeaterServicios

        protected void RepeaterServicios_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            var cultureInfoAR = new System.Globalization.CultureInfo("es-AR");
            cultureInfoAR.NumberFormat.CurrencyDecimalDigits = 0;
            cultureInfoAR.NumberFormat.CurrencyDecimalSeparator = ",";
            cultureInfoAR.NumberFormat.CurrencyGroupSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfoAR;

            if (e.Item.ItemType == ListItemType.Item ||
               e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Servicio servicio = (Servicio)e.Item.DataItem;
                List<Imagen> imagenes = servicio.ListaImagenes;
                Repeater RepeaterImagenServicios = (Repeater)e.Item.FindControl("RepeaterImagenServicios");
                RepeaterImagenServicios.DataSource = imagenes;
                RepeaterImagenServicios.DataBind();

                //Sugerido
                Label lblSugerido = (Label)e.Item.FindControl("lblSugerido");
                lblSugerido.Enabled = servicio.Sugerido;
                lblSugerido.Visible = servicio.Sugerido;

                //Precio Detalle
                Label lblPrecioDetalle = (Label)e.Item.FindControl("lblPrecioDetalle");
                lblPrecioDetalle.Text = String.Format("{0:n0}", servicio.PrecioMinimo);

                //Capacidad Detalle
                Label lblCapacidadDetalle = (Label)e.Item.FindControl("lblCapacidadDetalle");
                lblCapacidadDetalle.Text = String.Format("{0:n0}", servicio.CapacidadDeAsistentes);

            }
        }
        protected void RepeaterServicios_ItemCommand(Object Sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName.Equals("btnSeleccionar"))
            {
                List<Servicio> servicios = (List<Servicio>)Session["CambiarProveedorListaDeServicios"];
                foreach (Servicio servicioForEach in servicios)
                {
                    if (servicioForEach.ID == Convert.ToInt32(e.CommandArgument.ToString()))
                    {
                        Evento evento = (Evento)Session["DetalleEventoClienteEvento"];
                        Contrato_NEG contrato_NEG = new Contrato_NEG();

                        //Cancelacion del contrato anterior
                        Contrato contratoCancelar = (Contrato)Session["DetalleEventoClienteContratoCancelar"];
                        contratoCancelar.Estado = EstadoContrato.Cancelado;
                        contrato_NEG.Modificar(ref contratoCancelar);
                        Session["DetalleEventoClienteContratoCancelar"] = null;
                     
                        //Alta del nuevo contrato
                        Contrato contratoNuevo = evento.ContratoActual;
                        contratoNuevo.Servicio = servicioForEach;
                        switch (evento.Estado)
                        {
                            case EstadoEvento.Nuevo:
                                contratoNuevo.Estado = EstadoContrato.Nuevo;
                                break;
                            case EstadoEvento.Generado:
                                contratoNuevo.Estado = EstadoContrato.Generado;
                                break;
                            case EstadoEvento.EnCurso:
                                contratoNuevo.Estado = EstadoContrato.EnCurso;
                                break;
                            case EstadoEvento.Pendiente:
                                contratoNuevo.Estado = EstadoContrato.Pendiente;
                                break;
                            case EstadoEvento.Cancelado:
                                contratoNuevo.Estado = EstadoContrato.Cancelado;
                                break;
                            case EstadoEvento.Finalizado:
                                contratoNuevo.Estado = EstadoContrato.Pendiente;
                                break;
                            case EstadoEvento.Cerrado:
                                contratoNuevo.Estado = EstadoContrato.Pendiente;
                                break;
                            default:
                                break;
                        }
                        contratoNuevo.Evento = evento;
                        if (servicioForEach.Tipo == TipoDeServicio.Catering)
                        {
                            contratoNuevo.Importe = evento.CantidadDeAsistentes * servicioForEach.PrecioMinimo;
                        }
                        else
                        {
                            contratoNuevo.Importe = servicioForEach.PrecioMinimo;
                        }
                        contrato_NEG.Alta(ref contratoNuevo);
                        Session["DetalleEventoClienteContratoNuevo"] = null;
                        
                        //Actualiza el evento
                        Evento_NEG evento_NEG = new Evento_NEG();
                        evento_NEG.CalcularImporteTotal(ref evento);
                        evento_NEG.ModificarEvento(ref evento);

                        //Actualiza el mensaje
                        Session["MensajeCambioProveedor"] = (bool)true;

                        Response.Redirect("DetalleEventoCliente.aspx");
                    }
                }
            };
        }

        #endregion

        protected string GetActiveClass(int ItemIndex)
        {
            if (ItemIndex == 0)
            {
                return "active";
            }
            else
            {
                return "";
            }
        }

    }
}