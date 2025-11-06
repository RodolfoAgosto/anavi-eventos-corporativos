using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public class Patente : Permiso
    {

        public override void AgregarHijo(ref Permiso pNuevoHijo)
        {
        }

        public override bool EsValido(string pNombre)
        {
            if (pNombre == this.Nombre)
                return true;
            else
                return false;
        }

        public override List<Permiso> ListarHijos()
        {
            return null;
        }

        public override void QuitarHijo(ref Permiso pHijoAQuitar)
        {
        }

        public override bool TieneHijos()
        {
            return false;
        }

        public Patente()
        {
            this.EsPerfil = false;
        }

        public Patente(string pCodigo, string pNombre)
        {
            this.Codigo = pCodigo;
            this.Nombre = pNombre;
            this.EsPerfil = false;
        }
    }

}
