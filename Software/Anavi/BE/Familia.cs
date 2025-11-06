using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public class Familia : Permiso
    {
        private List<Permiso> _ListaHijos;

        public List<Permiso> ListaHijos
        {
            get
            {
                return _ListaHijos;
            }
            set
            {
                _ListaHijos = value;
            }
        }

        public override void AgregarHijo(ref Permiso pNuevoHijo)
        {
            if (!PermisoAsignado(pNuevoHijo))
            {
                this.ListaHijos.Add(pNuevoHijo);
            }
        }

        public override bool EsValido(string pNombre)
        {
            bool vEsValido = false;
            foreach (Permiso vPermiso in this.ListaHijos)
            {
                if (vPermiso.EsValido(pNombre))
                {
                    vEsValido = true;
                }
            }
            if (pNombre == this.Nombre)
            {
                vEsValido = true;
            }
            return vEsValido;
        }

        public override List<Permiso> ListarHijos()
        {
            return this.ListaHijos;
        }

        public override void QuitarHijo(ref Permiso pHijoAQuitar)
        {
            this.ListaHijos.Remove(pHijoAQuitar);
        }

        public override bool TieneHijos()
        {
            if (!(this.ListaHijos == null))
            {
                if (this.ListaHijos.Count > 0)
                    return true;
                else
                    return false;
            }
            else
                return false;
        }

        public Familia()
        {
            this.EsPerfil = true;
        }

        public Familia(string pCodigo, string pNombre)
        {
            this.Codigo = pCodigo;
            this.Nombre = pNombre;
            this.EsPerfil = true;
        }

        public bool PermisoAsignado(Permiso vPermiso)
        {
            bool resultado = false;
            if (vPermiso.Codigo == this.Codigo) { 
                resultado = true;
            }
            if (!(this.ListaHijos == null))
            {
                foreach (Permiso vHijo in this.ListaHijos)
                {
                    if (vPermiso.Codigo == vHijo.Codigo) { 
                        resultado = true;
                    }
                }
            }
            return resultado;
        }
    
    }
}
