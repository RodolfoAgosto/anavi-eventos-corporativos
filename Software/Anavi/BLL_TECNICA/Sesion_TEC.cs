using System;
using System.Collections.Generic;
using System.Text;
using BE;

namespace BLL_TECNICA
{
    public class Sesion_TEC
    {
        public bool VerificarIntegridad { get; set; }

        public Sesion_TEC()
        {
            this.VerificarIntegridad = true;
        }

        public Sesion SesionSEG { get; set; }

        #region "Crear Usuario";

        public Boolean CrearUsuarioExterno(string pEmail, string pPassword, string pTipoUsuario)
        {
            try
            {                
                Usuario vUsuario = new Usuario();
                Usuario_TEC vUsuario_TEC = new Usuario_TEC();
                vUsuario_TEC.VerificarIntegridad = this.VerificarIntegridad;
                vUsuario.Email = pEmail;
                pPassword = GestorCriptografia_TEC.Hash(pPassword);                
                vUsuario.Password = pPassword;
                vUsuario.TipoUsuario = pTipoUsuario;
                vUsuario.Bloqueado = false;
                vUsuario.Habilitado = true;
                vUsuario.EmailCheck = false;
                Usuario usuario = new Usuario();
                usuario.NombreUsuario = "Usuario Externo";
                vUsuario_TEC.Alta(vUsuario, usuario);
                GenerarPasswordDeValidacion(ref vUsuario);

                return true;
            }
            catch (Exception ex)
            {
                string mensaje = ex.Message;
                return false;
                throw;
            }
        }

        #endregion

        #region "Inicio de Sesion";

        public RespuestaAcceso IniciarSesionNombreUsuario(string pNombreUsuario, string pPassword)
        {
            string vPassword = pPassword;
            Usuario vUsuarioSEG = new Usuario
            {
                NombreUsuario = pNombreUsuario
            };
            return IniciarSesion(ref vUsuarioSEG, vPassword);
        }

        public RespuestaAcceso IniciarSesionEmail(string pEmail, string pPassword)
        {
            string vPassword = pPassword;
            Usuario vUsuarioSEG = new Usuario
            {
                Email = pEmail
            };
            return IniciarSesion(ref vUsuarioSEG, vPassword);
        }

        private RespuestaAcceso IniciarSesion(ref Usuario pUsuarioSEG, string pPassword)
        {
            pPassword = GestorCriptografia_TEC.Hash(pPassword);
            Usuario vUsuarioSEG = pUsuarioSEG;
            Usuario_TEC vUsuarioTEC = new Usuario_TEC();
            vUsuarioTEC.VerificarIntegridad = this.VerificarIntegridad;
            vUsuarioTEC.Consulta(ref vUsuarioSEG);
            if (Convert.ToString(vUsuarioSEG.ID) == "0")
                return RespuestaAcceso.UsuarioInexistente;
            else if (pUsuarioSEG.Bloqueado == true)
                return RespuestaAcceso.UsuarioBloqueado;
            else if (pUsuarioSEG.Habilitado == false)
                return RespuestaAcceso.UsuarioDeshabilitado;
            else
            {
                if (vUsuarioSEG.EmailCheck)
                {
                    if (pPassword == vUsuarioSEG.Password)
                    {
                        vUsuarioSEG.IntentosPendientes = 3;
                        vUsuarioTEC.Modificacion(ref vUsuarioSEG);
                        return RespuestaAcceso.AccesoValido;
                    }
                    else if (vUsuarioSEG.IntentosPendientes == 1)
                    {
                        vUsuarioSEG.IntentosPendientes = 3;
                        vUsuarioSEG.Bloqueado = true;
                        vUsuarioTEC.Modificacion(ref vUsuarioSEG);
                        return RespuestaAcceso.UsuarioBloqueado;
                    }
                    else
                    {
                        vUsuarioSEG.IntentosPendientes = vUsuarioSEG.IntentosPendientes - 1;
                        vUsuarioTEC.Modificacion(ref vUsuarioSEG);
                        return RespuestaAcceso.Reintentar;
                    }
                }
                else
                {
                    if (pPassword == vUsuarioSEG.Password) 
                    {
                        vUsuarioSEG.IntentosPendientes = 3;
                        vUsuarioSEG.EmailCheck = true;
                        vUsuarioTEC.Modificacion(ref vUsuarioSEG);
                        return RespuestaAcceso.AccesoValido;
                    }
                    else if (pPassword == vUsuarioSEG.NuevaPassword)
                    {
                        vUsuarioSEG.IntentosPendientes = 3;
                        vUsuarioTEC.Modificacion(ref vUsuarioSEG);
                        return RespuestaAcceso.AccesoValidoMail;
                    }
                    else if (vUsuarioSEG.IntentosPendientes == 1)
                    {
                        vUsuarioSEG.IntentosPendientes = 3;
                        vUsuarioSEG.Bloqueado = true;
                        vUsuarioTEC.Modificacion(ref vUsuarioSEG);
                        return RespuestaAcceso.UsuarioBloqueado;
                    }
                    else
                    {
                        vUsuarioSEG.IntentosPendientes = vUsuarioSEG.IntentosPendientes - 1;
                        vUsuarioTEC.Modificacion(ref vUsuarioSEG);
                        return RespuestaAcceso.Reintentar;
                    }
                }
            }
        }

        #endregion

        #region Cerrar Sesion

