using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;

namespace BLL_NEGOCIO
{
    public class Informe_NEG
    {
        Informe_DAL informeDAL = new Informe_DAL();
        public List<ColumnaUsuario> ResumenPorOrganizador(DateTime fechaDesde, DateTime fechaHasta)
        {
           return informeDAL.ResumenPorOrganizador(fechaDesde,fechaHasta);
        }

        public List<SerieServicio> ResumenPorServicio(DateTime fechaDesde, DateTime fechaHasta)
        {
            Evento_DAL evento_DAL = new Evento_DAL();
            List<Evento> eventos = evento_DAL.Listar(fechaDesde, fechaHasta);
            List<SerieServicio> serieServicios = new List<SerieServicio>();

            //SistemaDeSonido
            SerieServicio serieServicioSistemaDeSonido = new SerieServicio();
            serieServicioSistemaDeSonido.NombreServicio = "Sistema de Sonido";
            serieServicios.Add(serieServicioSistemaDeSonido);
            //Traslados
            SerieServicio serieServicioTraslados = new SerieServicio();
            serieServicioTraslados.NombreServicio = "Traslados";
            serieServicios.Add(serieServicioTraslados);
            //Deco
            SerieServicio serieServicioDeco = new SerieServicio();
            serieServicioDeco.NombreServicio = "Deco";
            serieServicios.Add(serieServicioDeco);
            //FotografiaVideo
            SerieServicio serieServicioFotografiaVideo = new SerieServicio();
            serieServicioFotografiaVideo.NombreServicio = "FotografiaVideo";
            serieServicios.Add(serieServicioFotografiaVideo);
            //Animacion
            SerieServicio serieServicioAnimacion = new SerieServicio();
            serieServicioAnimacion.NombreServicio = "Animación";
            serieServicios.Add(serieServicioAnimacion);
            //Espacio
            SerieServicio serieServicioEspacio = new SerieServicio();
            serieServicioEspacio.NombreServicio = "Espacio";
            serieServicios.Add(serieServicioEspacio);
            //Catering
            SerieServicio serieServicioCatering = new SerieServicio();
            serieServicioCatering.NombreServicio = "Catering";
            serieServicios.Add(serieServicioCatering);

            foreach (Evento eventoForEach in eventos)
            {
                foreach (Contrato contratoForEach in eventoForEach.ListaDeContratos)
                {
                    if (contratoForEach.Estado == EstadoContrato.Finalizado || contratoForEach.Estado == EstadoContrato.Cerrado)
                    {
                        switch (contratoForEach.Servicio.Tipo)
                        {
                            case TipoDeServicio.SistemaDeSonido:
                                SerieServicio serieServicioSistemaDeSonido1 = serieServicios.Find(x => x.NombreServicio == "Sistema de Sonido");
                                serieServicioSistemaDeSonido1.ImporteTotal += contratoForEach.Importe;
                                break;
                            case TipoDeServicio.Traslados:
                                SerieServicio serieServicioTraslados1 = serieServicios.Find(x => x.NombreServicio == "Traslados");
                                serieServicioTraslados1.ImporteTotal += contratoForEach.Importe;
                                break;
                            case TipoDeServicio.Deco:
                                SerieServicio serieServicioDeco1 = serieServicios.Find(x => x.NombreServicio == "Deco");
                                serieServicioDeco1.ImporteTotal += contratoForEach.Importe;
                                break;
                            case TipoDeServicio.FotografiaVideo:
                                SerieServicio serieServicioFotografiaVideo1 = serieServicios.Find(x => x.NombreServicio == "FotografiaVideo");
                                serieServicioFotografiaVideo1.ImporteTotal += contratoForEach.Importe;
                                break;
                            case TipoDeServicio.Animacion:
                                SerieServicio serieServicioAnimacion1 = serieServicios.Find(x => x.NombreServicio == "Animación");
                                serieServicioAnimacion1.ImporteTotal += contratoForEach.Importe;
                                break;
                            case TipoDeServicio.Espacio:
                                SerieServicio serieServicioEspacio1 = serieServicios.Find(x => x.NombreServicio == "Espacio");
                                serieServicioEspacio1.ImporteTotal += contratoForEach.Importe;
                                break;
                            case TipoDeServicio.Catering:
                                SerieServicio serieServicioCatering1 = serieServicios.Find(x => x.NombreServicio == "Catering");
                                serieServicioCatering1.ImporteTotal += contratoForEach.Importe;
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            return serieServicios;
        }

    }
}
