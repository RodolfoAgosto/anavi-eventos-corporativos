using System;
using System.Collections.Generic;
using System.Text;

namespace BE
{
    //servicio 
    public enum TipoDeServicio
    {
        SistemaDeSonido = 0,
        Traslados = 1,
        Deco = 2,
        FotografiaVideo = 3,
        Animacion = 4,
        Espacio = 5,
        Catering = 6
    }

    public class Servicio
    {
        public int ID { get; set; }
        public Usuario Usuario { get; set; }
        public string Nombre { get; set; }
        public TipoDeServicio Tipo { get; set; }
        public string Descripcion { get; set; }
        public string DescripcionBreve
        {            
            get {
                string value = "";
                if (Descripcion.Length > 380)
                {
                    value = string.Concat(Descripcion.Substring(0, 380), "...");
                }
                else
                {
                    value = Descripcion;
                }
                return value;
            }   // get method
        }
        public double PrecioMinimo { get; set; }
        public int CapacidadDeAsistentes { get; set; }
        public bool Disponible { get; set; }
        public double PorcentajeDeReferencia { get; set; }
        public double PorcetajeRecomendado { get; set; }
        public double ImporteRecomendado { get; set; }
        public double PrecioMinimoRecomendado { get; set; }
        public double PrecioMaximoRecomendado { get; set; }
        public bool Sugerido { get; set; }
        public bool PendienteDeSeleccion { get; set; }
        public List<Imagen> ListaImagenes { get; set; }
        public List<Calificacion> ListaCalificaciones { get; set; }
        public double PromedioPuntaje { get; set; }
        public Servicio()
        {
            this.Disponible = true;
            this.PendienteDeSeleccion = true;
            this.Sugerido = true;
            ListaImagenes = new List<Imagen>();
        }
        public Servicio(int pID, Usuario pUsuario, string pNombre, string pTipo, string pDescripcion, double pPrecioMinimo, int pCapacidadDeAsistentes, bool pDisponible, double pPorcentajeDeReferencia)
        {
            ID = pID;
            Usuario = pUsuario;
            Nombre = pNombre;
            Tipo = (TipoDeServicio)Enum.Parse(typeof(TipoDeServicio), pTipo, true);
            Descripcion = pDescripcion;
            PrecioMinimo = pPrecioMinimo;
            CapacidadDeAsistentes = pCapacidadDeAsistentes;
            Disponible = pDisponible;
            PorcentajeDeReferencia = pPorcentajeDeReferencia;
            PendienteDeSeleccion = true;
            Sugerido = true;
        }
        public string DescripcionTipo()
        {
            switch (this.Tipo)
            {
                case TipoDeServicio.SistemaDeSonido:
                    return "SONIDO";                    
                case TipoDeServicio.Traslados:
                    return "TRASLADOS";
                case TipoDeServicio.Deco:
                    return "DECO";
                case TipoDeServicio.FotografiaVideo:
                    return "FOT. Y VIDEO";
                case TipoDeServicio.Animacion:
                    return "ANIMACIÓN";
                case TipoDeServicio.Espacio:
                    return "ESPACIO";
                case TipoDeServicio.Catering:
                    return "CATERING";
                default:
                    return "";
            }
        }
    }

}
