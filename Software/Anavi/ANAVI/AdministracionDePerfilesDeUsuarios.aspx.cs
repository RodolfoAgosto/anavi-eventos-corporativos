using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using BE;
using BLL_TECNICA;

namespace ANAVI
{
    public partial class AdministracionDePerfilesDeUsuarios : System.Web.UI.Page
    {
        Usuario usuario;
        Usuario_TEC usuario_TEC;

        List<Permiso> permisos;
        List<Usuario> usuarios;

        GestorPermisos_TEC gestorPermisos_TEC;
        
        enum ContextoUsuario
        {
            NuevaBusqueda,
            UsuarioSeleccionado,
            ModificarUsuario,
            CrearUsuario
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            //Validar Permisos
            Sesion vSesion = (Sesion)Session["Sesion"];
            if (vSesion == null)
            {
                Response.Redirect("Inicio.aspx");
            }
            else
            {
                if (vSesion.Usuario.TipoUsuario == "Cliente" || vSesion.Usuario.TipoUsuario == "Proveedor")
                {
                    switch (vSesion.Usuario.TipoUsuario)
                    {
                        case "Cliente":
                            Response.Redirect("~/PrincipalCliente.aspx");
                            break;
                        case "Proveedor":
                            Response.Redirect("~/MiCuentaProveedor.aspx");
                            break;            
                    }
                }
                else
                {
                    bool validarAcceso = false;
                    Sesion_TEC sesion_TEC = new Sesion_TEC();
                    validarAcceso = sesion_TEC.Validar("Gestion de Permisos", vSesion);
                    if (!validarAcceso)
                    {
                        Response.Redirect("Inicio.aspx");
                    }
                    else
                    {
                        usuarios = new List<Usuario>();
                        usuario_TEC = new Usuario_TEC();
                        usuario = new Usuario();

                        if (IsPostBack)
                        {
                           // TabName.Value = Request.Form[TabName.Value];
                        }
                        else
                        {                            
                            CambiarContextoNuevaBusqueda();
                            ActualizarListaDePermisos();
                            ActualizarDropDownListFamilias();
                        }
                    }
                }
            }          
        }

        #region Usuarios

        //*** SetUp Contextos ***

