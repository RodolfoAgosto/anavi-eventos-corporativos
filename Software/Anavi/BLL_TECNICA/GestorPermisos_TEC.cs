using System;
using System.Collections.Generic;
using System.Text;
using DAL;
using BE;

namespace BLL_TECNICA
{
    public class GestorPermisos_TEC
    {
        private Permiso_DAL vPermisoDAL = new Permiso_DAL();

        public void Alta(ref Familia pFamilia)
        {
            vPermisoDAL.Alta(ref pFamilia);
        }

        public void Baja(ref Familia pPermiso)
        {
            vPermisoDAL.Baja(ref pPermiso);
        }

        public void Consulta(ref Permiso pPermiso)
        {
        }

        public List<Permiso> ConsultaIncremental(ref object pPermiso)
        {
            return null;
        }

        public List<Permiso> ConsultaRango(ref Permiso pPermiso1, ref Permiso pPermiso2)
        {
            return null;
        }

        public List<Permiso> ConsultaVarios(ref Permiso pPermiso)
        {
            return vPermisoDAL.ConsultaVarios(ref pPermiso);
        }

        public List<Permiso> ConsultaVarios(ref Usuario pUsuario)
        {
            return vPermisoDAL.ConsultaVarios(ref pUsuario);
        }

        public List<Permiso> ConsultaTodos()
        {
            return vPermisoDAL.ConsultaTodos();
        }

        public void Modificacion(ref Permiso pPermiso)
        {
            try
            {
                vPermisoDAL.Modificacion(ref pPermiso);
                vPermisoDAL.EliminarHijos(ref pPermiso);
                if (pPermiso.TieneHijos())
                {
                    foreach (Permiso unPermiso in pPermiso.ListarHijos())
                        vPermisoDAL.AgregarHijo( pPermiso.Codigo, unPermiso.Codigo);
                }
            }
            catch (Exception )
            {
            }
        }

        public void AsignarPermisoUsuario(Usuario pUsuario, Permiso pPermiso)
        {
            Permiso_DAL vPermisoDAL = new Permiso_DAL();
            vPermisoDAL.AsignarPermisoAUsuario(pUsuario.ID, pPermiso.Codigo);
            //*Bitacora vBitacora = new Bitacora();
            /*vBitacora.CodigoUsuario = Sesion.SesionActual.UsuarioSEG.Codigo;
            vBitacora.CodigoBitacora = "0001";
            vBitacora.Informacion = "Se le asigno el permiso " + pPermiso.Nombre + "(" + pPermiso.Codigo + ") al usuario " + pUsuario.Codigo;
            vBitacora.TiporDeObjeto = "Usuario";
            vBitacora.IdentificadorDeObjeto = pUsuario.Codigo;
            RegistrarEnBitacora(vBitacora);*/
        }

        public void DesasignarPermisoUsuario(Usuario pUsuario, Permiso pPermiso)
        {
            Permiso_DAL vPermisoDAL = new Permiso_DAL();
            vPermisoDAL.DesasignarPermisoAUsuario(pUsuario.ID, pPermiso.Codigo);
            /*Bitacora vBitacora = new Bitacora();
            vBitacora.CodigoUsuario = Sesion.SesionActual.UsuarioSEG.Codigo;
            vBitacora.CodigoBitacora = "0002";
            vBitacora.Informacion = "Se le quito el permiso " + pPermiso.Nombre + "(" + pPermiso.Codigo + ") al usuario " + pUsuario.Codigo;
            vBitacora.TiporDeObjeto = "Usuario";
            vBitacora.IdentificadorDeObjeto = pUsuario.Codigo;
            RegistrarEnBitacora(vBitacora);*/
        }

        public void AsignarPermisoPerfil(Permiso pPerfil, Permiso pPermiso)
        {
            Permiso_DAL vPermisoDAL = new Permiso_DAL();
            vPermisoDAL.AgregarHijo(pPerfil.Codigo, pPermiso.Codigo);
            //*Bitacora vBitacora = new Bitacora();
            /*vBitacora.CodigoUsuario = Sesion.SesionActual.UsuarioSEG.Codigo;
            vBitacora.CodigoBitacora = "0001";
            vBitacora.Informacion = "Se le asigno el permiso " + pPermiso.Nombre + "(" + pPermiso.Codigo + ") al usuario " + pUsuario.Codigo;
            vBitacora.TiporDeObjeto = "Usuario";
            vBitacora.IdentificadorDeObjeto = pUsuario.Codigo;
            RegistrarEnBitacora(vBitacora);*/
        }

        public void DesasignarPermisoPerfil(Permiso pPerfil, Permiso pPermiso)
        {
            Permiso_DAL vPermisoDAL = new Permiso_DAL();
            vPermisoDAL.QuitarHijo(pPerfil.Codigo, pPermiso.Codigo);
            //*Bitacora vBitacora = new Bitacora();
            /*vBitacora.CodigoUsuario = Sesion.SesionActual.UsuarioSEG.Codigo;
            vBitacora.CodigoBitacora = "0001";
            vBitacora.Informacion = "Se le asigno el permiso " + pPermiso.Nombre + "(" + pPermiso.Codigo + ") al usuario " + pUsuario.Codigo;
            vBitacora.TiporDeObjeto = "Usuario";
            vBitacora.IdentificadorDeObjeto = pUsuario.Codigo;
            RegistrarEnBitacora(vBitacora);*/
        }
        
        /*        private void RegistrarEnBitacora(Bitacora pBitacora)
                {
                    Bitacora_TEC vBitacoraTEC = new Bitacora_TEC();
                    vBitacoraTEC.RegistrarEnBitacora(pBitacora);
                }*/
    }

}
