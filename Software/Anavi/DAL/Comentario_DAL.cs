using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using System.Data;

namespace DAL
{
    public class Comentario_DAL
    {
        public void ListarComentarios(ref Contrato contrato)
        {
            List<Comentario> comentarios = new List<Comentario>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            if (contrato.ID != 0)
            {
                DatosParametros nuevoParametro = new DatosParametros("@Eve_ID_Contrato", SqlDbType.Int,contrato.ID.ToString());
                vListaParametros.Add(nuevoParametro);
            }
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarComentariosPorContrato", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Comentario comentario = new Comentario();
                    //ID
                    comentario.ID = Convert.ToInt32(row[0]);
                    //Fecha
                    comentario.Fecha = Convert.ToDateTime(row[3]);
                    //Autor
                    comentario.Autor = Convert.ToString(row[1])+ " " + Convert.ToString(row[2]);
                    //Detalle
                    comentario.Detalle = Convert.ToString(row[4]);
                    comentarios.Add(comentario);
                }
            }

            contrato.Comentarios = comentarios;
        }

        public void ListarComentarios(ref Evento evento)
        {
            List<Comentario> comentarios = new List<Comentario>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            if (evento.ID != 0)
            {
                DatosParametros nuevoParametro = new DatosParametros("@Eve_ID_Evento", SqlDbType.Int, evento.ID.ToString());
                vListaParametros.Add(nuevoParametro);
            }
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarComentariosPorEvento", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Comentario comentario = new Comentario();
                    //ID
                    comentario.ID = Convert.ToInt32(row[0]);
                    //Fecha
                    comentario.Fecha = Convert.ToDateTime(row[3]);
                    //Autor
                    comentario.Autor = Convert.ToString(row[1]) + " " + Convert.ToString(row[2]);
                    //Detalle
                    comentario.Detalle = Convert.ToString(row[4]);
                    comentarios.Add(comentario);
                }
                
            }
            evento.Comentarios = comentarios;
        }

        public void Alta(ref Comentario comentario, ref Evento evento)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Com_ID_Evento", SqlDbType.Int, evento.ID.ToString()));
            vListaParametros.Add(new DatosParametros("@Com_ID_Usuario", SqlDbType.Int, comentario.ID_Autor.ToString()));
            vListaParametros.Add(new DatosParametros("@Com_Detalle", SqlDbType.Text, comentario.Detalle.ToString()));
            Comando.EjecucionScalar("AltaComentarioEvento", vListaParametros);
        }

        public void Alta(ref Comentario comentario, ref Contrato contrato)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Com_ID_Contrato", SqlDbType.Int, contrato.ID.ToString()));
            vListaParametros.Add(new DatosParametros("@Com_ID_Usuario", SqlDbType.Int, comentario.ID_Autor.ToString()));
            vListaParametros.Add(new DatosParametros("@Com_Detalle", SqlDbType.Text, comentario.Detalle.ToString()));
            Comando.EjecucionScalar("AltaComentarioContrato", vListaParametros);
        }

    }
}
