using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;

namespace BLL_NEGOCIO
{
    public class Servicio_NEG
    {
        private Servicio_DAL vServicioDAL = new Servicio_DAL();

        public void Alta(Servicio pServicio)
        {
            vServicioDAL.Alta(ref pServicio);
        }

        public void Baja(Servicio pServicio)
        {
            pServicio.Disponible = false;
            vServicioDAL.Modificacion(ref pServicio);
        }

        public void Consulta(ref Servicio pServicio)
        {
            vServicioDAL.Consulta(ref pServicio);
        }

        public void ConsultaPorcentajeDeReferencia(ref Servicio pServicio)
        {
            vServicioDAL.ConsultaPorcentajeDeReferencia(ref pServicio);
        }       

        public List<Servicio> ListarPorProveedor(ref Servicio pServicio)
        {
            return vServicioDAL.ListarServiciosPorProveedor(ref pServicio);
        }

        public List<Servicio> ListarServicios(ref Servicio servicio)
        {
            return vServicioDAL.ListarServicios(ref servicio);
        }

        public void Modificacion(ref Servicio pServicio)
        {
                vServicioDAL.Modificacion(ref pServicio);
        }

        //Verifica que no existan compromisos previos para la fecha de la realización del evento.
        //Devuelve true si no hay contratos pendientes que coincidan con la fecha del evento que se envió como parámetro. 
        public bool EstaDisponible(ref Servicio servicio, ref Evento evento)
        {
            bool respuesta = true;
            Contrato_NEG contrato_NEG = new Contrato_NEG();
            List<Contrato> contratos = contrato_NEG.ListarComprometidos(ref servicio);
            foreach(Contrato contratoActual in contratos)
            {
                if(contratoActual.Evento.FechaDelEvento == evento.FechaDelEvento)
                {
                    respuesta = false;
                }
            }
            return respuesta;
        }

        // Verifica si la distancia entre el domicilio del proveedor  y el domicilio del cliente 
        // se encuentran a una distancia menor que la indicada por el usuario como distancia máxima.
        //https://ourcodeworld.co/articulos/leer/1021/como-calcular-la-distancia-entre-2-marcadores-coordenadas-en-google-maps-con-javascript
        public bool ValidarUbicacion(ref Servicio servicio1, ref Evento evento) 
        {
            double latitudO = evento.Cliente.Latitud;
            double latitudD = servicio1.Usuario.Latitud;

            double longitudO = evento.Cliente.Longitud;
            double longitudD = servicio1.Usuario.Longitud;
                        
            double distancia = 0;
            distancia = obtenerDistanciaEntrePuntos(latitudO, longitudO, latitudD, longitudD);
            distancia = distancia / 1000;

            return evento.DistanciaMaxima > distancia;

        }

        private static double gradosARadianes(double grados)
        {
            return grados * Math.PI / 180;
        }

        // Devuelve la distancia entre 2 puntos de coordenadas en Google Maps
        private double obtenerDistanciaEntrePuntos(double lat1, double lng1, double lat2, double lng2)
        {
            // El radio del planeta tierra en metros.
            double R = 6378137;
            double dLat = gradosARadianes(lat2 - lat1);
            double dLong = gradosARadianes(lng2 - lng1);
            double a = Math.Sin(dLat / 2)
                       *
                       Math.Sin(dLat / 2)
                       +
                       Math.Cos(gradosARadianes(lat1))
                       *
                       Math.Cos(gradosARadianes(lat1))
                       *
                       Math.Sin(dLong / 2)
                       *
                       Math.Sin(dLong / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distance = R * c;

            return distance;
        }
   
    }
}
