using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public abstract class Permiso
    {
        public string Codigo { get; set; }

        public string Nombre { get; set; }

        public Boolean EsPerfil { get; set; }

        public abstract void AgregarHijo(ref Permiso pNuevoHijo);

        public abstract void QuitarHijo(ref Permiso pHijoAQuitar);

        public abstract bool EsValido(string pNombre);

        public abstract List<Permiso> ListarHijos();

        public abstract bool TieneHijos();
    }

}
