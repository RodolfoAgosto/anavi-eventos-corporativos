using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_TECNICA;
using Image = System.Drawing.Image;

namespace ANAVI
{
    public partial class MiCuentaProveedor : System.Web.UI.Page
    {
       Usuario usuario;

       private enum ContextProvider
       {
          Readonly,
          Editing
       }

       ContextProvider contextProvider;

       protected void Page_Load(object sender, EventArgs e)
       {

            if (Session["MensajeSinContratos"] != null)
            {
                bool mensajeSinEventos = (bool)Session["MensajeSinContratos"];
                if (mensajeSinEventos)
                {
                    Session["MensajeSinContratos"] = false;
                    ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('Todavía no hay contratos generados.', 'Cuando un cliente requiera tus servicios aparecerán en un listado.', 'error');</script>");
                }
            }


            imgLogo.Attributes.Add("onclick", "document.getElementById('" + fu.ClientID + "').click();return false;");
          //Si existe una sesion activa se redirige a la pagina correspondiente
          Sesion vSesion = (Sesion)Session["Sesion"];
          if (vSesion != null)
          {
                if (vSesion.Usuario.TipoUsuario == "Empleado" || vSesion.Usuario.TipoUsuario == "Cliente")
                {
                    switch (vSesion.Usuario.TipoUsuario)
                    {
                        case "Cliente":
                            Response.Redirect("~/PrincipalCliente.aspx");
                            break;
                        case "Empleado":
                            Response.Redirect("~/MisEventosOrganizador.aspx");
                            break;
                    }
                }
                else
                {
                    if (Session["MensajePasswordModificada"] != null)
                    {
                        bool mensajePasswordModificada = (bool)Session["MensajePasswordModificada"];
                        if (mensajePasswordModificada)
                        {
                            Session["MensajePasswordModificada"] = false;
                            ClientScript.RegisterStartupScript(this.GetType(), "", "<script> swal('Contraseña modificada!', 'La contraseña ha sido actualizada.', 'success');</script>");
                        }
                    }
                    if (IsPostBack)
                    {

                    }
                    else
                    {
                        SetContextReadonly();
                    }
                }
          }
          else
          {
             Response.Redirect("Inicio.aspx");
          }
       }

       protected Image RedimencionarImagen(Image ImagenOriginal, int Alto)
       {
          var Radio = (double)Alto / ImagenOriginal.Height;
          var NuevoAncho = (int)(ImagenOriginal.Width * Radio);
          var NuevoAlto = (int)(ImagenOriginal.Height * Radio);
          var NuevaImagenRedimencionada = new Bitmap(NuevoAncho, NuevoAlto);
          var g = Graphics.FromImage(NuevaImagenRedimencionada);
          g.DrawImage(ImagenOriginal, 0, 0, NuevoAncho, NuevoAlto);
          return NuevaImagenRedimencionada;
       }

