using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public class Calificacion
    {

        public enum TipoPuntaje    
        {
            Malo = 1,
            Regular = 2,
            Bueno = 3,
            MuyBueno = 4,
            Excelente = 5
        }

        public int ID { get; set; }

        public TipoPuntaje Puntaje { get; set; }

        public string Comentario { get; set; }

        public DateTime FechaDeCreacion { get; set; }
    }
}
