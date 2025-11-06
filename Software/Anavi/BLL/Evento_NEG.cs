using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;

namespace BLL_NEGOCIO
{
    public class Evento_NEG
    {
        public List<Servicio> EjecutarBusqueda(Evento evento)
        {
            Servicio_NEG servicio_NEG = new Servicio_NEG();
            Servicio servicio = evento.ContratoActual.Servicio;
            List<Servicio> servicios = servicio_NEG.ListarServicios(ref servicio);
            if (servicio.Tipo == TipoDeServicio.Catering)
            {
                foreach (Servicio servicioForEach in servicios)
                {
                    servicioForEach.PrecioMinimo = servicioForEach.PrecioMinimo * evento.CantidadDeAsistentes;
                }
            }
            List<Servicio> serviciosFiltrados = new List<Servicio>();

            // ****** 1) Sugerir por capacidad ******
            //Actualiza los servicios de forma tal que unicamente esten sugeridos aquellos servicios 
            //que cumplan con la capacidad solicitada.
            foreach(Servicio servicioActual in servicios)
            {
                if ((servicioActual.CapacidadDeAsistentes + 1) < evento.CantidadDeAsistentes)
                {
                    servicioActual.Sugerido = false;
                }
            }

            // ****** 2) Filtrar por fecha ******
            //Actualiza el listado excluyendo a aquellos servicios que debido a compromisos previos
            //no se encuentren disponibles en la fecha de realizacion del evento a generar.
            foreach (Servicio s in servicios)
            {
                bool disponible;
                Servicio servicioActual;
                servicioActual = s;
                disponible = servicio_NEG.EstaDisponible(ref servicioActual, ref evento);
                if (disponible)
                {
                    serviciosFiltrados.Add(s);
                }
            }
            servicios.Clear();
            servicios = serviciosFiltrados;
            serviciosFiltrados = new List<Servicio>();

            // ****** 3) Sugerir por presupuesto ******
            //Actualiza el listado de servicios de forma tal que solo esten sugeridos aquellos servicios
            //que se encuentren dentro de los rangos de precios recomendatos por el sistema.
            CalcularImportesSugeridos(ref evento);
            foreach (Servicio s in servicios)
            {
                if ((s.PrecioMinimo < evento.ContratoActual.Servicio.PrecioMinimoRecomendado) || (s.PrecioMinimo > evento.ContratoActual.Servicio.PrecioMaximoRecomendado))
                {
                    s.Sugerido = false;
                }
            }
            
            // ****** 4) Sugerir por distancia ******
            //Sugiere solo aquellos espacios cuya distancia entre su ubicacion y la del cliente
            //sea menor a la del rango de distancia ingresado.
            if (servicio.Tipo == TipoDeServicio.Espacio)
            {
                foreach (Servicio servicioForEach in servicios)
                {
                    bool dentroDelRango;
                    Servicio servicio1;
                    servicio1 = servicioForEach;
                    dentroDelRango = servicio_NEG.ValidarUbicacion(ref servicio1, ref evento);
                    if (! dentroDelRango)
                    {
                        servicioForEach.Sugerido = false;
                    }
                }
                serviciosFiltrados = new List<Servicio>();
            }

            //Retorno
            return servicios;
        }

