using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public class Usuario
    {
        public int ID { get; set; }
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
        public string NuevaPassword { get; set; }
        public string RazonSocial { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string DNI { get; set; }
        public string Sexo { get; set; }
        public string Telefono { get; set; }
        public string CUIT { get; set; }
        public string Domicilio { get; set; }
        public string TipoUsuario { get; set; }
        public DateTime FechaAlta { get; set; }
        public int IntentosPendientes { get; set; }
        public Boolean Bloqueado { get; set; }
        public Boolean Habilitado { get; set; }
        public Boolean EmailCheck { get; set; }
        public string DigitoVH { get; set; }
        public double Latitud { get; set; }
        public double Longitud { get; set; }
        public Imagen Imagen { get; set; }
        public double PromedioPuntaje { get; set; }
        public Usuario()
        {
            Habilitado = true;
        }
        public Usuario(int pID, string pNombreUsuario, string pPassword, string pNuevaPassword, string pNombre, string pApellido, string pEmail, string pDNI, string pSexo, string pTelefono, string pCUIT, string pDomicilio, string pTipoUsuario, DateTime pFechaAlta, int pIntentosPendientes, bool pBloqueado, bool pHablitidado)
        {
            ID = pID;
            NombreUsuario = pNombreUsuario;
            Password = pPassword;
            NuevaPassword = pNuevaPassword;
            Nombre = pNombre;
            Apellido = pApellido;
            Email = pEmail;
            DNI = pDNI;
            Sexo = pSexo;
            Telefono = pTelefono;
            CUIT = pCUIT;
            Domicilio = pDomicilio;
            TipoUsuario = pTipoUsuario;
            FechaAlta = pFechaAlta;
            IntentosPendientes = pIntentosPendientes;
            Bloqueado = pBloqueado;
            Habilitado = pHablitidado;
        }
        public Usuario(int pID, string pNombreUsuario, string pPassword, string pNuevaPassword, string pNombre, string pApellido, string pEmail, string pDNI, string pSexo, string pTelefono, string pCUIT, string pDomicilio, string pTipoUsuario, DateTime pFechaAlta, int pIntentosPendientes, bool pBloqueado, bool pHablitidado, string pDVH)
        {
            ID = pID;
            NombreUsuario = pNombreUsuario;
            Password = pPassword;
            NuevaPassword = pNuevaPassword;
            Nombre = pNombre;
            Apellido = pApellido;
            Email = pEmail;
            DNI = pDNI;
            Sexo = pSexo;
            Telefono = pTelefono;
            CUIT = pCUIT;
            Domicilio = pDomicilio;
            TipoUsuario = pTipoUsuario;
            FechaAlta = pFechaAlta;
            IntentosPendientes = pIntentosPendientes;
            Bloqueado = pBloqueado;
            Habilitado = pHablitidado;
            DigitoVH = pDVH;
        }
        public Usuario(int pID, string pNombreUsuario, string pPassword, string pNuevaPassword, string pNombre, string pApellido, string pEmail, string pDNI, string pSexo, string pTelefono, string pCUIT, string pDomicilio, string pTipoUsuario, DateTime pFechaAlta, int pIntentosPendientes, bool pBloqueado, bool pHablitidado, bool pEmailCheck, string pDVH)
        {
            ID = pID;
            NombreUsuario = pNombreUsuario;
            Password = pPassword;
            NuevaPassword = pNuevaPassword;
            Nombre = pNombre;
            Apellido = pApellido;
            Email = pEmail;
            DNI = pDNI;
            Sexo = pSexo;
            Telefono = pTelefono;
            CUIT = pCUIT;
            Domicilio = pDomicilio;
            TipoUsuario = pTipoUsuario;
            FechaAlta = pFechaAlta;
            IntentosPendientes = pIntentosPendientes;
            Bloqueado = pBloqueado;
            Habilitado = pHablitidado;
            EmailCheck = true;
            DigitoVH = pDVH;
        }
        public Usuario(int pID, string pNombreUsuario, string pPassword, string pNuevaPassword, string pNombre, string pApellido, string pEmail, string pDNI, string pSexo, string pTelefono, string pCUIT, string pDomicilio, string pTipoUsuario, DateTime pFechaAlta, int pIntentosPendientes, bool pBloqueado, bool pHablitidado, bool pEmailCheck, string pDVH, double pLatitud, double pLongitud)
        {
            ID = pID;
            NombreUsuario = pNombreUsuario;
            Password = pPassword;
            NuevaPassword = pNuevaPassword;
            Nombre = pNombre;
            Apellido = pApellido;
            Email = pEmail;
            DNI = pDNI;
            Sexo = pSexo;
            Telefono = pTelefono;
            CUIT = pCUIT;
            Domicilio = pDomicilio;
            TipoUsuario = pTipoUsuario;
            FechaAlta = pFechaAlta;
            IntentosPendientes = pIntentosPendientes;
            Bloqueado = pBloqueado;
            Habilitado = pHablitidado;
            EmailCheck = true;
            DigitoVH = pDVH;
            Latitud = pLatitud;
            Longitud = pLongitud;
        }
        public Usuario(int pID, string pNombreUsuario, string pPassword, string pNuevaPassword, string pNombre, string pApellido, string pEmail, string pDNI, string pSexo, string pTelefono, string pCUIT, string pDomicilio, string pTipoUsuario, DateTime pFechaAlta, int pIntentosPendientes, bool pBloqueado, bool pHablitidado, bool pEmailCheck, string pDVH, double pLatitud, double pLongitud, string pRazonSocial)
        {
            ID = pID;
            NombreUsuario = pNombreUsuario;
            Password = pPassword;
            NuevaPassword = pNuevaPassword;
            Nombre = pNombre;
            Apellido = pApellido;
            Email = pEmail;
            DNI = pDNI;
            Sexo = pSexo;
            Telefono = pTelefono;
            CUIT = pCUIT;
            Domicilio = pDomicilio;
            TipoUsuario = pTipoUsuario;
            FechaAlta = pFechaAlta;
            IntentosPendientes = pIntentosPendientes;
            Bloqueado = pBloqueado;
            Habilitado = pHablitidado;
            EmailCheck = true;
            DigitoVH = pDVH;
            Latitud = pLatitud;
            Longitud = pLongitud;
            if (pTipoUsuario == "Empleado")
            {
                RazonSocial = "Anavi Eventos";
            }
            else
            {
                RazonSocial = pRazonSocial;
            }
        }

        private List<Permiso> _ListaPermisos;
        public List<Permiso> ListaPermisos
        {
            get
            {
                return _ListaPermisos;
            }
            set
            {
                _ListaPermisos = value;
            }
        }

        private List<Calificacion> _ListaCalificacion;
        public List<Calificacion> ListaCalificacion
        {
            get
            {
                return _ListaCalificacion;
            }
            set
            {
                _ListaCalificacion = value;
            }
        }

    }

}
