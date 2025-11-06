using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public class Comentario
    {
        public int ID { get; set; }

        public int ID_Autor { get; set; }

        public DateTime Fecha { get; set; }

        public string Autor { get; set; }

        public string Detalle { get; set; }

        public bool EsNuevo { get; set; }

        public Comentario()
        {
            EsNuevo = false;
        }  
    
    }
}