        protected void CambiarContextoNuevaBusqueda()
        {
            try
            {
                //Variable de sesion ContextoUsuario
                ContextoUsuario contextoUsuario;
                contextoUsuario = ContextoUsuario.NuevaBusqueda;
                Session["ContextoUsuario"] = contextoUsuario;

                //hfContexto
                hfContexto.Value = "NuevaBusqueda";

                //GvResultados
                usuario.TipoUsuario = "Empleado";
                ActualizarGvResultados(ref usuario);

                //Variable UsuarioSeleccionado y
                Session["UsuarioSeleccionado"] = null;

                //txtUsuario
                txtUsuario.Attributes.Remove("required");
                txtUsuario.ReadOnly = false;
                txtUsuario.Attributes["minlength"] = "0";
                txtUsuario.Visible = true;
                txtUsuario.Text = "";
                //txtNombre
                txtNombre.Attributes.Remove("required");
                txtNombre.ReadOnly = false;
                txtNombre.Attributes["minlength"] = "0";
                txtNombre.Visible = true;
                txtNombre.Text = "";
                //txtApellido
                txtApellido.Attributes.Remove("required");
                txtApellido.ReadOnly = false;
                txtApellido.Attributes["minlength"] = "0";
                txtApellido.Visible = true;
                txtApellido.Text = "";
                //txtEmail
                txtEmail.Attributes.Remove("required");
                txtEmail.ReadOnly = false;
                txtEmail.Attributes["minlength"] = "0";
                txtEmail.Visible = true;
                txtEmail.Text = "";
                //CBTipo
                ddlTipoUsuario.Enabled = true;
                ddlTipoUsuario.Visible = true;
                //txtDNI
                txtDNI.Attributes.Remove("required");
                txtDNI.ReadOnly = false;
                txtDNI.Attributes["minlength"] = "0";
                txtDNI.Visible = true;
                txtDNI.Text = "";
                //txtCUIT
                txtCUIT.Attributes.Remove("required");
                txtCUIT.ReadOnly = false;
                txtCUIT.Attributes["minlength"] = "0";
                txtCUIT.Visible = true;
                txtCUIT.Text = "";
                //ddlTipoSexo
                ddlTipoSexo.Enabled = false;
                ddlTipoSexo.Visible = true;
                //txtTelefono
                txtTelefono.Attributes.Remove("required");
                txtTelefono.ReadOnly = false;
                txtTelefono.Attributes["minlength"] = "0";
                txtTelefono.Visible = true;
                txtTelefono.Text = "";
                //txtDomicilio
                txtDomicilio.ReadOnly = false;
                txtDomicilio.Visible = true;
                txtDomicilio.Text = "";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "load", "initAutocomplete();", true);
                //BTNModificar
                btnModificar.Visible = false;
                //BTNEliminar
                btnEliminar.Visible = false;
                //BTNCrearUsuario
                btnCrearUsuario.Enabled = true;
                btnCrearUsuario.Visible = true;
                btnCrearUsuario.Text = "Crear Usuario";
                //BTNBuscar
                btnBuscarUsuario.Enabled = true;
                btnBuscarUsuario.Visible = true;
                btnBuscarUsuario.Text = "Buscar";
                //Paneles
                pnlBloqueado.Visible = false;
                pnlNoBloqueado.Visible = false;

                //gvPermisosAsignadosUsuario
                ActualizarGvPermisosAsignadosUsuario();

                //gvPermisosDisponiblesUsuario
                ActualizarGvPermisosDisponiblesUsuario();

            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "AdministracionDePerfilesDeUsuarios";
                bitacora.IdentificadorDeObjeto = "CambiarContextoNuevaBusqueda";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        protected void CambiarContextoUsuarioSeleccionado()
        {
            try
            {
                //Variable de sesion ContextoUsuario
                ContextoUsuario contextoUsuario = ContextoUsuario.UsuarioSeleccionado;
                Session["ContextoUsuario"] = contextoUsuario;
                Usuario usuarioSeleccionado = (Usuario)Session["UsuarioSeleccionado"];

                //hfContexto
                hfContexto.Value = "UsuarioSeleccionado";

                txtUsuario.ReadOnly = true;
                txtNombre.ReadOnly = true;
                txtApellido.ReadOnly = true;
                txtEmail.ReadOnly = true;
                txtDNI.ReadOnly = true;
                ddlTipoSexo.Enabled = false;
                txtTelefono.ReadOnly = true;
                txtCUIT.ReadOnly = true;
                txtDomicilio.ReadOnly = true;
                ddlTipoUsuario.Enabled = false;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "load", "initAutocomplete();", true);
                ///btnModificar
                btnModificar.Enabled = true;
                btnModificar.Text = "Modificar";
                btnModificar.Visible = true;
                ///btnEliminar
                btnEliminar.Enabled = true;
                btnEliminar.Text = "Eliminar";
                btnEliminar.Visible = true;
                ///btnCrearUsuario
                btnCrearUsuario.Enabled = true;
                btnCrearUsuario.Text = "Crear Usuario";
                btnCrearUsuario.Visible = true;
                ///btnBuscar
                btnBuscarUsuario.Enabled = true;
                btnBuscarUsuario.Text = "Nueva Búsqueda";
                btnBuscarUsuario.Visible = true;
                //Paneles
                if (usuarioSeleccionado != null)
                {
                    if (usuarioSeleccionado.Bloqueado == true)
                    {
                        pnlBloqueado.Visible = true;
                        pnlNoBloqueado.Visible = false;
                    }
                    else
                    {
                        pnlBloqueado.Visible = false;
                        pnlNoBloqueado.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "AdministracionDePerfilesDeUsuarios";
                bitacora.IdentificadorDeObjeto = "CambiarContextoUsuarioSeleccionado";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        protected void CambiarContextoCreacion()
        {
            try
            {
                ContextoUsuario contextoUsuario;
                contextoUsuario = ContextoUsuario.CrearUsuario;
                Session["ContextoUsuario"] = contextoUsuario;

                //hfContexto
                hfContexto.Value = "CrearUsuario";

                //txtUsuario
                txtUsuario.Attributes["required"] = "true";
                txtUsuario.ReadOnly = false;
                txtUsuario.Attributes["minlength"] = "5";
                txtUsuario.Visible = true;
                txtUsuario.Text = "";
                //txtNombre
                txtNombre.Attributes["required"] = "true";
                txtNombre.ReadOnly = false;
                txtNombre.Attributes["minlength"] = "3";
                txtNombre.Visible = true;
                txtNombre.Text = "";
                //txtApellido
                txtApellido.Attributes["required"] = "true";
                txtApellido.ReadOnly = false;
                txtApellido.Attributes["minlength"] = "3";
                txtApellido.Visible = true;
                txtApellido.Text = "";
                //txtEmail
                txtEmail.Attributes["required"] = "true";
                txtEmail.ReadOnly = false;
                txtEmail.Attributes["minlength"] = "10";
                txtEmail.Visible = true;
                txtEmail.Text = "";
                //CBTipo
                ddlTipoUsuario.Enabled = true;
                ddlTipoUsuario.Visible = true;
                //txtDNI
                txtDNI.Attributes["required"] = "true";
                txtDNI.ReadOnly = false;
                txtDNI.Attributes["minlength"] = "6";
                txtDNI.Visible = true;
                txtDNI.Text = "";
                //txtCUIT
                txtCUIT.Attributes["required"] = "true";
                txtCUIT.ReadOnly = false;
                txtCUIT.Attributes["minlength"] = "13";
                txtCUIT.Visible = true;
                txtCUIT.Text = "";
                //CBSexo
                ddlTipoSexo.Enabled = true;
                ddlTipoSexo.Visible = true;
                //txtTelefono
                txtTelefono.Attributes["required"] = "true";
                txtTelefono.ReadOnly = false;
                txtTelefono.Attributes["minlength"] = "10";
                txtTelefono.Visible = true;
                txtTelefono.Text = "";
                //txtDomicilio
                txtDomicilio.ReadOnly = false;
                txtDomicilio.Visible = true;
                txtDomicilio.Text = "";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "load", "initAutocomplete();", true);
                //BTNModificar
                btnModificar.Visible = false;
                //BTNEliminar
                btnEliminar.Visible = false;
                //BTNCrearUsuario
                btnCrearUsuario.Enabled = true;
                btnCrearUsuario.Visible = true;
                btnCrearUsuario.Text = "Cancelar";
                //BTNBuscar
                btnBuscarUsuario.Enabled = true;
                btnBuscarUsuario.Visible = true;
                btnBuscarUsuario.Text = "Guardar";
                //Paneles
                pnlBloqueado.Visible = false;
                pnlNoBloqueado.Visible = false;
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "AdministracionDePerfilesDeUsuarios";
                bitacora.IdentificadorDeObjeto = "CambiarContextoCreacion";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        protected void CambiarContextoModificarUsuario()
        {
            try
            {
                ContextoUsuario contextoUsuario;
                contextoUsuario = ContextoUsuario.ModificarUsuario;
                Session["ContextoUsuario"] = contextoUsuario;

                //hfContexto
                hfContexto.Value = "ModificarUsuario";

                //txtUsuario
                txtUsuario.Attributes["required"] = "true";
                txtUsuario.ReadOnly = false;
                txtUsuario.Attributes["minlength"] = "5";
                txtUsuario.Visible = true;

                //txtNombre
                txtNombre.Attributes["required"] = "true";
                txtNombre.ReadOnly = false;
                txtNombre.Attributes["minlength"] = "5";
                txtNombre.Visible = true;

                //txtApellido
                txtApellido.Attributes["required"] = "true";
                txtApellido.ReadOnly = false;
                txtApellido.Attributes["minlength"] = "5";
                txtApellido.Visible = true;

                //txtEmail
                txtEmail.Attributes["required"] = "true";
                txtEmail.ReadOnly = true;
                txtEmail.Attributes["minlength"] = "10";
                txtEmail.Visible = true;

                //CBTipo
                ddlTipoUsuario.Enabled = true;
                ddlTipoUsuario.Visible = true;

                //txtDNI
                txtDNI.Attributes["required"] = "true";
                txtDNI.ReadOnly = false;
                txtDNI.Attributes["minlength"] = "6";
                txtDNI.Visible = true;

                //txtCUIT
                txtCUIT.Attributes["required"] = "true";
                txtCUIT.ReadOnly = false;
                txtCUIT.Attributes["minlength"] = "13";
                txtCUIT.Visible = true;

                //CBSexo
                ddlTipoSexo.Enabled = true;
                ddlTipoSexo.Visible = true;

                //txtTelefono
                txtTelefono.Attributes["required"] = "true";
                txtTelefono.ReadOnly = false;
                txtTelefono.Attributes["minlength"] = "10";
                txtTelefono.Visible = true;

                //txtDomicilio
                txtDomicilio.ReadOnly = false;
                txtDomicilio.Visible = true;
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "load", "initAutocomplete();", true);

                //BTNModificar
                btnModificar.Visible = false;
                //BTNEliminar
                btnEliminar.Visible = false;
                //BTNCrearUsuario
                btnCrearUsuario.Enabled = true;
                btnCrearUsuario.Visible = true;
                btnCrearUsuario.Text = "Cancelar";
                //BTNBuscar
                btnBuscarUsuario.Enabled = true;
                btnBuscarUsuario.Visible = true;
                btnBuscarUsuario.Text = "Guardar";
                //BTNHistorial
                btnHistorial.Visible = false;
                //BTNDesbloquear
                btnDesbloquear.Visible = false;
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "AdministracionDePerfilesDeUsuarios";
                bitacora.IdentificadorDeObjeto = "CambiarContextoModificarUsuario";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        //*** Fin SetUp Contextos ***

        private void ActualizarGvResultados(ref Usuario pUsuario)
        {
            try
            {
                usuarios.Clear();
                gvResultados.DataSource = null;
                usuarios = usuario_TEC.ConsultaVarios(ref pUsuario);
                Session["ListaDeUsuarios"] = usuarios;
                gvResultados.DataSource = usuarios;
                gvResultados.ShowHeaderWhenEmpty = true;
                gvResultados.DataBind();
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "AdministracionDePerfilesDeUsuarios";
                bitacora.IdentificadorDeObjeto = "ActualizarGvResultados";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            } 
        }
                       
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                ContextoUsuario contextoUsuario = (ContextoUsuario)Session["ContextoUsuario"];
                if (contextoUsuario == ContextoUsuario.UsuarioSeleccionado)
                {
                    Sesion sesion = (Sesion)Session["Sesion"];
                    Usuario usuario = new Usuario();

                    if (txtUsuario.Text.Replace(" ", "").Trim() == "")
                    {
                        usuario.Email = txtEmail.Text.Replace(" ", "").Trim();
                    }
                    else
                    {
                        usuario.NombreUsuario = txtUsuario.Text.Replace(" ", "").Trim();
                    }
                    Usuario_TEC usuario_TEC = new Usuario_TEC();
                    usuario_TEC.Baja(usuario, sesion.Usuario);
                    usuario = new Usuario();
                    usuario.TipoUsuario = "Empleado";
                    ActualizarGvResultados(ref usuario);
                    ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Eliminado!', 'El usuario ha sido eliminado.', 'success');</script>");
                    CambiarContextoNuevaBusqueda();
                }
            }
            catch (CorruptedDatabaseException ex)
            {
                //Mensaje
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡La base de datos no es consistente!','" + ex.MensajePersonalizado + "','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.MensajePersonalizado;
                bitacora.TipoDeObjeto = "Data Base";
                bitacora.IdentificadorDeObjeto = "AdministracionDePerfilesDeUsuarios - btnEliminar_Click";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "AdministracionDePerfilesDeUsuarios";
                bitacora.IdentificadorDeObjeto = "btnEliminar_Click";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        protected void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            try
            {
                ContextoUsuario contextoUsuario = (ContextoUsuario)Session["ContextoUsuario"];
                if (contextoUsuario == ContextoUsuario.NuevaBusqueda)
                {
                    CambiarContextoCreacion();
                }
                else if (contextoUsuario == ContextoUsuario.CrearUsuario)
                {
                    CambiarContextoNuevaBusqueda();
                }
                else if (contextoUsuario == ContextoUsuario.UsuarioSeleccionado)
                {
                    CambiarContextoCreacion();
                }
                else if (contextoUsuario == ContextoUsuario.ModificarUsuario)
                {
                    Usuario usuario = (Usuario)Session["UsuarioSeleccionado"];

                    txtNombre.Text = usuario.Nombre;
                    txtApellido.Text = usuario.Apellido;
                    txtEmail.Text = usuario.Email;
                    txtDNI.Text = usuario.DNI;
                    ddlTipoSexo.Text = usuario.Sexo;
                    txtTelefono.Text = usuario.Telefono;
                    txtCUIT.Text = usuario.CUIT;
                    txtDomicilio.Text = usuario.Domicilio;
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "load", "initAutocomplete();", true);
                    HiddenFieldLat.Value = Convert.ToString(usuario.Latitud).Replace(',', '.');
                    HiddenFieldLog.Value = Convert.ToString(usuario.Longitud).Replace(',', '.');
                    ddlTipoUsuario.Text = usuario.TipoUsuario;

                    ActualizarGvPermisosAsignadosUsuario();
                    ActualizarGvPermisosDisponiblesUsuario();

                    CambiarContextoUsuarioSeleccionado();
                }
            }
            catch (CorruptedDatabaseException ex)
            {
                //Mensaje
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡La base de datos no es consistente!','" + ex.MensajePersonalizado + "','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.MensajePersonalizado;
                bitacora.TipoDeObjeto = "Data Base";
                bitacora.IdentificadorDeObjeto = "AdministracionDePerfilesDeUsuarios - btnCrearUsuario_Click";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "AdministracionDePerfilesDeUsuarios";
                bitacora.IdentificadorDeObjeto = "btnCrearUsuario_Click";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        protected void btnBuscarGuardarUsuario(object sender, EventArgs e)
        {
            try
            {
                ContextoUsuario contextoUsuario = (ContextoUsuario)Session["ContextoUsuario"];

                if (contextoUsuario == ContextoUsuario.NuevaBusqueda)
                {
                    Usuario usuario = new Usuario();

                    if (txtUsuario.Text != "")
                    {
                        usuario.NombreUsuario = txtUsuario.Text.Replace(" ", "").Trim();
                    }
                    if (txtNombre.Text != "")
                    {
                        usuario.Nombre = txtNombre.Text;
                    }
                    if (txtApellido.Text != "")
                    {
                        usuario.Apellido = txtApellido.Text;
                    }
                    if (txtEmail.Text != "")
                    {
                        usuario.Email = txtEmail.Text;
                    }
                    usuario.TipoUsuario = ddlTipoUsuario.SelectedValue;
                    if (txtDNI.Text != "")
                    {
                        usuario.DNI = txtDNI.Text;
                    }
                    if (txtCUIT.Text != "")
                    {
                        usuario.CUIT = txtCUIT.Text;
                    }
                    Usuario_TEC usuario_TEC = new Usuario_TEC();
                    ActualizarGvResultados(ref usuario);
                }
                else if (contextoUsuario == ContextoUsuario.CrearUsuario)
                {
                    Usuario usuario = new Usuario();
                    //Validar NombreUsuario
                    bool nombreUsuarioValido;
                    nombreUsuarioValido = true;
                    usuario.NombreUsuario = txtUsuario.Text.Replace(" ", "").Trim(); ;
                    if (txtUsuario.Text == "")
                    {
                        txtUsuario.Attributes["placeholder"] = "Falta el Usuario.";
                        nombreUsuarioValido = false;
                    }
                    else
                    {
                        usuario_TEC.Consulta(ref usuario);
                        if (usuario.NombreUsuario != "")
                        {
                            nombreUsuarioValido = false;
                            txtUsuario.Text = "";
                            txtUsuario.Attributes["placeholder"] = "Elija otro usuario.";
                        }
                    }

                    //Validar Email
                    bool emailValido;
                    emailValido = true;
                    usuario.NombreUsuario = null;
                    usuario.Email = txtEmail.Text.Trim().ToLower();
                    if (txtEmail.Text == "")
                    {
                        txtEmail.Attributes["placeholder"] = "Falta el Email.";
                        emailValido = false;
                    }
                    else
                    {
                        usuario_TEC.Consulta(ref usuario);
                        if (usuario.NombreUsuario != "")
                        {
                            emailValido = false;
                            txtEmail.Text = "";
                            txtEmail.Attributes["placeholder"] = "El mail ya ha sido utilizado.";
                            txtEmail.Attributes["color"] = "red";
                        }
                    }

                    bool camposValidos = true;
                    //Validar campos
                    ///txtNombre
                    if (txtNombre.Text != "")
                    {
                        usuario.Nombre = txtNombre.Text;
                    }
                    else
                    {
                        camposValidos = false;
                        txtNombre.Attributes["placeholder"] = "Falta el Nombre.";
                    }
                    //txtApellido
                    if (txtApellido.Text != "")
                    {
                        usuario.Apellido = txtApellido.Text;
                    }
                    else
                    {
                        camposValidos = false;
                        txtApellido.Attributes["placeholder"] = "Falta el Apellido.";
                    }
                    //DNI
                    if (txtDNI.Text != "")
                    {
                        usuario.DNI = txtDNI.Text;
                    }
                    else
                    {
                        camposValidos = false;
                        txtDNI.Attributes["placeholder"] = "Falta el DNI.";
                    }
                    //CUIT
                    if (txtCUIT.Text != "")
                    {
                        usuario.CUIT = txtCUIT.Text;
                    }
                    else
                    {
                        camposValidos = false;
                        txtCUIT.Attributes["placeholder"] = "Falta el CUIT.";
                    }

                    //Ejecutar el alta
                    if (nombreUsuarioValido && emailValido && camposValidos)
                    {
                        usuario.NombreUsuario = txtUsuario.Text.Replace(" ", "").Trim();
                        usuario.Nombre = txtNombre.Text;
                        usuario.Apellido = txtApellido.Text;
                        usuario.Email = txtEmail.Text;
                        usuario.TipoUsuario = ddlTipoUsuario.SelectedValue;
                        usuario.DNI = txtDNI.Text;
                        usuario.CUIT = txtCUIT.Text;
                        usuario.Sexo = ddlTipoSexo.Text;
                        usuario.Telefono = txtTelefono.Text;
                        usuario.Domicilio = txtDomicilio.Text;
                        usuario.Latitud = Convert.ToDouble(HiddenFieldLat.Value.Replace(".", ","));
                        usuario.Longitud = Convert.ToDouble(HiddenFieldLog.Value.Replace(".", ","));

                        Sesion sesion = (Sesion)Session["Sesion"];
                        Usuario_TEC usuario_TEC = new Usuario_TEC();
                        usuario_TEC.Alta(usuario, sesion.Usuario);
                        Sesion_TEC sesion_TEC = new Sesion_TEC();
                        sesion_TEC.GenerarPasswordNombreUsuario(usuario.NombreUsuario);
                        string msg = "El usuario fue dado de alta." + usuario.NombreUsuario;
                        usuario = new Usuario
                        {
                            TipoUsuario = "Empleado"
                        };
                        CambiarContextoNuevaBusqueda();
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('Alta exitosa!','El usuario fue dado de alta.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
                    }
                }
                else if (contextoUsuario == ContextoUsuario.UsuarioSeleccionado)
                {
                    CambiarContextoNuevaBusqueda();
                }
                else if (contextoUsuario == ContextoUsuario.ModificarUsuario)
                {
                    //Valida que el nombre se usuario no exista
                    bool nombreUsuarioValido = false;
                    Usuario_TEC usuario_TEC = new Usuario_TEC();
                    usuario.NombreUsuario = txtUsuario.Text.Replace(" ", "").Trim();
                    usuario_TEC.Consulta(ref usuario);
                    if (usuario.Email == txtEmail.Text || usuario.ID != 0)
                    {
                        nombreUsuarioValido = true;
                    }
                    else if (usuario.ID == 0)
                    {
                        nombreUsuarioValido = true;
                    }
                    else
                    {
                        nombreUsuarioValido = false;
                    }

                    //Realiza la operacion
                    if (nombreUsuarioValido)
                    {
                        //Busca los datos del usuario por el campo Email.
                        usuario.Email = txtEmail.Text.Replace(" ", "").Trim();
                        usuario_TEC.Consulta(ref usuario);
                        //Actualiza las propiedades del usuario a modificar.
                        usuario.Nombre = txtNombre.Text;
                        usuario.Apellido = txtApellido.Text;
                        usuario.NombreUsuario = txtUsuario.Text;
                        usuario.DNI = txtDNI.Text;
                        usuario.Sexo = ddlTipoSexo.Text;
                        usuario.Telefono = txtTelefono.Text;
                        usuario.CUIT = txtCUIT.Text;
                        usuario.Domicilio = txtDomicilio.Text;
                        usuario.Latitud = Convert.ToDouble(HiddenFieldLat.Value.Replace(".", ","));
                        usuario.Longitud = Convert.ToDouble(HiddenFieldLog.Value.Replace(".", ","));
                        usuario.TipoUsuario = ddlTipoUsuario.SelectedValue;
                        Sesion sesion = (Sesion)Session["Sesion"];
                        usuario_TEC.Modificacion(usuario, sesion.Usuario);
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('Modificación exitosa!','El usuario ha sido modificado.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                        //Actualiza el Formulario
                        Session["UsuarioSeleccionado"] = usuario;
                        CambiarContextoUsuarioSeleccionado();
                        ActualizarGvResultados(ref usuario);

                    }
                    else
                    {
                        txtUsuario.Text = "";
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('Usuario existente!','El nombre de usuario ya ha sido utilizado.','Error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
                    }

                }

            }
            catch (CorruptedDatabaseException ex)
            {
                //Mensaje
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡La base de datos no es consistente!','" + ex.MensajePersonalizado + "','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.MensajePersonalizado;
                bitacora.TipoDeObjeto = "Data Base";
                bitacora.IdentificadorDeObjeto = "AdministracionDePerfilesDeUsuarios - btnBuscarGuardarUsuario";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "AdministracionDePerfilesDeUsuarios";
                bitacora.IdentificadorDeObjeto = "btnBuscarGuardarUsuario";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }            
        }

        protected void gvResultados_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            gvResultados.Columns[0].ItemStyle.Width = 250;
            gvResultados.Columns[0].ItemStyle.Wrap = false;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvResultados, "Select$" + e.Row.RowIndex);
            };
             
        }

        protected void gvResultados_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvResultados.AlternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            gvResultados.RowStyle.BackColor = System.Drawing.Color.FromArgb(245, 243, 240);
            usuarios = (List<Usuario>)Session["ListaDeUsuarios"];
            gvResultados.DataSource = usuarios;
            gvResultados.ShowHeaderWhenEmpty = true;
            gvResultados.DataBind();

            foreach (GridViewRow row in gvResultados.Rows)
            {
                if (row.RowIndex == gvResultados.SelectedIndex)
                {
                    CambiarContextoUsuarioSeleccionado();

                    row.BackColor = System.Drawing.Color.FromArgb(240, 211,199);
                    row.BorderColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
                    row.BorderStyle = BorderStyle.None;
                    row.Font.Bold = false;
                    txtUsuario.Text = row.Cells[0].Text;
                    if (txtUsuario.Text == "&nbsp;")
                    {
                        txtUsuario.Text = "";
                    }
                    txtNombre.Text = row.Cells[1].Text;
                    if (txtNombre.Text == "&nbsp;")
                    {
                        txtNombre.Text = "";
                    }
                    txtApellido.Text = row.Cells[2].Text;
                    if (txtApellido.Text == "&nbsp;")
                    {
                        txtApellido.Text = "";
                    }
                    txtEmail.Text = row.Cells[3].Text;
                    txtDNI.Text = row.Cells[4].Text;
                    if (txtDNI.Text == "&nbsp;")
                    {
                        txtDNI.Text = "";
                    }
                    if (row.Cells[5].Text != "&nbsp;")
                    { 
                    ddlTipoSexo.Text = row.Cells[5].Text;
                    }
                    txtTelefono.Text = row.Cells[6].Text;
                    if (txtTelefono.Text == "&nbsp;")
                    {
                        txtTelefono.Text = "";
                    }
                    txtCUIT.Text = row.Cells[7].Text;
                    if (txtCUIT.Text == "&nbsp;")
                    {
                        txtCUIT.Text = "";
                    }
                    txtDomicilio.Text = row.Cells[8].Text;
                    if (txtDomicilio.Text == "&nbsp;")
                    {
                        txtDomicilio.Text = "";
                    }
                    ddlTipoUsuario.Text = row.Cells[9].Text;
                   
                    //Asigna el valor del usuario a utilizar a la variables de sesión UsuarioSeleccionado.
                    foreach (Usuario i in usuarios)
                    {
                        if (i.Email == txtEmail.Text)
                        {
                            Session["UsuarioSeleccionado"] = i;
                        }
                    }
                    CambiarContextoUsuarioSeleccionado();
                    ActualizarGvPermisosAsignadosUsuario();
                    ActualizarGvPermisosDisponiblesUsuario();
                }             
            }           
        }
        
        protected void btnModificarUsuario(object sender, EventArgs e)
        {
            try
            {
                ContextoUsuario contextoUsuario = (ContextoUsuario)Session["ContextoUsuario"];

                if (contextoUsuario == ContextoUsuario.UsuarioSeleccionado)
                {
                    //Actualiza el Formulario
                    CambiarContextoModificarUsuario();
                }

            }
            catch (CorruptedDatabaseException ex)
            {
                //Mensaje
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡La base de datos no es consistente!','" + ex.MensajePersonalizado + "','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.MensajePersonalizado;
                bitacora.TipoDeObjeto = "Data Base";
                bitacora.IdentificadorDeObjeto = "AdministracionDePerfilesDeUsuarios - btnModificarUsuario";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "Administracion de Perfiles de Usuarios";
                bitacora.IdentificadorDeObjeto = "btnModificarUsuario";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        protected void ActualizarGvPermisosAsignadosUsuario()
        {
            usuario = (Usuario)Session["UsuarioSeleccionado"];
            gvPermisosAsignado.DataSource = null;
            //gvPermisosAsignado.SelectedIndex = -1;
            if (usuario != null && usuario.ListaPermisos != null) 
            {
                Session["ListaPermisosAsignadosUsuario"] = usuario.ListaPermisos;
                GvPermisosAsignadosUsuario.DataSource = usuario.ListaPermisos;
            }
            else
            {
                List<Permiso> permisos = new List<Permiso>();
                GvPermisosAsignadosUsuario.DataSource = permisos;
            }
            if (usuario != null)
            {
                if (usuario.TipoUsuario == "Empleado")
                {
                    btnAsignarPermisoUsuario.CssClass = "btn btn-secondary";
                    btnDesasignarPermisoUsuario.CssClass = "btn btn-secondary";
                }
                else
                {

                    btnAsignarPermisoUsuario.Attributes["disabled"] = "disabled";
                    btnDesasignarPermisoUsuario.Attributes["disabled"] = "disabled";
                }
            }
            GvPermisosAsignadosUsuario.ShowHeaderWhenEmpty = true;
            GvPermisosAsignadosUsuario.DataBind();
        }

        protected void ActualizarGvPermisosDisponiblesUsuario()
        {
            List<Permiso> vListaPermisos = (List<Permiso>)Session["ListaDePermisos"];
            Usuario usuario = (Usuario)Session["UsuarioSeleccionado"];
            if (usuario != null && usuario.ListaPermisos != null)
            {
                List<Permiso> vListaPermisosAsignadosUsuario = usuario.ListaPermisos;
                List<Permiso> vListaPermisosDisponiblesUsuario = new List<Permiso>();

                foreach (Permiso i in vListaPermisos)
                {
                    bool agregar = true;
                    foreach (Permiso j in vListaPermisosAsignadosUsuario)
                    {
                        if (i.Nombre == j.Nombre)
                        {
                            agregar = false;
                        }
                    }
                    if (agregar)
                    {
                        vListaPermisosDisponiblesUsuario.Add(i);
                    }
                }
                Session["ListaPermisosDisponiblesUsuario"] = vListaPermisosDisponiblesUsuario;
                //gvPermisosDisponiblesUsuario.DataSource = null;
                //gvPermisosDisponiblesUsuario.SelectedIndex = -1;
                gvPermisosDisponiblesUsuario.DataSource = vListaPermisosDisponiblesUsuario;
            }
            else
            {
                List<Permiso> permisos = new List<Permiso>();
                gvPermisosDisponiblesUsuario.DataSource = permisos;
            }
            gvPermisosDisponiblesUsuario.ShowHeaderWhenEmpty = true;
            gvPermisosDisponiblesUsuario.DataBind();
        }

        protected void gvPermisosAsignadoUsuario_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(GvPermisosAsignadosUsuario, "Select$" + e.Row.RowIndex);
            }
        }

        protected void gvPermisosAsignadoUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            GvPermisosAsignadosUsuario.AlternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            GvPermisosAsignadosUsuario.RowStyle.BackColor = System.Drawing.Color.FromArgb(245, 243, 240);
            ActualizarGvPermisosAsignadosUsuario();
            foreach (GridViewRow row in GvPermisosAsignadosUsuario.Rows)
            {
                if (row.RowIndex == GvPermisosAsignadosUsuario.SelectedIndex)
                {
                    row.BackColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.BorderColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
                    row.BorderStyle = BorderStyle.None;
                    row.Font.Bold = false;

                    List<Permiso> ListaPermisosAsignadoUsuario = (List<Permiso>)Session["ListaPermisosAsignadosUsuario"];
                    foreach (Permiso p in ListaPermisosAsignadoUsuario)
                    {
                        if (row.Cells[0].Text == p.Codigo)
                        {
                            Session["PermisoSeleccionadoAsignadoUsuario"] = p;
                        }
                    }
                }
            }
        }

        protected void gvPermisosDisponiblesUsuario_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvPermisosDisponiblesUsuario, "Select$" + e.Row.RowIndex);
            }
        }

        protected void gvPermisosDisponiblesUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvPermisosDisponiblesUsuario.AlternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            gvPermisosDisponiblesUsuario.RowStyle.BackColor = System.Drawing.Color.FromArgb(245, 243, 240);
            ActualizarGvPermisosDisponiblesUsuario();

            foreach (GridViewRow row in gvPermisosDisponiblesUsuario.Rows)
            {
                if (row.RowIndex == gvPermisosDisponiblesUsuario.SelectedIndex)
                {
                    row.BackColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.BorderColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
                    row.BorderStyle = BorderStyle.None;
                    row.Font.Bold = false;

                    List<Permiso> ListaPermisosDisponiblesUsuario = (List<Permiso>)Session["ListaPermisosDisponiblesUsuario"];
                    foreach (Permiso p in ListaPermisosDisponiblesUsuario)
                    {
                        if (row.Cells[0].Text == p.Codigo)
                        {
                            Session["PermisoSeleccionadoDisponibleUsuario"] = p;
                        }
                    }
                }
            }
        }

