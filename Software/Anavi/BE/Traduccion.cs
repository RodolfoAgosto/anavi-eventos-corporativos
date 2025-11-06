using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public class Traduccion: ICloneable
    {
        public int IDMensaje { get; set; }

        public string Codigo { get; set; }

        public string Descripcion { get; set; }

        public string Propietario { get; set; }

        public string MensajeTraducido { get; set; }

        public Traduccion()
        {
        }

        public Traduccion(int pIDMensaje, string pCodigo, string pDescripcion, string pPropietario, string pMensajeTraducido) : this()
        {
            this.IDMensaje = pIDMensaje;
            this.Codigo = pCodigo;
            this.Descripcion = pDescripcion;
            this.Propietario = pPropietario;
            this.MensajeTraducido = pMensajeTraducido;
        }

        public Object Clone()
        {
            Traduccion traduccionClone = new Traduccion();
            traduccionClone.IDMensaje = IDMensaje;
            traduccionClone.Codigo = Codigo;
            traduccionClone.Descripcion = Descripcion;
            traduccionClone.Propietario = Propietario;
            traduccionClone.MensajeTraducido = MensajeTraducido;
            return traduccionClone;
        }
    }
}
