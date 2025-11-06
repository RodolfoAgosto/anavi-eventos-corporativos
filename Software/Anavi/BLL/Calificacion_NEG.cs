using System;
using System.Collections.Generic;
using System.Text;
using BE;
using DAL;

namespace BLL_NEGOCIO
{
    public class Calificacion_NEG
    {
        public void AgregarCalificaciones(ref Usuario usuario)
        {
            Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
            usuario.ListaCalificacion = calificacion_DAL.Listar(ref usuario);
            //Actualiza el Promedio Puntaje
            Usuario_DAL usuario_DAL = new Usuario_DAL();
            usuario_DAL.Consulta(ref usuario);
        }

        public void AgregarCalificaciones(ref Servicio servicio)
        {
            Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
            servicio.ListaCalificaciones = calificacion_DAL.Listar(ref servicio);
            //Actualiza el Promedio Puntaje
            Servicio_DAL servicio_DAL = new Servicio_DAL();
            servicio_DAL.Consulta(ref servicio);
        }


    }
}