        protected void btnDesbloquear_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario_TEC usuario_TEC = new Usuario_TEC();
                if (txtUsuario.Text.Replace(" ", "").Trim() == "")
                {
                    usuario.Email = txtEmail.Text;
                }
                else
                {
                    usuario.NombreUsuario = txtUsuario.Text.Replace(" ", "").Trim();
                }
                usuario_TEC.Consulta(ref usuario);
                usuario.Bloqueado = false;
                usuario.IntentosPendientes = 3;
                Sesion sesion = (Sesion)Session["Sesion"];
                usuario_TEC.Modificacion(usuario, sesion.Usuario);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('Usuario desbloqueado!','El usuario ha sido desbloqueado.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Actualiza el Formulario
                Session["UsuarioSeleccionado"] = usuario;
                CambiarContextoUsuarioSeleccionado();
                ActualizarGvResultados(ref usuario);
            }
            catch (CorruptedDatabaseException ex)
            {
                //Mensaje
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡La base de datos no es consistente!','" + ex.MensajePersonalizado + "','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.MensajePersonalizado;
                bitacora.TipoDeObjeto = "Data Base";
                bitacora.IdentificadorDeObjeto = "btnDesbloquear_Click";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "swal('¡Se produjo un error!','Consulte con el administrador.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);

                //Bitacora
                Bitacora bitacora = new Bitacora();
                Sesion sesion = (Sesion)Session["Sesion"];
                Usuario usuarioSesion = sesion.Usuario;
                bitacora.CodigoUsuario = usuarioSesion.NombreUsuario;
                bitacora.CodigoBitacora = "0006";
                bitacora.Informacion = ex.Message;
                bitacora.TipoDeObjeto = "Administracion de Perfiles de Usuarios";
                bitacora.IdentificadorDeObjeto = "btnDesbloquear_Click";
                Bitacora_TEC bitacora_TEC = new Bitacora_TEC();
                bitacora_TEC.RegistrarEnBitacora(bitacora);
            }
        }

