using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
   public class UsuarioBitacora: Usuario
   {
        public int ID_Bitacora { get; set; }

        public string UsuarioRegistrador { get; set; }

        public DateTime FechaDeRegistro { get; set; }

        public UsuarioBitacora() { }

        public UsuarioBitacora(ref Usuario usuario, ref Usuario usuarioSesion)
        {
            this.ID = usuario.ID;
            this.NombreUsuario = usuario.NombreUsuario;
            this.Password = usuario.Password;
            this.NuevaPassword = usuario.NuevaPassword;
            this.Nombre = usuario.Nombre;
            this.Apellido = usuario.Apellido;
            this.Email = usuario.Email;
            this.DNI = usuario.DNI;
            this.Sexo = usuario.Sexo;
            this.Telefono = usuario.Telefono;
            this.CUIT = usuario.CUIT;
            this.Domicilio = usuario.Domicilio;
            this.TipoUsuario = usuario.TipoUsuario;
            this.FechaAlta = usuario.FechaAlta;
            this.IntentosPendientes = usuario.IntentosPendientes;
            this.Bloqueado = usuario.Bloqueado;
            this.Habilitado = usuario.Habilitado;
            this.EmailCheck = usuario.EmailCheck;
            this.RazonSocial = usuario.RazonSocial;
            if (usuarioSesion.Email == null)
            {
                this.UsuarioRegistrador = "Generado por el sistema.";
            }
            else
            {
                this.UsuarioRegistrador = usuarioSesion.Email;
            }
            if (usuarioSesion.NombreUsuario.Trim() != "")
            {
                if (this.UsuarioRegistrador.Trim() == "")
                {
                    this.UsuarioRegistrador += usuarioSesion.NombreUsuario;
                }
                else
                {
                    this.UsuarioRegistrador += " - " + usuarioSesion.NombreUsuario;
                }
            }
            
        }

    }

}
