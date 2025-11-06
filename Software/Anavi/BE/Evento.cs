using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public enum EstadoEvento
    {
        Nuevo = 0,
        Generado = 1,
        EnCurso = 2,
        Pendiente = 3,
        Cancelado = 4,
        Finalizado = 5,    
        Cerrado = 6
    }

    public class Evento
    {
        public int ID { get; set; }
        public DateTime FechaDeCreacion { get; set; }

        public DateTime FechaDelEvento { get; set; }

        public int CantidadDeAsistentes { get; set; }

        public double Presupuesto { get; set; }

        public double ImporteTotal { get; set; }

        public Usuario Cliente { get; set; }

        public List<Contrato> ListaDeContratos { get; set; }

        public Usuario Organizador { get; set; }

        public EstadoEvento Estado { get; set; }

        public Contrato ContratoActual { get; set; }

        public int DistanciaMaxima { get; set; }

        public List<Comentario> Comentarios { get; set; }

        public Calificacion Calificacion { get; set; }

        public Evento()
        {
            this.Estado = EstadoEvento.Nuevo;
            Comentarios = new List<Comentario>();
        }
   
    }

}