        public void CerrarSesion(ref Usuario usuario)
        {
            Bitacora vBitacora = new Bitacora
            {
                CodigoUsuario = usuario.NombreUsuario,
                CodigoBitacora = "0005",
                Informacion = "El usuario " + usuario.NombreUsuario + " - " + usuario.Nombre + " " + usuario.Apellido + " ha cerrado una sesión.",
                TipoDeObjeto = "Sesion",
                IdentificadorDeObjeto = usuario.NombreUsuario
            };
            if (usuario.NombreUsuario == null)
            {
                vBitacora.Informacion = "El usuario " + usuario.Email + " ha cerrado una sesión.";
                vBitacora.IdentificadorDeObjeto = usuario.Email;
            }
            Bitacora_TEC vBitacoraTEC = new Bitacora_TEC();
            vBitacoraTEC.RegistrarEnBitacora(vBitacora);            
        }

        #endregion

        #region "Generar Password";

        public RespuestaGenerarPassword GenerarPasswordNombreUsuario(string pNombreUsuario)
        {
            Usuario vUsuarioSEG = new Usuario
            {
                NombreUsuario = pNombreUsuario
            };
            return GenerarPassword(ref vUsuarioSEG);
        }

        public RespuestaGenerarPassword GenerarPasswordEmail(string pEmail)
        {
            Usuario vUsuarioSEG = new Usuario
            {
                Email = pEmail
            };
            return GenerarPassword(ref vUsuarioSEG);
        }

        private RespuestaGenerarPassword GenerarPassword(ref Usuario pUsuarioSEG)
        {
            Usuario vUsuarioSEG = pUsuarioSEG;
            Usuario_TEC vUsuarioTEC = new Usuario_TEC();
            vUsuarioTEC.VerificarIntegridad = this.VerificarIntegridad;
            vUsuarioTEC.Consulta(ref vUsuarioSEG);
            if (vUsuarioSEG.ID == 0)
                return RespuestaGenerarPassword.UsuarioInexistente;
            else if (pUsuarioSEG.Habilitado == false)
                return RespuestaGenerarPassword.UsuarioDeshabilitado;
            else
            {
                Random rdn = new Random();
                string caracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890%$#@";
                int longitud = caracteres.Length;
                char letra;
                int longitudContrasenia = 10;
                string contraseniaAleatoria = string.Empty;
                for (int i = 0; i < longitudContrasenia; i++)
                {
                    letra = caracteres[rdn.Next(longitud)];
                    contraseniaAleatoria += letra.ToString();
                }
                pUsuarioSEG.NuevaPassword = contraseniaAleatoria;
                string vMensaje;
                if(pUsuarioSEG.NombreUsuario.Trim() == "")
                {
                    vMensaje = "Tu mail de acceso es: " + pUsuarioSEG.Email + " - Tu contraseña provisoria es:" + pUsuarioSEG.NuevaPassword;
                }
                else
                {
                   vMensaje = "Tu usuario es:" + pUsuarioSEG.NombreUsuario + " - Tu contraseña provisoria es:" + pUsuarioSEG.NuevaPassword;
                }
                MasterMailServer vMasterMailServer = new MasterMailServer();
                vMasterMailServer.EnviarMail("anavieventos@gmail.com", vUsuarioSEG.Email, "wbtmhfcoapagzhmb", "Restablecimiento de la contraseña de la cuenta AnaviEventos", vMensaje);
                pUsuarioSEG.NuevaPassword = GestorCriptografia_TEC.Hash(pUsuarioSEG.NuevaPassword);
                vUsuarioSEG.Bloqueado = false;
                vUsuarioSEG.EmailCheck = false;
                vUsuarioSEG.IntentosPendientes = 3;
                vUsuarioTEC.Modificacion(ref vUsuarioSEG);
                return RespuestaGenerarPassword.PasswordGenerada;
            }
        }

        private void GenerarPasswordDeValidacion(ref Usuario pUsuarioSEG)
        {
            Usuario vUsuarioSEG = pUsuarioSEG;
            Usuario_TEC vUsuarioTEC = new Usuario_TEC();
            vUsuarioTEC.VerificarIntegridad = this.VerificarIntegridad;
            vUsuarioTEC.Consulta(ref vUsuarioSEG);
            Random rdn = new Random();
            string caracteres = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890%$#@";
            int longitud = caracteres.Length;
            char letra;
            int longitudContrasenia = 10;
            string contraseniaAleatoria = string.Empty;
            for (int i = 0; i < longitudContrasenia; i++)
            {
                letra = caracteres[rdn.Next(longitud)];
                contraseniaAleatoria += letra.ToString();
            }
            pUsuarioSEG.NuevaPassword = contraseniaAleatoria;
            string vMensaje = "En tu primer ingreso debes utilizar tu correo y la siguiente contraseña:" + pUsuarioSEG.NuevaPassword;
            MasterMailServer vMasterMailServer = new MasterMailServer();
            vMasterMailServer.EnviarMail("anavieventos@gmail.com", vUsuarioSEG.Email, "wbtmhfcoapagzhmb", "Te damos la bienvenida. Confirma tu dirección de correo electrónico.", vMensaje);
            pUsuarioSEG.NuevaPassword = GestorCriptografia_TEC.Hash(pUsuarioSEG.NuevaPassword); 
            vUsuarioTEC.Modificacion(ref vUsuarioSEG);
        }

        #endregion

        public bool Validar(string pNombrePermiso, Sesion sesion)
        {
            bool vEsValido = false;
            foreach (Permiso vPermiso in sesion.Usuario.ListaPermisos)
            {
                if (!vEsValido)
                {
                    vEsValido = vPermiso.EsValido(pNombrePermiso);
                }
            }
            return vEsValido;
        }

    }
}

    

