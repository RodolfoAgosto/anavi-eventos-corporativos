using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    public enum EstadoContrato
    {
        Nuevo = 0,
        Generado = 1,
        EnCurso = 2,
        Aprobado = 3,
        Pendiente = 4,
        Cancelado = 5,
        Finalizado = 6,
        Cerrado = 7,
        Rechazado = 8
    }

    public class Contrato
    {
        public int ID { get; set; }

        public EstadoContrato Estado { get; set; }

        public List<Comentario> Comentarios { get; set; }

        public Servicio Servicio { get; set; }

        public Evento Evento { get; set; }

        public double Importe { get; set; }

        public Calificacion Calificacion { get; set; }

        public Contrato Anterior { get; set; }

        public Contrato Siguiente { get; set; }

        public Contrato()
        {
            this.Estado = EstadoContrato.Nuevo;
            this.Comentarios = new List<Comentario>();
        }

    }
}
