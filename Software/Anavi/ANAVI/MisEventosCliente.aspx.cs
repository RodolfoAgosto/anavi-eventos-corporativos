using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_NEGOCIO;
using SEGURIDAD;

namespace ANAVI
{
    public partial class MisEventosCliente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (IsPostBack)
            {

            }
            else
            {  
                ActualizarBusqueda();
            }
            if (Session["MensajeEventoCancelado"] != null)
            {
                bool mensajeEventoCancelado = (bool)Session["MensajeEventoCancelado"];
                if (mensajeEventoCancelado)
                {
                    Session["MensajeEventoCancelado"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('¡Evento cancelado!', 'El evento fue cancelado con éxito.', 'success');</script>");
                }
            }

        }

        protected void ActualizarBusqueda()
        {
            Sesion sesion = (Sesion)Session["Sesion"];
            Usuario usuario = sesion.Usuario;
            Evento_NEG evento_NEG = new Evento_NEG();
            List<Evento> eventos = evento_NEG.Listar(ref usuario);
            if (eventos.Count == 0)
            {
                Session["MensajeSinEventos"] = (bool)true;
                Response.Redirect("PrincipalCliente.aspx");
            }
            Session["MisEventosClienteListaDeEventos"] = eventos;
            Session["MisEventosClienteIndiceEvento"] = 0;
                        
            #region Paginacion

            _pgsource.DataSource = eventos;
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
            rptEventos.DataSource = _pgsource;
            rptEventos.DataBind();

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
            {
                _firstIndex = 0;
            }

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
        protected void rPagination_ItemCommand(Object Sender, RepeaterCommandEventArgs e)
        {
            if (!e.CommandName.Equals("newPage")) return;
            CurrentPage = Convert.ToInt32(e.CommandArgument.ToString());
            ActualizarBusqueda();
        }
        protected void rPagination_ItemDataBound(Object Sender, RepeaterItemEventArgs e)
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

        protected void rptEventos_ItemDataBound(object sender, RepeaterItemEventArgs e)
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

            if (e.Item.ItemType == ListItemType.Item ||
               e.Item.ItemType == ListItemType.AlternatingItem)
            {
                Evento evento = (Evento)e.Item.DataItem;
                
                //Fecha del Evento
                Label lbFechaDelEvento = (Label)e.Item.FindControl("lblFechaDelEvento");
                lbFechaDelEvento.Text = evento.FechaDelEvento.ToString("dd/MM/yyyy");

                //Estado
                Label lbEstado = (Label)e.Item.FindControl("lblEstado");
                lbEstado.Text = evento.Estado.ToString();

                //Cantidad De Asistentes
                Label lbCantidadDeAsistentes = (Label)e.Item.FindControl("lblCantidadDeAsistentes");
                lbCantidadDeAsistentes.Text = evento.CantidadDeAsistentes.ToString();

                //Presupuesto
                Label lbPresupuesto = (Label)e.Item.FindControl("lblPresupuesto");
                lbPresupuesto.Text = "$ " + evento.Presupuesto.ToString("N", formato);

                //Importe
                Label lbImporte = (Label)e.Item.FindControl("lblImporte");
                lbImporte.Text = "$ " + evento.ImporteTotal.ToString("N", formato);

            }
        }
        protected void rptEventos_ItemCommand(Object Sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName.Equals("btnVerDetalle"))
            {
                List<Evento> eventos = (List<Evento>)Session["MisEventosClienteListaDeEventos"];

                foreach (Evento ev in eventos)
                {
                    if (ev.ID == Convert.ToInt32(e.CommandArgument.ToString()))
                    {
                        Session["DetalleEventoClienteEvento"] = (Evento)ev;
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