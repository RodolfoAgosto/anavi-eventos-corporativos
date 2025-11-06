using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL_NEGOCIO;
using BE;
using Image = System.Drawing.Image;

namespace ANAVI
{
    public partial class Servicios : System.Web.UI.Page
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {

            }
            else
            {
                CompletarServicios();
                ChangeContextReadOnly();
            }
            inputGroupFile04.Attributes.Add("onclick", "document.getElementById('" + fuImagenes.ClientID + "').click();return false;");
        }

        protected void CompletarServicios()
        {
            //Busca en la base de datos los servicios asociados al usuario actual
            //y los asigna a una variables de sesión.
            Sesion sesion = (Sesion)Session["Sesion"];
            Servicio_NEG servicio_NEG = new Servicio_NEG();
            Session["ServiciosServicioActual"] = new Servicio();
            Servicio servicio = (Servicio)Session["ServiciosServicioActual"];
            servicio.Usuario = sesion.Usuario;
            List<Servicio> listaServicios = servicio_NEG.ListarPorProveedor(ref servicio);
            Session["ServiciosListaDeServicios"] = listaServicios;
            if (sesion.Usuario.Nombre != "" && sesion.Usuario.Apellido != "")
            {
                PrincipalProveedor principalProveedorMaestra = (PrincipalProveedor)Page.Master;
                Button btnUsuario;
                btnUsuario = (Button)principalProveedorMaestra.FindControl("btnUsuario");
                btnUsuario.Text = sesion.Usuario.Nombre + " " + sesion.Usuario.Apellido;
            }
            //Si el usuario posee servicios asociados completa el DropDownList.
            //En caso de no tener servicios asociados muestra un mensaje indicando la posibilida de 
            //ingresar un nuevo servicio.
            if (listaServicios.Count > 0)
            {
                lblServicio.Text = "Servicios";
                ddlServicio.DataSource = listaServicios;
                ddlServicio.DataValueField = "Nombre";
                ddlServicio.DataBind();
                ActualizarInterfaz();
            }
            else
            {
                pnlSinServiciosIngresados.Visible = true;
                lblSinServicios.Text = "Aún no posee servicios asociados a su usuario.";
            }
        }

        #region Context

        public enum ContextType
        {
            ReadOnly,
            Create,
            Updating
        }
         
        protected void ChangeContextReadOnly()
        {
            //Session["ServiciosContexto"]
            ContextType contextType = ContextType.ReadOnly;
            hfContexto.Value = "ReadOnly";

            Session["ServiciosContexto"] = contextType;
            //Session["ServiciosListaDeServicios"]
            List<Servicio> listaServicios = (List<Servicio>)Session["ServiciosListaDeServicios"];
            
            //La definición de la interfaz depende de la existencia o no de servicios 
            //cargados para el cliente actual.
            if(listaServicios.Count > 0)
            {
                ActualizarInterfaz();
                //btnCrearServicio
                btnCrearServicio.Text = "Crear Servicio";
                //btnActualizar
                btnActualizar.Text = "Actualizar";
                btnActualizar.Visible = true;
                //ddlServicio
                ddlServicio.Visible = true;
                lblServicio.Visible = true;
                lblServicio.Text = "Servicios";
                //tbNombre
                txtNombre.ReadOnly = true;
                txtNombre.Attributes.Remove("placeholder");
                txtNombre.BorderColor = Color.LightSlateGray;
                //ddlTipo
                ddlTipo.Enabled = false;
                //cbHabilitado
                cbxHabilitado.Enabled = false;
                //tbDescripcion
                txtDescripcion.ReadOnly = true;
                txtDescripcion.Attributes.Remove("placeholder");
                txtDescripcion.BorderColor = Color.Black;
                //tbPrecio
                txtPrecio.ReadOnly = true;
                txtPrecio.Attributes.Remove("placeholder");
                txtPrecio.BorderColor = Color.Black;
                //tbCapacidad
                txtCapacidad.ReadOnly = true;
                txtCapacidad.Attributes.Remove("placeholder");
                txtCapacidad.BorderColor = Color.Black;
                //fuImagenes
                fuImagenes.Enabled = false;
                //btnAdjuntarFoto
                btnAdjuntarFoto.Enabled = false;
                
            }
            else
            {
                //btnCrearServicio
                btnCrearServicio.Text = "Crear Servicio";
                //btnActualizar
                btnActualizar.Text = "Actualizar";
                btnActualizar.Visible = false;
                //ddlServicio
                ddlServicio.Visible = false;
                lblServicio.Visible = false;
                pnlSinServiciosIngresados.Visible = true;
                //tbNombre
                txtNombre.ReadOnly = true;
                txtNombre.Attributes.Remove("placeholder");
                txtNombre.BorderColor = Color.LightSlateGray;
                //ddlTipo
                ddlTipo.Enabled = false;
                //cbHabilitado
                cbxHabilitado.Enabled = false;
                //tbDescripcion
                txtDescripcion.ReadOnly = true;
                txtDescripcion.Attributes.Remove("placeholder");
                txtDescripcion.BorderColor = Color.Black;
                //tbPrecio
                txtPrecio.ReadOnly = true;
                txtPrecio.Attributes.Remove("placeholder");
                txtPrecio.BorderColor = Color.Black;
                //tbCapacidad
                txtCapacidad.ReadOnly = true;
                txtCapacidad.Attributes.Remove("placeholder");
                txtCapacidad.BorderColor = Color.Black;
                //fuImagenes
                fuImagenes.Enabled = false;
                //btnAdjuntarFoto
                btnAdjuntarFoto.Enabled = false;
                ActualizarInterfaz();
            }
        }

        protected void ChangeContextCreate()
        {
            ContextType contextType = ContextType.Create;
            hfContexto.Value = "Create";

            Session["ServiciosContexto"] = contextType;
            Session["ServiciosServicioActual"] = new Servicio();

            lblServicio.Visible = false;
            ddlServicio.Visible = false;
            btnCrearServicio.Text = "Guardar";
            btnActualizar.Visible = true;
            btnActualizar.Text = "Cancelar";

            //txtNombre
            txtNombre.Attributes["required"] = "true";
            txtNombre.ReadOnly = false;
            txtNombre.Attributes["minlength"] = "5";
            txtNombre.Visible = true;
            txtNombre.Text = "";
            
            //ddlTipo
            ddlTipo.Enabled = true;

            //cbxHabilitado
            cbxHabilitado.Enabled = true;
            cbxHabilitado.Checked = true;

            //txtDescripcion
            txtDescripcion.Attributes["required"] = "true";
            txtDescripcion.ReadOnly = false;
            txtDescripcion.Attributes["minlength"] = "30";
            txtDescripcion.Visible = true;
            txtDescripcion.Text = "";

            //fuImagenes
            fuImagenes.Enabled = true;

            //txtPrecio
            txtPrecio.Attributes["required"] = "true";
            txtPrecio.ReadOnly = false;
            txtPrecio.Attributes["minlength"] = "1";
            txtPrecio.Visible = true;
            txtPrecio.Text = "";

            //txtCapacidad
            txtCapacidad.Attributes["required"] = "true";
            txtCapacidad.ReadOnly = false;
            txtCapacidad.Attributes["minlength"] = "1";
            txtCapacidad.Visible = true;
            txtCapacidad.Text = "";
            
            //btnAdjuntarFoto
            btnAdjuntarFoto.Enabled = true;
            
            ActualizarGaleria();
        }

        protected void ChangeContextUpdating()
        {
            ContextType contextType = ContextType.Updating;
            hfContexto.Value = "Updating";
            Session["ServiciosContexto"] = contextType;
            btnCrearServicio.Text = "Guardar Cambios";
            btnActualizar.Text = "Cancelar";

            //txtUsuario
            txtNombre.Attributes["required"] = "true";
            txtNombre.ReadOnly = false;
            txtNombre.Attributes["minlength"] = "5";
            txtNombre.Visible = true;

            //ddlTipo
            ddlTipo.Enabled = true;

            //cbxHabilitado
            cbxHabilitado.Enabled = true;

            //txtDescripcion
            txtDescripcion.Attributes["required"] = "true";
            txtDescripcion.ReadOnly = false;
            txtDescripcion.Attributes["minlength"] = "30";
            txtDescripcion.Visible = true;

            //txtDescripcion
            txtPrecio.Attributes["required"] = "true";
            txtPrecio.ReadOnly = false;
            txtPrecio.Attributes["minlength"] = "1";
            txtPrecio.Visible = true;

            //txtCapacidad
            txtCapacidad.Attributes["required"] = "true";
            txtCapacidad.ReadOnly = false;
            txtCapacidad.Attributes["minlength"] = "1";
            txtCapacidad.Visible = true;
            
            //fuImagenes
            fuImagenes.Enabled = true;
            
            //btnAdjuntarFoto
            btnAdjuntarFoto.Enabled = true;
            
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "load", "archivoSeleccionado();", true);
        }

        #endregion

        #region ICRUD

        protected void btnCrearServicio_Click(object sender, EventArgs e)
        {
            ContextType contextType = (ContextType)Session["ServiciosContexto"];
            if(contextType == ContextType.ReadOnly)
            {
                ChangeContextCreate();
            }
            else if (contextType == ContextType.Create)
            {
                Servicio servicio = (Servicio)Session["ServiciosServicioActual"];
                Sesion sesion = (Sesion)Session["Sesion"];
                servicio.Usuario = sesion.Usuario;
                servicio.Nombre = txtNombre.Text;
                servicio.Tipo = (TipoDeServicio)Enum.Parse(typeof(TipoDeServicio), ddlTipo.SelectedItem.Value, true);
                servicio.Disponible = cbxHabilitado.Checked;
                servicio.Descripcion = txtDescripcion.Text;
                if (txtPrecio.Text != "")
                {
                    servicio.PrecioMinimo = Convert.ToDouble(txtPrecio.Text);
                }
                if (txtCapacidad.Text != "")
                {
                    servicio.CapacidadDeAsistentes = Convert.ToInt32(txtCapacidad.Text);
                }                
                Servicio_NEG servicio_NEG = new Servicio_NEG();
                servicio_NEG.Alta(servicio);
                ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('¡Alta realizada!', 'El servicio ha sido creado.', 'success');</script>");
                CompletarServicios();
                ActualizarInterfaz();
                ChangeContextReadOnly();
            }
            else if (contextType ==  ContextType.Updating)
            {
                bool respuestaValidacion = false;
                respuestaValidacion = Validar();
                if (respuestaValidacion)
                {
                    //Actuliza los datos del servicio seleccionado.
                    Servicio servicio = (Servicio)Session["ServiciosServicioActual"];
                    servicio.Nombre = txtNombre.Text;
                    servicio.Tipo = (TipoDeServicio)Enum.Parse(typeof(TipoDeServicio), ddlTipo.SelectedItem.Value, true);
                    servicio.Descripcion = txtDescripcion.Text;
                    if (txtPrecio.Text != "")
                    {
                        servicio.PrecioMinimo = Convert.ToDouble(txtPrecio.Text);
                    }
                    servicio.Disponible = cbxHabilitado.Checked;
                    //Persiste los cambios realizados.
                    Servicio_NEG servicio_NEG = new Servicio_NEG();
                    servicio_NEG.Modificacion(ref servicio);
                    ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('¡Actualización realizada!', 'El servicio ha sido actualizado.', 'success');</script>");
                    ActualizarInterfaz();
                    ChangeContextReadOnly();
                }
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ContextType contextType = (ContextType)Session["ServiciosContexto"];
            if (contextType == ContextType.ReadOnly)
            {
                ChangeContextUpdating();
            }
            else if (contextType == ContextType.Create)
            {
                CompletarServicios();
                ChangeContextReadOnly();
            }
            else if(contextType == ContextType.Updating)
            {
                CompletarServicios();
                ChangeContextReadOnly();
            }
        }

        protected void ddlServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarInterfaz();
            //Cambia el contexto de la página al modo de solo lectura. 
            ChangeContextReadOnly();
        }

        #endregion

        #region Galery

        protected Image RedimencionarImagen(Image ImagenOriginal,int Alto)
        {
            var Radio = (double)Alto / ImagenOriginal.Height;
            var NuevoAncho = (int)(ImagenOriginal.Width * Radio);
            var NuevoAlto = (int)(ImagenOriginal.Height * Radio);
            var NuevaImagenRedimencionada = new Bitmap(NuevoAncho, NuevoAlto);
            var g = Graphics.FromImage(NuevaImagenRedimencionada);
            g.DrawImage(ImagenOriginal, 0, 0, NuevoAncho, NuevoAlto);
            return NuevaImagenRedimencionada;
        }

        protected void ActualizarGaleria()
        {
            Servicio servicio = (Servicio)Session["ServiciosServicioActual"];
            ActualizarIdImagenes();
            GridViewGaleria.DataSource = servicio.ListaImagenes;
            GridViewGaleria.DataBind();
        }

        protected void ActualizarIdImagenes()
        {
            Servicio servicio = (Servicio)Session["ServiciosServicioActual"];
            int contador_ID = 0;
            foreach (Imagen i in servicio.ListaImagenes)
            {
                contador_ID += 1;
                i.ID = contador_ID;
            }
        }
        
        protected void GridViewGaleria_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Servicio servicio = (Servicio)Session["ServiciosServicioActual"];

            foreach (Imagen i in servicio.ListaImagenes)
            {
               if (GridViewGaleria.Rows[e.RowIndex].Cells[0].Text == Convert.ToString(i.ID))
               {
                   servicio.ListaImagenes.Remove(i);
                   break;
                }
            }
            ActualizarGaleria();
        }

        protected void btnAdjuntarFoto_Click(object sender, EventArgs e)
        {
            if (fuImagenes.HasFile)
            {
                // Obtener datos de la imagen
                int Tamanio = fuImagenes.PostedFile.ContentLength;
                byte[] ImagenOriginal = new byte[Tamanio];
                fuImagenes.PostedFile.InputStream.Read(ImagenOriginal, 0, Tamanio);
                Bitmap ImagenOriginalBinaria = new Bitmap(fuImagenes.PostedFile.InputStream);

                // Crear una imagen Thumbnail
                System.Drawing.Image imtThumbnail;
                int TamanioThumbnail = 200;
                imtThumbnail = RedimencionarImagen(ImagenOriginalBinaria, TamanioThumbnail);
                byte[] bImagenThumbnail = new byte[TamanioThumbnail];

                ImageConverter imageConverter = new ImageConverter();
                bImagenThumbnail = (byte[])imageConverter.ConvertTo(imtThumbnail, typeof(byte[]));

                Servicio servicio = (Servicio)Session["ServiciosServicioActual"];
                Imagen imagen = new Imagen
                {
                    ID = servicio.ListaImagenes.Count() + 1,
                    ImagenOriginal = bImagenThumbnail
                };
                servicio.ListaImagenes.Add(imagen);
                ActualizarGaleria();
            }
        }

        #endregion 

        protected bool Validar()
        {
            bool respuestaValidacion = true;

            //Nombre
            if (txtNombre.Text == "")
            {
                txtNombre.Attributes.Add("placeholder", "Falta ingresar el nombre del servicio.");
                txtNombre.BorderColor = Color.Red;
                respuestaValidacion = false;
            }
            else
            {
                txtNombre.BorderColor = Color.LightSlateGray;
            }

            //Descripcion
            if (txtDescripcion.Text == "")
            {
                txtDescripcion.Attributes.Add("placeholder", "Falta ingresar la descripción.");
                txtDescripcion.BorderColor = Color.Red;
                respuestaValidacion = false;
            }
            else
            {
                txtDescripcion.BorderColor = Color.LightSlateGray;
            }

            //Precio
            if (txtPrecio.Text == "")
            {
                txtPrecio.Attributes.Add("placeholder", "Falta ingresar el precio.");
                txtPrecio.BorderColor = Color.Red;
                respuestaValidacion = false;
            }
            else
            {
                txtPrecio.BorderColor = Color.LightSlateGray;
            }

            //Capacidad
            if (txtCapacidad.Text == "")
            {
                txtCapacidad.Attributes.Add("placeholder", "Falta ingresar la capacidad.");
                txtCapacidad.BorderColor = Color.Red;
                respuestaValidacion = false;
            }
            else
            {
                txtCapacidad.BorderColor = Color.LightSlateGray;
            }

            return respuestaValidacion;
        }

        //Configura la interfaz de usuario en base al ServicioSeleccionado en el DropDownList.
        protected void ActualizarInterfaz()
        {            
            List<Servicio> listaServicios = (List<Servicio>)Session["ServiciosListaDeServicios"];
            if (listaServicios != null)
            {
                if (listaServicios.Count > 0)
                {
                    foreach (Servicio s in listaServicios)
                    {
                        if (s.Nombre == ddlServicio.SelectedValue)
                        {
                            Session["ServiciosServicioActual"] = s;
                            Sesion sesion = (Sesion)Session["Sesion"];
                            s.Usuario = sesion.Usuario;
                            txtNombre.Text = s.Nombre;
                            foreach(ListItem item in ddlTipo.Items)
                            {
                                int v = (int)s.Tipo;
                                string vs = v.ToString();
                                if (item.Value == vs)
                                {
                                    item.Selected = true;
                                }
                                else
                                {
                                    item.Selected = false;
                                }

                            }
                            cbxHabilitado.Checked = s.Disponible;
                            txtDescripcion.Text = s.Descripcion;
                            txtPrecio.Text = s.PrecioMinimo.ToString();
                            txtCapacidad.Text = s.CapacidadDeAsistentes.ToString();
                            
                            //ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> initAutocomplete();</script>");
                            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "mensaje", "<script> initAutocomplete();</script>", false);
                            ActualizarGaleria();
                            Servicio servicio= s;
                            CompletarReputacion(ref servicio);
                            break;
                        }
                    }
                }
                else
                {
                    txtNombre.Text = "";
                    cbxHabilitado.Checked = false;
                    txtDescripcion.Text = "";
                    txtPrecio.Text = "";
                    txtCapacidad.Text = "";
                    GridViewGaleria.DataSource = null;
                    GridViewGaleria.DataBind();
                }
            }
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
                Label lbDescripcionPuntaje = (Label)e.Item.FindControl("lblDescripcionPuntaje");
                lbDescripcionPuntaje.Text = calificacion.Puntaje.ToString();

                //Comentarios
                Label lbComentarios = (Label)e.Item.FindControl("lblComentarios");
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
                Label lbDescripcionPuntaje = (Label)e.Item.FindControl("lblDescripcionPuntaje");
                lbDescripcionPuntaje.Text = calificacion.Puntaje.ToString();

                //Comentarios
                Label lbComentarios = (Label)e.Item.FindControl("lblComentarios");
                lbComentarios.Text = calificacion.Comentario;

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