        protected void btnAsignarUsuario_Click(object sender, EventArgs e)
        {
            Permiso permiso = (Permiso)Session["PermisoSeleccionadoDisponibleUsuario"];
            gestorPermisos_TEC = new GestorPermisos_TEC();

            if (permiso != null)
            {
                ///Quita el permiso del listado de permisos disponibles.
                List<Permiso> ListaPermisosDisponiblesUsuario = (List<Permiso>)Session["ListaPermisosDisponiblesUsuario"];
                ListaPermisosDisponiblesUsuario.Remove(permiso);

                ///Agrega el permiso al usuario seleccionado.
                Usuario usuario = (Usuario)Session["UsuarioSeleccionado"];
                usuario.ListaPermisos.Add(permiso);

                ///Actualiza el perfil en la base de datos.
                gestorPermisos_TEC.AsignarPermisoUsuario(usuario, permiso);

                ///Actualiza los GridViews
                ActualizarGvPermisosAsignadosUsuario();
                ActualizarGvPermisosDisponiblesUsuario();
            }
        }

        protected void btnDesasignarUsuario_Click(object sender, EventArgs e)
        {
            Permiso permiso = (Permiso)Session["PermisoSeleccionadoAsignadoUsuario"];

            if (permiso != null)
            {
                ///Quita el permiso del listado de permisos disponibles.
                Usuario usuario = (Usuario)Session["UsuarioSeleccionado"];
                usuario.ListaPermisos.Remove(permiso);

                ///Agrega el permiso al perfil seleccionado.
                List<Permiso> ListaPermisosDisponibles = (List<Permiso>)Session["ListaPermisosDisponiblesUsuario"];
                ListaPermisosDisponibles.Add(permiso);

                ///Actualiza el perfil en la base de datos.
                GestorPermisos_TEC gestorPermisos_TEC = new GestorPermisos_TEC();
                gestorPermisos_TEC.DesasignarPermisoUsuario(usuario, permiso);

                ///Actualiza los GridViews
                ActualizarGvPermisosAsignadosUsuario();
                ActualizarGvPermisosDisponiblesUsuario();
            }
        }

