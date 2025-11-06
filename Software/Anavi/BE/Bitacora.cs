using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public enum TipoBitacora
    {
        Actualizacion,
        Excepcion,
        Evento
    }

    public class Bitacora
    {
        public int ID { get; set; }

        public string CodigoUsuario { get; set; }

        public DateTime Fecha { get; set; }

        public string Tipo { get; set; }

        public string CodigoBitacora { get; set; }

        public string Detalle { get; set; }

        public string Informacion { get; set; }

        public string TipoDeObjeto { get; set; }

        public string IdentificadorDeObjeto { get; set; }

    }

}