       protected void SetContextReadonly()
       {
          Sesion sesion = (Sesion)Session["Sesion"];
          usuario = sesion.Usuario;

          //Completa los campos con los datos del usuario de sesión.
          txtNombreUsuario.Text = usuario.NombreUsuario;
          txtNombre.Text = usuario.Nombre;
          txtApellido.Text = usuario.Apellido;
          txtEmail.Text = usuario.Email;
          txtTelefono.Text = usuario.Telefono;
          txtDNI.Text = usuario.DNI;
          txtRazonSocial.Text = usuario.RazonSocial;
          txtDomicilio.Text = usuario.Domicilio;
          txtCUIT.Text = usuario.CUIT;
          if (usuario.Nombre != "" && usuario.Apellido != "")
            {
                PrincipalProveedor principalProveedorMaestra = (PrincipalProveedor)Page.Master;
                Button btnUsuario;
                btnUsuario = (Button)principalProveedorMaestra.FindControl("btnUsuario");
                btnUsuario.Text = usuario.Nombre + " " + usuario.Apellido;
          }
          if (usuario.Sexo == "")
            {
                ddlSexo.SelectedValue = "Otro";
            }
          HiddenFieldLat.Value = Convert.ToString(sesion.Usuario.Latitud).Replace(',', '.');
          HiddenFieldLog.Value = Convert.ToString(sesion.Usuario.Longitud).Replace(',', '.');
          if (usuario.Imagen != null)
            {
                string ImagenDataURL64 = "data:image/jpg;base64," + Convert.ToBase64String(usuario.Imagen.ImagenOriginal);
                imgLogo.ImageUrl = ImagenDataURL64;
                imgLogo.CssClass = "imgUpload rounded-circle";
            }
          //Setea la variable del contexto actual.
          contextProvider = ContextProvider.Readonly;
          Session["PrincipalProveedorContextProvider"] = contextProvider;

          //Setea los atributos de los campos.
          txtNombreUsuario.ReadOnly = true;
          txtNombre.ReadOnly = true;
          txtApellido.ReadOnly = true;
          txtEmail.ReadOnly = true;
          txtTelefono.ReadOnly = true;
          txtDNI.ReadOnly = true;
          txtDomicilio.ReadOnly = true;
          txtCUIT.ReadOnly = true;
          txtRazonSocial.ReadOnly = true;
          ddlSexo.Enabled = false;
          btnActualizarDatosPersonales.Text = "Actualizar";
          btnCancelar.Visible = false;
          if (sesion.Usuario.NombreUsuario == "")
          {
             lblNombreUsuarioPerfil.Text = sesion.Usuario.Email;
          }
          else
          {
             lblNombreUsuarioPerfil.Text = sesion.Usuario.NombreUsuario;
          }
          btnEditarContraseña.Visible = false;
          imgLogo.Enabled = false;
          lblArchivoImagen.Visible = false;
       }

       protected void SetContextEditing()
       {
          contextProvider = ContextProvider.Editing;
          Session["PrincipalProveedorContextProvider"] = contextProvider;
          if (txtNombreUsuario.Text =="")
          {
             txtNombreUsuario.ReadOnly = false;
             txtNombreUsuario.Text = "";
             txtEmail.ReadOnly = true;
          }
          else
          {
             txtNombreUsuario.ReadOnly = true;
             txtEmail.ReadOnly = false;
          }
          txtNombre.ReadOnly = false;
          txtApellido.ReadOnly = false;
          txtTelefono.ReadOnly = false;
          txtDNI.ReadOnly = false;
          txtDomicilio.ReadOnly = false;
          txtRazonSocial.ReadOnly = false;
          txtCUIT.ReadOnly = false;
          ddlSexo.Enabled = true;
          btnActualizarDatosPersonales.Text = "Guardar Cambios";
          btnCancelar.Visible = true;
          Sesion sesion = (Sesion)Session["Sesion"];
          if (sesion.Usuario.NombreUsuario == "")
          {
             lblNombreUsuarioPerfil.Visible = true;
             lblNombreUsuarioPerfil.Text = "Nombre de usuario a definir.";
          }
          else
          {
             lblNombreUsuarioPerfil.Text = sesion.Usuario.NombreUsuario;
          }
          btnEditarContraseña.Visible = true;
          imgLogo.Enabled = true;
          lblArchivoImagen.Visible = true;
          lblArchivoImagen.Text = "Hace clic sobre la imagen para actualizar.";
       }

