using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_NEGOCIO;
using Image = System.Drawing.Image;

namespace ANAVI
{
    public partial class NuevoEvento : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) 
            {
            
            }
            else
            {
                Evento evento = (Evento)Session["PrincipalClienteEvento"];
                if(evento.ContratoActual != evento.ListaDeContratos.Last())
                {
                    evento.ContratoActual = evento.ListaDeContratos.First();
                }
                ActualizarBusqueda();
            }
        }

        #region Panel Evento

        protected void rptPanelEvento_ItemDataBound(object sender, RepeaterItemEventArgs e)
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
                Evento evento = (Evento)Session["PrincipalClienteEvento"];
                Control imgDeAcuerdo = e.Item.FindControl("imgDeAcuerdo");
                Label lblTipoDeServicio = (Label)e.Item.FindControl("lblTipoDeServicio");

                bool selectedService = false;
                bool currentService = false;

                //Actualiza Indice
                int indiceServicio = (int)Session["NuevoEventoIndiceServicio"];
                indiceServicio += 1;
                Session["NuevoEventoIndiceServicio"] = indiceServicio;
                Label lblNumeroServicio = (Label)e.Item.FindControl("lblNumeroServicio");
                lblNumeroServicio.Text = indiceServicio.ToString();

                bool unselectedService;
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
                    lblPrecioMaximo.Text = "Máx. $" + String.Format("{0:n0}", contrato.Servicio.PrecioMaximoRecomendado);
                    lblPrecioMinimo.Text = "Mín. $" + String.Format("{0:n0}", contrato.Servicio.PrecioMinimoRecomendado);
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
        protected void rptPanelEvento_ItemCommand(Object Sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName.Equals("btnCambiar"))
            {
                Evento evento = (Evento)Session["PrincipalClienteEvento"];
                List<Contrato> contratos = evento.ListaDeContratos;
                string tipoDeServicio = (string)e.CommandArgument;
                foreach (Contrato c in contratos)
                {
                    if (c.Servicio.Tipo.ToString() == tipoDeServicio)
                    {
                        evento.ContratoActual = c;
                        Servicio servicio = new Servicio();
                        servicio.Tipo = c.Servicio.Tipo;
                        servicio.PorcentajeDeReferencia = c.Servicio.PorcentajeDeReferencia;
                        servicio.PrecioMaximoRecomendado = c.Servicio.PrecioMaximoRecomendado;
                        servicio.PrecioMinimoRecomendado = c.Servicio.PrecioMinimoRecomendado;
                        evento.ContratoActual.Servicio = servicio;
                        ActualizarBusqueda();
                    }
                }
            };
        }

        #endregion
                
        protected void ActualizarBusqueda()
        {
            Evento evento = (Evento)Session["PrincipalClienteEvento"];
            Sesion sesion = (Sesion)Session["Sesion"];
            evento.Cliente = sesion.Usuario;
            Evento_NEG evento_NEG = new Evento_NEG();
            List<Servicio> servicios = evento_NEG.EjecutarBusqueda(evento);
            Session["NuevoEventoListaDeServicios"]= servicios;
            Session["NuevoEventoIndiceServicio"] = 0;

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
            rptServicios.DataSource = _pgsource;
            rptServicios.DataBind();

            //DataBind Event Panel
            rptPanelEvento.DataSource = evento.ListaDeContratos;
            rptPanelEvento.DataBind();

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
            { 
            _lastIndex = CurrentPage + 5;
            }
            else 
            { 
            _lastIndex = 10;
            }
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

            rptPagination.DataSource = dt;
            rptPagination.DataBind();
        }
        protected void lbtnFirst_Click(object sender, EventArgs e)
        {
            CurrentPage = 0;
            ActualizarBusqueda();
        }
        protected void lbtnLast_Click(object sender, EventArgs e)
        {
            CurrentPage = (Convert.ToInt32(ViewState["TotalPages"]) - 1);
            ActualizarBusqueda();
        }
        protected void lbtnPrevious_Click(object sender, EventArgs e)
        {
            CurrentPage -= 1;
            ActualizarBusqueda();
        }
        protected void lbtnNext_Click(object sender, EventArgs e)
        {
            CurrentPage += 1;
            ActualizarBusqueda();
        }
        protected void rptPagination_ItemCommand(Object Sender, RepeaterCommandEventArgs e)
        {
            if (!e.CommandName.Equals("newPage")) return;
            CurrentPage = Convert.ToInt32(e.CommandArgument.ToString());
            ActualizarBusqueda();
        }
        protected void rptPagination_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
        {
            var lnkPage = (LinkButton)e.Item.FindControl("lbtnPaging");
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

        protected void rptServicios_ItemDataBound(object sender, RepeaterItemEventArgs e)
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
                //Imagenes
                List<Imagen> imagenes = servicio.ListaImagenes;
                Repeater RepeaterImagenServicios = (Repeater)e.Item.FindControl("rptImagenServicios");
                RepeaterImagenServicios.DataSource = imagenes;
                RepeaterImagenServicios.DataBind();

                //Calificacion
                AjaxControlToolkit.Rating rating = (AjaxControlToolkit.Rating)e.Item.FindControl("rating");
                rating.CurrentRating = (int)servicio.PromedioPuntaje;

                //Sugerido
                Label labelSugerido = (Label)e.Item.FindControl("lbSugerido");
                labelSugerido.Enabled = servicio.Sugerido;
                labelSugerido.Visible = servicio.Sugerido;

                //Precio Detalle
                Label lbPrecioDetalle = (Label)e.Item.FindControl("lbPrecioDetalle");
                lbPrecioDetalle.Text = String.Format("{0:n0}", servicio.PrecioMinimo);

                //Capacidad Detalle
                Label lbCapacidadDetalle = (Label)e.Item.FindControl("lbCapacidadDetalle");
                lbCapacidadDetalle.Text = String.Format("{0:n0}", servicio.CapacidadDeAsistentes);

            }
        }

        protected void rptServicios_ItemCommand(Object Sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName.Equals("btnSeleccionar"))
            {
                List<Servicio> servicios = (List<Servicio>)Session["NuevoEventoListaDeServicios"];
                foreach (Servicio s in servicios)
                {
                    if (s.ID == Convert.ToInt32(e.CommandArgument.ToString()))
                    {
                        s.PendienteDeSeleccion = false;
                        Evento evento = (Evento)Session["PrincipalClienteEvento"];
                        evento.ContratoActual.Servicio = s;
                        evento.ContratoActual = evento.ContratoActual.Siguiente;

                        if (evento.ContratoActual == null)
                        {
                            Response.Redirect("ConfirmarEvento.aspx");
                        }
                        else
                        {
                            while (evento.ContratoActual.Servicio.ID != 0)
                            {
                                evento.ContratoActual = evento.ContratoActual.Siguiente;
                            }
                            ViewState["CurrentPage"] = null;
                            ActualizarBusqueda();
                        }
                    }
                }
            }
            else if (e.CommandName.Equals("btnTituloServicio"))
            {
                List<Servicio> servicios = (List<Servicio>)Session["NuevoEventoListaDeServicios"];
                foreach (Servicio s in servicios)
                {
                    if (s.ID == Convert.ToInt32(e.CommandArgument.ToString()))
                    {
                        Session["NuevoEventoServicioSeleccionado"] = s;
                        CompletarPanelDetalleServicioSeleccionado();
                    }
                }
            };
        }

        #endregion

        protected void CompletarPanelDetalleServicioSeleccionado() 
        {
            var cultureInfoAR = new System.Globalization.CultureInfo("es-AR");
            cultureInfoAR.NumberFormat.CurrencyDecimalDigits = 0;
            cultureInfoAR.NumberFormat.CurrencyDecimalSeparator = ",";
            cultureInfoAR.NumberFormat.CurrencyGroupSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfoAR;

            pnlServicios.Visible = false;
            pnlDetalleServicioSeleccionado.Visible = true;
            Servicio servicioSeleccionado = (Servicio)Session["NuevoEventoServicioSeleccionado"];
            //Imagenes
            List<Imagen> imagenes = servicioSeleccionado.ListaImagenes;
            rptImagenServiciosPanelDetalleServicioSeleccionado.DataSource = imagenes;
            rptImagenServiciosPanelDetalleServicioSeleccionado.DataBind();
            //Nombre del Servicio
            lblNombreServicio.Text = servicioSeleccionado.Nombre;
            //Precio
            lblPrecioDetalle.Text = String.Format("{0:n0}", servicioSeleccionado.PrecioMinimo);
            //Capacidad
            lblCapacidadDetalle.Text = String.Format("{0:n0}", servicioSeleccionado.CapacidadDeAsistentes);

            //Descripcion
            lblDescripcionServicio.Text = servicioSeleccionado.Descripcion;

            //Reputacion
            CompletarReputacion(ref servicioSeleccionado);
        }

        protected void CompletarReputacion(ref Servicio servicio) 
        {
            var cultureInfoAR = new System.Globalization.CultureInfo("en-US");
            cultureInfoAR.NumberFormat.CurrencyDecimalDigits = 0;
            cultureInfoAR.NumberFormat.CurrencyDecimalSeparator = ",";
            cultureInfoAR.NumberFormat.CurrencyGroupSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = cultureInfoAR;

            //Puntaje Promedio
            lblPuntajePromedio.Text = String.Format("{0:0.0}", servicio.PromedioPuntaje);
            //Rating
            double promedioPuntaje = Math.Round(servicio.PromedioPuntaje);
            rating.CurrentRating = (int)Math.Round(promedioPuntaje);
            //Leyenda total opiniones
            Calificacion_NEG calificacion_NEG = new Calificacion_NEG();
            calificacion_NEG.AgregarCalificaciones(ref servicio);
            lblPromedio.Text = "Promedio entre " + servicio.ListaCalificaciones.Count + " opiniones";

            double totalCalificaciones = (double)servicio.ListaCalificaciones.Count;
            double total5Estrellas = 0;
            double total4Estrellas = 0;
            double total3Estrellas = 0;
            double total2Estrellas = 0;
            double total1Estrella = 0;
            foreach (Calificacion calificacion in servicio.ListaCalificaciones)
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

            int porcetaje5Estrellas = 0;
            int porcetaje4Estrellas = 0;
            int porcetaje3Estrellas = 0;
            int porcetaje2Estrellas = 0;
            int porcetaje1Estrella = 0;

            if (totalCalificaciones > 0)
            {
                porcetaje5Estrellas = (int)((total5Estrellas / totalCalificaciones) * 100);
                porcetaje4Estrellas = (int)((total4Estrellas / totalCalificaciones) * 100);
                porcetaje3Estrellas = (int)((total3Estrellas / totalCalificaciones) * 100);
                porcetaje2Estrellas = (int)((total2Estrellas / totalCalificaciones) * 100);
                porcetaje1Estrella = (int)((total1Estrella / totalCalificaciones) * 100);
            }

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
            foreach (Calificacion calificacion1 in servicio.ListaCalificaciones)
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
            if (servicio.ListaCalificaciones.Count == 0)
            {
                pnlSinOpiniones.Visible = true;
                pnlListadoOpiniones.Visible = false;
            }
            else
            {
                pnlSinOpiniones.Visible = false;
                pnlListadoOpiniones.Visible = true;
                rptTodas.DataSource = servicio.ListaCalificaciones;
                rptTodas.DataBind();
            }

            //Solapa positivas
            if (calificacionesPositivas.Count == 0)
            {
                pnlListadoCalificacionesPositivas.Visible = false;
                pnlSinCalificacionesPositivas.Visible = true;
            }
            else
            {
                pnlListadoCalificacionesPositivas.Visible = true;
                pnlSinCalificacionesPositivas.Visible = false;
                rptPositivas.DataSource = calificacionesPositivas;
                rptPositivas.DataBind();
            }

            //Solapa negativas
            if (calificacionesNegativas.Count == 0)
            {
                pnlListadoCalificacionesNegativas.Visible = false;
                pnlSinCalificacionesNegativas.Visible = true;
            }
            else
            {
                pnlListadoCalificacionesNegativas.Visible = true;
                pnlSinCalificacionesNegativas.Visible = false;
                rptNegativas.DataSource = calificacionesNegativas;
                rptNegativas.DataBind();
            }

        }

        protected void rptTodas_ItemDataBound(object sender, RepeaterItemEventArgs e)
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

        protected void rptNegativas_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Calificacion calificacion = (Calificacion)e.Item.DataItem;

                //Calificacion
                AjaxControlToolkit.Rating rating = (AjaxControlToolkit.Rating)e.Item.FindControl("rating");
                rating.CurrentRating = (int)calificacion.Puntaje;

                //descripcionPuntaje
                Label lbDescripcionPuntaje = (Label)e.Item.FindControl("lbDescripcionPuntaje");
                lbDescripcionPuntaje.Text = calificacion.Puntaje.ToString();

                //Comentarios
                Label lbComentarios = (Label)e.Item.FindControl("lbComentarios");
                lbComentarios.Text = calificacion.Comentario;

            }
        }

        protected void rptPositivas_ItemDataBound(object sender, RepeaterItemEventArgs e)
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

        protected void btnVolverAlListado_Click(object sender, EventArgs e)
        {
            Session["NuevoEventoServicioSeleccionado"] = null;
            pnlServicios.Visible = true;
            pnlDetalleServicioSeleccionado.Visible = false;
            ActualizarBusqueda();
        }

        protected void btnSeleccionar_Click(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = null;
            List<Servicio> servicios = (List<Servicio>)Session["NuevoEventoListaDeServicios"];
            foreach (Servicio s in servicios)
            {
                Servicio servicioSeleccionado = (Servicio)Session["NuevoEventoServicioSeleccionado"];
                if (s.ID == servicioSeleccionado.ID)
                {
                    Evento evento = (Evento)Session["PrincipalClienteEvento"];
                    evento.ContratoActual.Servicio = s;
                    evento.ContratoActual = evento.ContratoActual.Siguiente;

                    if (evento.ContratoActual == null)
                    {
                        Response.Redirect("ConfirmarEvento.aspx");
                    }
                    else
                    {
                        while (evento.ContratoActual.Servicio.ID != 0)
                        {
                            evento.ContratoActual = evento.ContratoActual.Siguiente;
                        }
                        ViewState["CurrentPage"] = null;
                        pnlServicios.Visible = true;
                        pnlDetalleServicioSeleccionado.Visible = false;
                        Session["NuevoEventoServicioSeleccionado"] = null;
                        ActualizarBusqueda();
                        break;
                    }
                }
            }

        }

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