using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using BE;

namespace DAL
{
    public class Contrato_DAL
    {
        public List<Contrato> ListarPorServicio(ref Servicio servicio)
        {
            //Lista los contratos asociados al servicio enviado como parámetro.
            List<Contrato> contratos = new List<Contrato>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Co_ID_Servicio", SqlDbType.Int, servicio.ID.ToString())
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ListarContratosPorServicio", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Contrato contrato = new Contrato();
                    //ID
                    contrato.ID = Convert.ToInt32(row[0]);
                    //Estado
                    contrato.Estado = (EstadoContrato)Enum.Parse(typeof(EstadoContrato), row[3].ToString(), true);
                    //Comentarios
                    Comentario_DAL comentario_DAL = new Comentario_DAL();
                    comentario_DAL.ListarComentarios(ref contrato);
                    //Servicio
                    contrato.Servicio = servicio;
                    //Evento
                    Evento_DAL evento_DAL = new Evento_DAL();
                    Evento evento = new Evento
                    {
                        ID = Convert.ToInt32(row[2])
                    };
                    evento_DAL.Consulta(ref evento);
                    contrato.Evento = evento;
                    //Importe
                    contrato.Importe = Convert.ToInt32(row[4]);
                    //Calificación
                    if(contrato.Estado == EstadoContrato.Cerrado)
                    {
                        Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
                        calificacion_DAL.Consulta(ref contrato);
                    }

                    contratos.Add(contrato);
                }
            }
            return contratos;
        }

        public List<Contrato> ListarPorEvento(ref Evento evento)

        {
            //Lista los contratos asociados al evento enviado como parámetro.
            List<Contrato> contratos = new List<Contrato>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Co_ID_Evento", SqlDbType.Int, evento.ID.ToString())
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ListarContratosPorEvento", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Contrato contrato = new Contrato();
                    //ID
                    contrato.ID = Convert.ToInt32(row[0]);
                    //Estado
                    contrato.Estado = (EstadoContrato)Enum.Parse(typeof(EstadoContrato), row[3].ToString(), true);
                    //Comentarios
                    Comentario_DAL comentario_DAL = new Comentario_DAL();
                    comentario_DAL.ListarComentarios(ref contrato);
                    //Servicio
                    Servicio_DAL servicio_DAL = new Servicio_DAL();
                    Servicio servicio = new Servicio();
                    servicio.ID = Convert.ToInt32(row[1]);
                    servicio_DAL.Consulta(ref servicio);
                    contrato.Servicio = servicio;
                    //Evento
                    contrato.Evento = evento;
                    //Importe
                    contrato.Importe = Convert.ToInt32(row[4]);
                    //Calificación
                    if (contrato.Estado == EstadoContrato.Cerrado)
                    {
                        Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
                        calificacion_DAL.Consulta(ref contrato);
                    }

                    if (contrato.Estado != EstadoContrato.Cancelado)
                    {
                        contratos.Add(contrato);
                    }
                }
            }
            return contratos;
        }

        public List<Contrato> ListarPorProveedor(ref Usuario usuario)
        {
            //Lista los contratos asociados al usuario proveedor enviado como parámetro.
            List<Contrato> contratos = new List<Contrato>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Us_ID_Proveedor", SqlDbType.Int, usuario.ID.ToString())
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ListarContratosPorProveedor", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Contrato contrato = new Contrato();
                    //ID
                    contrato.ID = Convert.ToInt32(row[0]);
                    //Estado
                    contrato.Estado = (EstadoContrato)Enum.Parse(typeof(EstadoContrato), row[3].ToString(), true);
                    //Comentarios
                    Comentario_DAL comentario_DAL = new Comentario_DAL();
                    comentario_DAL.ListarComentarios(ref contrato);
                    //Servicio
                    Servicio_DAL servicio_DAL = new Servicio_DAL();
                    Servicio servicio = new Servicio();
                    servicio.ID = Convert.ToInt32(row[1]);
                    servicio_DAL.Consulta(ref servicio);
                    contrato.Servicio = servicio;
                    //Evento
                    Evento_DAL evento_DAL = new Evento_DAL();
                    Evento evento = new Evento();
                    evento.ID = Convert.ToInt32(row[2]);
                    evento_DAL.ConsultaSimple(ref evento);
                    contrato.Evento = evento;
                    //Importe
                    contrato.Importe = Convert.ToInt32(row[4]);
                    //Calificación
                    if (contrato.Estado == EstadoContrato.Cerrado)
                    {
                        Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
                        calificacion_DAL.Consulta(ref contrato);
                    }

                    contratos.Add(contrato);
                }
            }
            return contratos;
        }

        public void Alta(ref Contrato contrato)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Con_ID_Servicio", SqlDbType.Int, contrato.Servicio.ID.ToString()));
            vListaParametros.Add(new DatosParametros("@Con_ID_Evento", SqlDbType.Int, contrato.Evento.ID.ToString()));
            vListaParametros.Add(new DatosParametros("@Con_Estado", SqlDbType.VarChar, contrato.Estado.ToString()));
            vListaParametros.Add(new DatosParametros("@Con_Importe", SqlDbType.Float, contrato.Importe.ToString()));
            contrato.ID = Convert.ToInt32(Comando.EjecucionScalar("AltaContrato", vListaParametros));
        }

        public void Modificacion(ref Contrato contrato)
        {
            try
            {
                Contrato vContrato = contrato;
                List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Con_ID", SqlDbType.Int, Convert.ToString(vContrato.ID)),
                    new DatosParametros("@Con_ID_Servicio", SqlDbType.Int, Convert.ToString(vContrato.Servicio.ID)),
                    new DatosParametros("@Con_ID_Evento", SqlDbType.Int, Convert.ToString(vContrato.Evento.ID)),
                    new DatosParametros("@Con_Estado", SqlDbType.VarChar, Convert.ToString(vContrato.Estado)),
                    new DatosParametros("@Con_Importe", SqlDbType.Float, Convert.ToString(vContrato.Importe)),
                };

                Comando.Ejecucion("ModificacionContrato", vListaParametros);
                
                if (vContrato.Comentarios.Count() > 0)
                {
                    Comentario_DAL comentario_DAL = new Comentario_DAL();
                    //Agrega los nuevos comentarios.
                    foreach (Comentario comentario in vContrato.Comentarios)
                    {
                        if (comentario.EsNuevo)
                        {
                            Comentario c = comentario;
                            comentario_DAL.Alta(ref c, ref contrato);
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    
    }
}