        public void CalcularImportesSugeridos(ref Evento evento)
        {

            // ****** 1) Calcula el presupuesto disponible a utilizar. ******
            //Le resta al presupuesto original del evento los importes de cada uno de los servicios 
            //que ya han sido seleccionados (Servicios cuya propiedad PendienteDeSeleccion es false).
            double presupuestoDisponible = 0;
            presupuestoDisponible = evento.Presupuesto;
            // ******************** ANTES DEL CAMBIO
            //foreach(Contrato contratoForEach in evento.ListaDeContratos)
            //{
            //    if(!contratoForEach.Servicio.PendienteDeSeleccion)
            //    {
            //        double importeARestar = 0;
            //        if(contratoForEach.Servicio.Tipo == TipoDeServicio.Catering)
            //        {
            //           importeARestar = evento.CantidadDeAsistentes * contratoForEach.Servicio.PrecioMinimo;
            //           presupuestoDisponible -= importeARestar;  
            //        }
            //        else
            //        {
            //            presupuestoDisponible -= contratoForEach.Servicio.PrecioMinimo;
            //        }
            //    }
            //}

            foreach (Contrato contratoForEach in evento.ListaDeContratos)
            {
                if (!contratoForEach.Servicio.PendienteDeSeleccion)
                {
                    double importeARestar = 0;
                    if (contratoForEach.Servicio.Tipo == TipoDeServicio.Catering)
                    {
                        importeARestar = evento.CantidadDeAsistentes * contratoForEach.Importe;
                        presupuestoDisponible -= importeARestar;
                    }
                    else
                    {
                        presupuestoDisponible -= contratoForEach.Importe;
                    }
                }
            }


            // ****** 2) Calcular el total del porcentaje de referencia. ******
            //Recorre el total de los servicio a que aún no han sido seleccionados (Servicios
            //cuya propiedad PendienteDeSeleccion es true) para suman los porcentajes de 
            //referencia.
            double totalPorcentajesReferencia = 0;
            //
            foreach (Contrato contratoForEach in evento.ListaDeContratos)
            {
                if (contratoForEach.Servicio.PendienteDeSeleccion)
                {
                    totalPorcentajesReferencia += contratoForEach.Servicio.PorcentajeDeReferencia;
                }
            }

            // ****** 3) Calcular PrecioMinimoRecomendado y PrecioMaximoRecomendado ******
            //Recorre cada uno de los servicios y calcula a cuanto equivale el porcentaje de 
            //referencia en relacion al totalPorcentajeReferencia calculado en el punto anterior.
            // **** ANTES
            //foreach (Contrato contratoForEach in evento.ListaDeContratos)
            //{
            //    3.1) Calcular el porcentaje recomendado
            //    contratoForEach.Servicio.PorcetajeRecomendado = (contratoForEach.Servicio.PorcentajeDeReferencia / totalPorcentajesReferencia);
            //    3.2) Calcular el importe recomendado
            //    contratoForEach.Servicio.ImporteRecomendado = presupuestoDisponible * contratoForEach.Servicio.PorcetajeRecomendado;
            //    3.3) Calcular el máximo y el mínimo recomendados.
            //   contratoForEach.Servicio.PrecioMinimoRecomendado = contratoForEach.Servicio.ImporteRecomendado * 0.9;
            //    contratoForEach.Servicio.PrecioMaximoRecomendado = contratoForEach.Servicio.ImporteRecomendado * 1.1;
            //}

            foreach (Contrato contratoForEach in evento.ListaDeContratos)
            {
                if (contratoForEach.Servicio.PendienteDeSeleccion) { 

                //3.1) Calcular el porcentaje recomendado
                contratoForEach.Servicio.PorcetajeRecomendado = (( contratoForEach.Servicio.PorcentajeDeReferencia * 100) / totalPorcentajesReferencia);
                //3.2) Calcular el importe recomendado
                contratoForEach.Servicio.ImporteRecomendado = (presupuestoDisponible * contratoForEach.Servicio.PorcetajeRecomendado) /100;
                //3.3) Calcular el máximo y el mínimo recomendados.
               contratoForEach.Servicio.PrecioMinimoRecomendado = contratoForEach.Servicio.ImporteRecomendado * 0.8 ;
               contratoForEach.Servicio.PrecioMaximoRecomendado = contratoForEach.Servicio.ImporteRecomendado * 1.2 ;
           
                }
            }
        }

        public bool GenerarEvento(Evento evento)
        {
            //Actualiza los estados
            evento.Estado = EstadoEvento.Generado;
            if (evento.ListaDeContratos.Count > 0)
            {
                foreach (Contrato contratoForEach in evento.ListaDeContratos)
                {
                    contratoForEach.Estado = EstadoContrato.Generado;
                }
            }
            //Actualiza el ImporteTotal
            CalcularImporteTotal(ref evento);
            Evento_DAL evento_DAL = new Evento_DAL();
            return evento_DAL.Alta(ref evento);
        }

        public List<Evento> Listar(ref Usuario usuario) 
        {
            Evento_DAL evento_DAL = new Evento_DAL();
            return evento_DAL.Listar(ref usuario); 
        }

        public List<Evento> ListarPendientesDeAsignacion()
        {
            Evento_DAL evento_DAL = new Evento_DAL();
            return evento_DAL.ListarPendientesDeAsignacion();
        }

        public void ModificarEvento(ref Evento evento)
        {
            Evento_DAL evento_DAL = new Evento_DAL();
            evento_DAL.ModificarEvento(ref evento);
        }

        public void Consulta(ref Evento evento)
        {
            Evento_DAL evento_DAL = new Evento_DAL();
            evento_DAL.Consulta(ref evento);
        }

        public void AltaCalificacion(ref Evento evento)
        {
            //Persiste la calificacion
            Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
            calificacion_DAL.Alta(ref evento);

            //Actualiza el estado del evento
            evento.Estado = EstadoEvento.Cerrado;
            Evento_DAL evento_DAL = new Evento_DAL();
            evento_DAL.ModificarEvento(ref evento);
        }

        public void CalcularImporteTotal(ref Evento evento)
        {
            evento.ImporteTotal = 0;
            if(evento.ListaDeContratos.Count > 0)
            {
                foreach (Contrato contrato in evento.ListaDeContratos)
                {
                    contrato.Importe = contrato.Servicio.PrecioMinimo;
                    evento.ImporteTotal += contrato.Importe;
                }

            }
        }

    }
}