        protected void btnActualizarDatosPersonales_Click(object sender, EventArgs e)
        {
            ContextProvider contextProvider = (ContextProvider)Session["PrincipalProveedorContextProvider"];

            if (contextProvider == ContextProvider.Editing)
            {
                Sesion sesion = (Sesion)Session["Sesion"];

                //Actualiza los datos del usuario actual.
                if (txtNombreUsuario.Text != "")
                {
                    sesion.Usuario.NombreUsuario = txtNombreUsuario.Text;
                }
                sesion.Usuario.Nombre = txtNombre.Text;
                sesion.Usuario.Apellido = txtApellido.Text;
                sesion.Usuario.Email = txtEmail.Text;
                sesion.Usuario.DNI = txtDNI.Text;
                sesion.Usuario.Sexo = ddlSexo.SelectedValue;
                sesion.Usuario.Telefono = txtTelefono.Text;
                sesion.Usuario.RazonSocial = txtRazonSocial.Text;
                sesion.Usuario.CUIT = txtCUIT.Text;
                sesion.Usuario.Domicilio = txtDomicilio.Text;
                sesion.Usuario.Latitud = Convert.ToDouble(HiddenFieldLat.Value.Replace(".", ","));
                sesion.Usuario.Longitud = Convert.ToDouble(HiddenFieldLog.Value.Replace(".", ","));
                //Asigna la nueva imagen del perfil al usuario actual.
                crearImagen();
                //Actualiza los campos ocultos.
                HiddenFieldLat.Value = Convert.ToString(sesion.Usuario.Latitud).Replace(",", ".");
                HiddenFieldLog.Value = Convert.ToString(sesion.Usuario.Longitud).Replace(",", ".");
                //Persiste el usuario con los cambios.
                Usuario_TEC usuario_TEC = new Usuario_TEC();
                Usuario usuario = sesion.Usuario;
                usuario_TEC.Modificacion(ref usuario);

                SetContextReadonly();
            }
            else
            {
                SetContextEditing();
            }
        }

        protected void btnEditarPerfil_Click(object sender, EventArgs e)
        {
            if (fu.HasFile)
            {

            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
           SetContextReadonly();
        }

        private void crearImagen()
        {
           if (fu.HasFile)
           {
              // Obtener datos de la imagen
              int Tamanio = fu.PostedFile.ContentLength;
              byte[] ImagenOriginal = new byte[Tamanio];
              fu.PostedFile.InputStream.Read(ImagenOriginal, 0, Tamanio);
              Bitmap ImagenOriginalBinaria = new Bitmap(fu.PostedFile.InputStream);

              // Crear una imagen Thumbnail
              System.Drawing.Image imtThumbnail;
              int TamanioThumbnail = 100;
              imtThumbnail = RedimencionarImagen(ImagenOriginalBinaria, TamanioThumbnail);
              byte[] bImagenThumbnail = new byte[TamanioThumbnail];

              ImageConverter imageConverter = new ImageConverter();
              bImagenThumbnail = (byte[])imageConverter.ConvertTo(imtThumbnail, typeof(byte[]));
              Sesion sesion = (Sesion)Session["Sesion"];
              usuario = sesion.Usuario;

              Imagen imagen = new Imagen
              {
                  ImagenOriginal = bImagenThumbnail
              };
              usuario.Imagen = imagen;
              imgLogo.ImageUrl = imagen.ImagenOriginal.ToString();
           }
        }

        protected void btnCambiarPassword_Click(object sender, EventArgs e)
        {
        }

        protected void btnCambiarPassword2_Click(object sender, EventArgs e)
        {
           Sesion sesion = (Sesion)Session["Sesion"];
           Usuario usuario = sesion.Usuario;
           string vUsuario = usuario.NombreUsuario;

           //Se declaran las variables del tipo string y se remplazan los caracteres ; y --
           //para evitar sql inyection.
           string vOldPassword = tbContraseñaAnterior.Text.Replace(";", "").Replace("--", "");
           string vNewPassword = tbNuevaPassword.Text.Replace(";", "").Replace("--", "");

           RespuestaAcceso vRespuestaAcceso;
           Sesion_TEC vSesionTEC = new Sesion_TEC();

           vRespuestaAcceso = vSesionTEC.IniciarSesionNombreUsuario(vUsuario, vOldPassword);

           switch (vRespuestaAcceso)
           {
              case RespuestaAcceso.AccesoValido:
              usuario.Password = GestorCriptografia_TEC.Hash(vNewPassword);
              Usuario_TEC vUsuario_TEC = new Usuario_TEC();
              vUsuario_TEC.Modificacion(ref usuario);
              ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Modificación exitosa!', 'La contraseña ha sido cambiada.', 'success');</script>");
              break;
              case RespuestaAcceso.Reintentar:
              ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Contraseña incorrecta!', 'La contraseña ingresada no es válida.', 'error')</script>");
              break;
              default:
              // code block
              break;
           }
        }    
    
    }
}