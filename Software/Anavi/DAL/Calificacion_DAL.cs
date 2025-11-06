using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using System.Data;

namespace DAL
{
    public class Calificacion_DAL
    {

        public void Alta(ref Contrato contrato)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Cal_ID_Contrato", SqlDbType.Int, contrato.ID.ToString()));
            vListaParametros.Add(new DatosParametros("@Cal_Fecha", SqlDbType.DateTime , contrato.Calificacion.FechaDeCreacion.ToString()));
            vListaParametros.Add(new DatosParametros("@Cal_Puntaje", SqlDbType.Int,((int)contrato.Calificacion.Puntaje).ToString()));
            vListaParametros.Add(new DatosParametros("@Cal_Comentarios", SqlDbType.VarChar, contrato.Calificacion.Comentario));
            contrato.Calificacion.ID = Convert.ToInt32(Comando.EjecucionScalar("AltaCalificacionContrato", vListaParametros));
        }

        public void Alta(ref Evento evento)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Cal_ID_Evento", SqlDbType.Int, evento.ID.ToString()));
            vListaParametros.Add(new DatosParametros("@Cal_Fecha", SqlDbType.DateTime, evento.Calificacion.FechaDeCreacion.ToString()));
            vListaParametros.Add(new DatosParametros("@Cal_Puntaje", SqlDbType.Int,((int)evento.Calificacion.Puntaje).ToString()));
            vListaParametros.Add(new DatosParametros("@Cal_Comentarios", SqlDbType.VarChar, evento.Calificacion.Comentario));
            evento.Calificacion.ID = Convert.ToInt32(Comando.EjecucionScalar("AltaCalificacionEvento", vListaParametros));
        }

        public void Consulta(ref Contrato contrato) 
        {
            //Consulta en la Base de Datos
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Con_ID_Contrato", SqlDbType.Int, contrato.ID.ToString())
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ListarCalificacionPorContrato", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                Calificacion calificacion = new Calificacion();

                //ID
                calificacion.ID = Convert.ToInt32(vDataTable.Rows[0]["ID"]);
                //Puntaje
                calificacion.Puntaje = (Calificacion.TipoPuntaje)(vDataTable.Rows[0]["Puntaje"]);
                //Comentario
                calificacion.Comentario = Convert.ToString(vDataTable.Rows[0]["Comentarios"]);
                //Fecha de Creación
                calificacion.FechaDeCreacion = Convert.ToDateTime(vDataTable.Rows[0]["Fecha"]);
                
                contrato.Calificacion = calificacion;
            }
            else
            {
            }

        }

        public void Consulta(ref Evento evento)
        {
            //Consulta en la Base de Datos
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Con_ID_Evento", SqlDbType.Int, evento.ID.ToString())
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ListarCalificacionPorEvento", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                Calificacion calificacion = new Calificacion();

                //ID
                calificacion.ID = Convert.ToInt32(vDataTable.Rows[0]["ID"]);
                //Puntaje
                calificacion.Puntaje = (Calificacion.TipoPuntaje)(vDataTable.Rows[0]["Puntaje"]);
                //Comentario
                calificacion.Comentario = Convert.ToString(vDataTable.Rows[0]["Comentarios"]);
                //Fecha de Creación
                calificacion.FechaDeCreacion = Convert.ToDateTime(vDataTable.Rows[0]["Fecha"]);

                evento.Calificacion = calificacion;
            }
            else
            {
            }
        }

        public List<Calificacion> Listar(ref Usuario usuario) 
        {
            List<Calificacion> listaCalificaciones = new List<Calificacion>();
            
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Usu_ID", SqlDbType.Int, usuario.ID.ToString())
            };

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarCalificacionesPorUsuario", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Calificacion calificacion = new Calificacion();
                    calificacion.ID = Convert.ToInt32(row[0]);
                    calificacion.FechaDeCreacion = Convert.ToDateTime(row[2]);
                    calificacion.Puntaje = (Calificacion.TipoPuntaje)Convert.ToInt32(row[3]);
                    calificacion.Comentario = Convert.ToString(row[4]);
                    listaCalificaciones.Add(calificacion);
                }
            }
            return listaCalificaciones;
        }

        public List<Calificacion> Listar(ref Servicio servicio)
        {
            List<Calificacion> listaCalificaciones = new List<Calificacion>();

            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Ser_ID", SqlDbType.Int, servicio.ID.ToString())
            };

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarCalificacionesPorServicio", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Calificacion calificacion = new Calificacion();
                    calificacion.ID = Convert.ToInt32(row[0]);
                    calificacion.FechaDeCreacion = Convert.ToDateTime(row[2]);
                    calificacion.Puntaje = (Calificacion.TipoPuntaje)Convert.ToInt32(row[3]);
                    calificacion.Comentario = Convert.ToString(row[4]);
                    listaCalificaciones.Add(calificacion);
                }
            }
            return listaCalificaciones;
        }

    }
}
