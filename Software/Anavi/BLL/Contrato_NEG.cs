using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;

namespace BLL_NEGOCIO
{
    public class Contrato_NEG
    {
        public void Alta(ref Contrato contrato)
        {
            Contrato_DAL contrato_DAL = new Contrato_DAL();
            contrato_DAL.Alta(ref contrato);
        }
        
        //Devuelve un listado de todos aquellos contratos que se encuentren asociados
        //al servicio enviado como parámetro y además se encuentren en estado pendiente
        //o aprobado.
        public List<Contrato> ListarComprometidos(ref Servicio servicio)
        {
            //Devuelve los contratos que se encuentren EnEurso o Aprobado
            //y ademáas esten asociados al servicio enviado como parámetro.
            List<Contrato> contratos = ListarPorServicio(ref servicio);
            if(contratos!= null)
            {
                List<Contrato> contratosComprometidos = new List<Contrato>();
                foreach(Contrato c in contratos)
                {
                    if (c.Estado == EstadoContrato.Aprobado || c.Estado == EstadoContrato.EnCurso)
                    {
                        contratosComprometidos.Add(c);
                    } 
                }
                contratos = contratosComprometidos;
            }
            return contratos;
        }

        public List<Contrato> ListarPorServicio(ref Servicio servicio)
        {
            //Devuelve un listado de todos aquellos contratos que se encuentren asociados
            //al servicio enviado como parametro.
            Contrato_DAL contrato_DAL = new Contrato_DAL();
            return contrato_DAL.ListarPorServicio(ref servicio);
        }

        public List<Contrato> ListarPorProveedor(ref Usuario usuario)
        {
            Contrato_DAL contrato_DAL = new Contrato_DAL();
            return contrato_DAL.ListarPorProveedor(ref usuario); 
        }

        public void Modificar(ref Contrato contrato)
        {
            Contrato_DAL contrato_DAL = new Contrato_DAL();
            contrato_DAL.Modificacion(ref contrato);
        }

        public void AltaCalificacion(ref Contrato contrato)
        {
            //Persiste la calificacion
            Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
            calificacion_DAL.Alta(ref contrato);

            //Actualiza el estado del contrato
            contrato.Estado = EstadoContrato.Cerrado;
            Contrato_DAL contrato_DAL = new Contrato_DAL();
            contrato_DAL.Modificacion(ref contrato);
        }
   
    }
}