        protected void btnHistorialBloqueado_Click(object sender, EventArgs e)
        {
            Response.Redirect("CambiosUsuario.aspx");
        }

        protected void btnHistorial_Click(object sender, EventArgs e)
        {
            Response.Redirect("CambiosUsuario.aspx");
        }

        // Valida el formato del CUIT.
        private bool mkf_validacuit(string mk_p_nro)
        {
            int mk_suma;
            bool mk_valido = false;
            mk_p_nro = mk_p_nro.Replace("-", "");
            bool IsNumeric = false;
            int result;
            if (int.TryParse(mk_p_nro, out result))
            {
                IsNumeric = true;
            }
            else
            {
                IsNumeric =false;
            }

            if (IsNumeric)
            {
                if (mk_p_nro.Length != 11)
                    mk_valido = false;
                else
                {
                    mk_suma = 0;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(0, 1)) * 5;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(1, 1)) * 4;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(2, 1)) * 3;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(3, 1)) * 2;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(4, 1)) * 7;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(5, 1)) * 6;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(6, 1)) * 5;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(7, 1)) * 4;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(8, 1)) * 3;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(9, 1)) * 2;
                    mk_suma += System.Convert.ToInt32(mk_p_nro.Substring(10, 1)) * 1;
                    if (Math.Round(mk_suma / (double)11, 0) == (mk_suma / (double)11))
                        mk_valido = true;
                    else
                        mk_valido = false;
                }
            }
            else
                mk_valido = false;
            return (mk_valido);
        }

        #endregion

        #region Permisos

        protected void CrearPerfil(object sender, EventArgs e)
        {
            
            if (txtModarlCrearPerfilNombre.Text == "" | txtModalCrearPerfilCodigo.Text == "")
            {
                //ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Faltan datos!', 'Complete el nombre del perfil.', 'error')</script>");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('Faltan datos!','Complete todos los campos para crear el perfil.','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
            }
            else
            {
                gestorPermisos_TEC = new GestorPermisos_TEC();
                bool codigoDisponible = true;
                List<Permiso> permisos = gestorPermisos_TEC.ConsultaTodos();
                string mensajeError = "";
                //Valida el codigo
                Permiso permisoCodigo = (permisos).Find(s => s.Codigo == txtModalCrearPerfilCodigo.Text);
                if(permisoCodigo != null)
                {
                    codigoDisponible = false;
                    mensajeError = "El código de perfil ingresado ya existe.";
                }
                //Valida el nombre
                Permiso permisoNombre = (permisos).Find(s => s.Nombre == txtModarlCrearPerfilNombre.Text);
                if (permisoNombre != null)
                {
                    codigoDisponible = false;
                    mensajeError = "El nombre del perfil ingresado ya existe.";
                }

                if (codigoDisponible)
                {
                    Familia Familia = new Familia();
                    Familia.Codigo = txtModalCrearPerfilCodigo.Text;
                    Familia.Nombre = txtModarlCrearPerfilNombre.Text;
                    gestorPermisos_TEC.Alta(ref Familia);
                    txtModalCrearPerfilCodigo.Text = "";
                    txtModarlCrearPerfilNombre.Text = "";
                    //ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Alta exitosa!', 'El perfil ha sido creado.', 'success');</script>");
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('Alta exitosa!','El perfil ha sido creado.','success').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
                    ActualizarDropDownListFamilias();
                    ActualizarListaDePermisos();
                    ActualizarGvPermisosDisponiblesUsuario();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('Campo repetido!','" + mensajeError + "','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
                }
            }
        }

        protected void EliminarPerfil(object sender, EventArgs e)
        {
            Familia vFamiliaSEG = (Familia)Session["FamiliaSeleccionada"];
            if (vFamiliaSEG == null)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('No seleccionó un perfil!', 'Complete el perfil.', 'error')</script>");
            }
            else
            {
                GestorPermisos_TEC GestorPermisos_TEC = new GestorPermisos_TEC();
                GestorPermisos_TEC.Baja(ref vFamiliaSEG);
                ClientScript.RegisterStartupScript(this.GetType(), "GrandeRodo", "<script> swal('Baja exitosa!', 'El perfil ha sido dado de baja.', 'success');</script>");
                ActualizarDropDownListFamilias();
            }
        }

        protected void ActualizarDropDownListFamilias()
        {
            ddlFamilias.DataSource = null;
            Permiso Familia = new Familia();
            permisos = gestorPermisos_TEC.ConsultaVarios(ref Familia);
            ddlFamilias.DataSource = permisos;
            ddlFamilias.DataValueField = "Nombre";
            ddlFamilias.DataBind();
            Session.Add("ListaDeFamilias", permisos);
            SeleccionarFamilia();
        }

        protected void ActualizarListaDePermisos()
        {
            List<Permiso> ListaDePermisos = new List<Permiso>();
            gestorPermisos_TEC = new GestorPermisos_TEC();
            ListaDePermisos = gestorPermisos_TEC.ConsultaTodos();
            Session.Add("ListaDePermisos", ListaDePermisos);
        }

        protected void SeleccionarFamilia()
        {
            foreach (Familia vFamilia in permisos)
            {
                if (vFamilia.Nombre == ddlFamilias.SelectedValue)
                {
                    Session.Add("FamiliaSeleccionada", vFamilia);
                }
            }
            ActualizarGridViewPermisosAsignados();
            ActualizarGridViewPermisosDisponibles();
        }

        protected void ActualizarGridViewPermisosAsignados()
        {
            Familia vFamilia = (Familia)Session["FamiliaSeleccionada"];
            gvPermisosAsignado.DataSource = null;
            //gvPermisosAsignado.SelectedIndex = -1;
            Session["ListaPermisosAsignados"] = vFamilia.ListaHijos;
            gvPermisosAsignado.DataSource = vFamilia.ListaHijos;
            gvPermisosAsignado.ShowHeaderWhenEmpty = true;
            gvPermisosAsignado.DataBind();
        }

        protected void ActualizarGridViewPermisosDisponibles()
        {
            List<Permiso> vListaPermisos = (List<Permiso>)Session["ListaDePermisos"];
            Familia vfamilia = (Familia)Session["FamiliaSeleccionada"];
            List<Permiso> vListaPermisosAsignados = vfamilia.ListaHijos;
            List<Permiso> vListaPermisosDisponibles = new List<Permiso>();

            foreach (Permiso i in vListaPermisos)
            {
                bool agregar = true;
                foreach (Permiso j in vListaPermisosAsignados)
                {
                    if (i.Nombre == j.Nombre)
                    {
                        agregar = false;
                    }
                }

                Permiso permisoFamiliaSeleccionada = (Familia)Session["FamiliaSeleccionada"];
                if (i.Nombre == permisoFamiliaSeleccionada.Nombre)
                {
                    agregar = false;
                }

                if (agregar)
                {
                    vListaPermisosDisponibles.Add(i);
                }
            }
            Session["ListaPermisosDisponibles"] = vListaPermisosDisponibles;
            gvPermisosDisponibles.DataSource = null;
            //gvPermisosDisponibles.SelectedIndex = -1;
            gvPermisosDisponibles.DataSource = vListaPermisosDisponibles;
            gvPermisosDisponibles.ShowHeaderWhenEmpty = true;
            gvPermisosDisponibles.DataBind();
        }

        protected void ddlFamilias_SelectedIndexChanged(object sender, EventArgs e)
        {
            permisos = (List < Permiso >)Session["ListaDeFamilias"];
            foreach (Familia i in permisos)
            {
                if (i.Nombre == ddlFamilias.SelectedItem.Text)
                {
                    Session["FamiliaSeleccionada"] = i;
                }
            }
            ActualizarGridViewPermisosAsignados();
            ActualizarGridViewPermisosDisponibles();
        }

        protected void GvPermisosAsignado_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvPermisosAsignado, "Select$" + e.Row.RowIndex);
            }
        }

        protected void GvPermisosAsignado_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvPermisosAsignado.AlternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            gvPermisosAsignado.RowStyle.BackColor = System.Drawing.Color.FromArgb(245, 243, 240);
            ActualizarGridViewPermisosAsignados();

            foreach (GridViewRow row in gvPermisosAsignado.Rows)
            {
                if (row.RowIndex == gvPermisosAsignado.SelectedIndex)
                {
                    row.BackColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.BorderColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
                    row.BorderStyle = BorderStyle.None;
                    row.Font.Bold = false;

                    List<Permiso> ListaPermisosAsignado = (List<Permiso>)Session["ListaPermisosAsignados"];
                    foreach (Permiso p in ListaPermisosAsignado)
                    {
                        if (row.Cells[0].Text == p.Codigo)
                        {
                            Session["PermisoSeleccionadoAsignado"] = p;
                        }
                    }
                }
            }
        }
        
        protected void GvPermisosDisponibles_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(gvPermisosDisponibles, "Select$" + e.Row.RowIndex);
            }
        }

        protected void GvPermisosDisponibles_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvPermisosDisponibles.AlternatingRowStyle.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            gvPermisosDisponibles.RowStyle.BackColor = System.Drawing.Color.FromArgb(245, 243, 240);
            ActualizarGridViewPermisosDisponibles();

            foreach (GridViewRow row in gvPermisosDisponibles.Rows)
            {
                if (row.RowIndex == gvPermisosDisponibles.SelectedIndex)
                {
                    row.BackColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.BorderColor = System.Drawing.Color.FromArgb(240, 211, 199);
                    row.ForeColor = System.Drawing.Color.FromArgb(0, 0, 0);
                    row.BorderStyle = BorderStyle.None;
                    row.Font.Bold = false;

                    List<Permiso> ListaPermisosDisponibles = (List<Permiso>)Session["ListaPermisosDisponibles"];
                    foreach (Permiso p in ListaPermisosDisponibles)
                    {
                        if (row.Cells[0].Text == p.Codigo)
                        {
                            Session["PermisoSeleccionadoDisponible"] = p;
                        }
                    }
                }
            }
        }

        protected void BtnAsignar_Click(object sender, EventArgs e)
        {
            Permiso permiso = (Permiso)Session["PermisoSeleccionadoDisponible"];
            Familia familiaSeleccionada = (Familia)Session["FamiliaSeleccionada"];
            GestorPermisos_TEC gestorPermisos_TEC = new GestorPermisos_TEC();
            bool permisoCiclico = false;
            if (permiso.EsPerfil)
            {
                Familia familiaAsignar = (Familia)permiso;
                if (permiso != null)
                {
                    //Validacion de asignaciones ciclicas
                    permisoCiclico = familiaAsignar.EsValido(familiaSeleccionada.Nombre);                    
                }
            }

            if (permisoCiclico)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal('No se permiten permisos cíclicos!','El permiso a asignar ya tiene asignada a la familia seleccionada.','error').then((value) => { window.location ='AdministracionDePerfilesDeUsuarios.aspx'; });", true);
            }
            else
            {
                ///Quita el permiso del listado de permisos disponibles.
                List<Permiso> ListaPermisosDisponibles = (List<Permiso>)Session["ListaPermisosDisponibles"];
                ListaPermisosDisponibles.Remove(permiso);

                ///Agrega el permiso al perfil seleccionado.
                familiaSeleccionada.AgregarHijo(ref permiso);

                ///Actualiza el perfil en la base de datos.
                gestorPermisos_TEC.AsignarPermisoPerfil(familiaSeleccionada, permiso);

                Session["PermisoSeleccionadoDisponible"] = permiso;
                Session["FamiliaSeleccionada"] = familiaSeleccionada;


                ///Actualiza los GridViews
                ActualizarListaDePermisos();
                ActualizarGridViewPermisosAsignados();
                ActualizarGridViewPermisosDisponibles();
            }

        }

        protected void btnDesasignar_Click(object sender, EventArgs e)
        {
            Permiso permiso = (Permiso)Session["PermisoSeleccionadoAsignado"];

            if (permiso != null)
            {
                ///Quita el permiso del listado de permisos disponibles.
                Familia familia = (Familia)Session["FamiliaSeleccionada"];
                familia.QuitarHijo(ref permiso);

                ///Agrega el permiso al perfil seleccionado.
                List<Permiso> ListaPermisosDisponibles = (List<Permiso>)Session["ListaPermisosDisponibles"];
                ListaPermisosDisponibles.Add(permiso);

                ///Actualiza el perfil en la base de datos.
                GestorPermisos_TEC gestorPermisos_TEC = new GestorPermisos_TEC();
                gestorPermisos_TEC.DesasignarPermisoPerfil(familia, permiso);

                ///Actualiza los GridViews
                ActualizarListaDePermisos();
                ActualizarGridViewPermisosAsignados();
                ActualizarGridViewPermisosDisponibles();
            }
        }

        #endregion

    }

}