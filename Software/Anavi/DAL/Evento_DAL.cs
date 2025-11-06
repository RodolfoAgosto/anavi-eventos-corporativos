using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{

    public class Evento_DAL
    {
        public bool Alta(ref Evento evento)
        {
            bool resultado = false;
            try
            {
                //Persiste el evento
                List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Ev_ID_Cliente", SqlDbType.Int, Convert.ToString(evento.Cliente.ID)),
                    new DatosParametros("@Ev_FechaDeCreacion", SqlDbType.DateTime, Convert.ToString(evento.FechaDeCreacion)),
                    new DatosParametros("@Ev_FechaDelEvento", SqlDbType.Date, Convert.ToString(evento.FechaDelEvento)),
                    new DatosParametros("@Ev_CantidadDeAsistentes", SqlDbType.Int, Convert.ToString(evento.CantidadDeAsistentes)),
                    new DatosParametros("@Ev_Presupuesto", SqlDbType.Float, Convert.ToString(evento.Presupuesto)),
                    new DatosParametros("@Ev_ImporteTotal", SqlDbType.Float, Convert.ToString(evento.ImporteTotal)),
                    new DatosParametros("@Ev_Estado", SqlDbType.VarChar, Convert.ToString(evento.Estado))
                };
                evento.ID = Convert.ToInt32(Comando.EjecucionScalar("AltaEvento", vListaParametros));

                //Persiste los contratos
                if (evento.ListaDeContratos.Count() > 0)
                {
                    Contrato_DAL contrato_DAL = new Contrato_DAL();
                    foreach (Contrato c in evento.ListaDeContratos)
                    {
                        Contrato contratoActual = c;
                        contrato_DAL.Alta(ref contratoActual);
                    }
                }

                //Persiste los comentarios
                if (evento.Comentarios.Count() > 0)
                {
                    Comentario_DAL comentario_DAL = new Comentario_DAL();
                    foreach (Comentario comentariForEach in evento.Comentarios)
                    {
                        if (comentariForEach.EsNuevo) 
                        { 
                        Comentario comentario = comentariForEach;
                        comentario_DAL.Alta(ref comentario, ref evento);
                        }
                    }
                }
                resultado = true;
                return resultado;
            }
            catch (Exception)
            {
                resultado = false;
                return resultado;
            }
        }

        public void Consulta(ref Evento evento)
        {
            //Consulta en la Base de Datos
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Ev_ID_Evento", SqlDbType.Int, evento.ID.ToString())
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ConsultaEvento", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                //FechaDeCreacion
                evento.FechaDeCreacion = Convert.ToDateTime(vDataTable.Rows[0]["FechaDeCreacion"]);
                //FechaDelEvento
                evento.FechaDelEvento = Convert.ToDateTime(vDataTable.Rows[0]["FechaDelEvento"]);
                //CantidadDeAsistentes
                evento.CantidadDeAsistentes = Convert.ToInt32(vDataTable.Rows[0]["CantidadDeAsistentes"]);
                //Presupuesto
                evento.Presupuesto = Convert.ToDouble(vDataTable.Rows[0]["Presupuesto"]);
                //ImporteTotal
                evento.ImporteTotal = Convert.ToDouble(vDataTable.Rows[0]["ImporteTotal"]);
                //Cliente
                Usuario usuario = new Usuario();
                usuario.ID = Convert.ToInt32(vDataTable.Rows[0]["ID_Cliente"]);
                Usuario_DAL usuario_DAL = new Usuario_DAL();
                usuario_DAL.Consulta(ref usuario);
                //ListaDeContratos
                Contrato_DAL contrato_DAL = new Contrato_DAL();
                evento.ListaDeContratos = contrato_DAL.ListarPorEvento(ref evento);
                //Estado
                evento.Estado = (EstadoEvento)Enum.Parse(typeof(EstadoEvento), vDataTable.Rows[0]["Estado"].ToString(), true);
                //Calificación
                if (evento.Estado == EstadoEvento.Cerrado)
                {
                    Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
                    calificacion_DAL.Consulta(ref evento);
                }

            }
            else
            {
            }
        }

        public void ConsultaSimple(ref Evento evento)
        {
            //Es una consulta sin incluir a los contratos relacionados.

            //Consulta en la Base de Datos
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Ev_ID_Evento", SqlDbType.Int, evento.ID.ToString())
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ConsultaEvento", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                //FechaDeCreacion
                evento.FechaDeCreacion = Convert.ToDateTime(vDataTable.Rows[0]["FechaDeCreacion"]);
                //FechaDelEvento
                evento.FechaDelEvento = Convert.ToDateTime(vDataTable.Rows[0]["FechaDelEvento"]);
                //CantidadDeAsistentes
                evento.CantidadDeAsistentes = Convert.ToInt32(vDataTable.Rows[0]["CantidadDeAsistentes"]);
                //Presupuesto
                evento.Presupuesto = Convert.ToDouble(vDataTable.Rows[0]["Presupuesto"]);
                //ImporteTotal
                evento.ImporteTotal = Convert.ToDouble(vDataTable.Rows[0]["ImporteTotal"]);
                //Cliente
                Usuario usuario = new Usuario();
                usuario.ID = Convert.ToInt32(vDataTable.Rows[0]["ID_Cliente"]);
                Usuario_DAL usuario_DAL = new Usuario_DAL();
                usuario_DAL.Consulta(ref usuario);
                evento.Cliente = usuario;
                //Organizador
                Usuario usuarioOrganizador = new Usuario();
                if (vDataTable.Rows[0]["ID_Organizador"] != System.DBNull.Value)
                {
                    usuario.ID = Convert.ToInt32(vDataTable.Rows[0]["ID_Organizador"]);
                    usuario_DAL.Consulta(ref usuarioOrganizador);
                    evento.Organizador = usuarioOrganizador;
                }
                else
                {
                }
                //Estado
                evento.Estado = (EstadoEvento)Enum.Parse(typeof(EstadoEvento), vDataTable.Rows[0]["Estado"].ToString(), true);
                //Calificación
                if (evento.Estado == EstadoEvento.Cerrado)
                {
                    Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
                    calificacion_DAL.Consulta(ref evento);
                }

            }
            else
            {
            }
        }

        public List<Evento> Listar(ref Usuario usuario)
        {
           List<Evento> eventos = new List<Evento>();
                
           List<DatosParametros> vListaParametros = new List<DatosParametros>();
                
           if(usuario.TipoUsuario == "Empleado")
           {
                DatosParametros datosParametros = new DatosParametros("@Org_ID_Organizador", SqlDbType.Int, Convert.ToString(usuario.ID));
                vListaParametros.Add(datosParametros);
            };
           if(usuario.TipoUsuario == "Cliente")
            {
                DatosParametros datosParametros = new DatosParametros("@Cli_ID_Cliente", SqlDbType.Int, Convert.ToString(usuario.ID));
                vListaParametros.Add(datosParametros);
            };

           DataTable vDataTable;
           vDataTable = Comando.EjecucionRetornoDataTable("ListarEventosPorUsuario", vListaParametros);

           if (vDataTable.Rows.Count > 0)
           {
              foreach (DataRow row in vDataTable.Rows)
              {
                 Evento evento = new Evento();
                 
                 //ID
                 evento.ID = Convert.ToInt32(row[0]);
                 //FechaDeCreacion
                 evento.FechaDeCreacion = Convert.ToDateTime(row[3]);
                 //FechaDelEvento
                 evento.FechaDelEvento = Convert.ToDateTime(row[4]);
                 //CantidadDeAsistentes
                 evento.CantidadDeAsistentes = Convert.ToInt32(row[5]);
                 //Presupuesto
                 evento.Presupuesto = Convert.ToDouble(row[6]);
                 //ImporteTotal
                 evento.ImporteTotal = Convert.ToDouble(row[7]);
                 //Cliente
                 if (usuario.TipoUsuario == "Cliente")
                 {
                    evento.Cliente = usuario;
                 }
                 else
                 {
                     Usuario usuarioCliente = new Usuario();
                     usuarioCliente.ID = Convert.ToInt32(row[1]);
                     Usuario_DAL usuario_DAL = new Usuario_DAL();
                     usuario_DAL.Consulta(ref usuarioCliente);
                     evento.Cliente = usuarioCliente;
                 };
                 //ListaDeContratos
                 Contrato_DAL contrato_DAL = new Contrato_DAL();
                 evento.ListaDeContratos = contrato_DAL.ListarPorEvento(ref evento);
                 //Organizador
                 if (usuario.TipoUsuario == "Empleado")
                 {
                    evento.Organizador = usuario;
                 }
                 else
                 {
                    if(! row.IsNull("ID_Organizador"))
                    {
                            Usuario usuarioOrganizador = new Usuario();
                            usuarioOrganizador.ID = Convert.ToInt32(row[2]);
                            Usuario_DAL usuario_DAL = new Usuario_DAL();
                            usuario_DAL.Consulta(ref usuarioOrganizador);
                            evento.Organizador = usuarioOrganizador;
                    }
                 };
                 //Estado
                 switch (row[8])
                 {
                        case "Nuevo":
                            evento.Estado = EstadoEvento.Nuevo;
                            break;
                        case "Generado":
                            evento.Estado = EstadoEvento.Generado;
                            break;
                        case "EnCurso":
                            evento.Estado = EstadoEvento.EnCurso;
                            break;
                        case "Pendiente":
                            evento.Estado = EstadoEvento.Pendiente;
                            break;
                        case "Cancelado":
                            evento.Estado = EstadoEvento.Cancelado;
                            break;                    
                        case "Finalizado":
                            evento.Estado = EstadoEvento.Finalizado;
                            break;
                        case "Cerrado":
                            evento.Estado = EstadoEvento.Cerrado;
                            break;
                }
                 //Calificación
                 if (evento.Estado == EstadoEvento.Cerrado)
                 {
                     Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
                     calificacion_DAL.Consulta(ref evento);
                 }
                 //Comentarios
                 Comentario_DAL comentario_DAL = new Comentario_DAL();
                 comentario_DAL.ListarComentarios(ref evento);
                 
                 eventos.Add(evento);
                
              }
           }

           return eventos;
        }

        public List<Evento> Listar(DateTime fechaDesde, DateTime fechaHasta)
        {
            List<Evento> eventos = new List<Evento>();

            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            
            DatosParametros datosParametrosFechaDesde = new DatosParametros("@Eve_fechaDesde", SqlDbType.Date, Convert.ToString(fechaDesde));
            vListaParametros.Add(datosParametrosFechaDesde);
            DatosParametros datosParametrosFechaHasta = new DatosParametros("@Eve_fechaHasta", SqlDbType.Date, Convert.ToString(fechaHasta));
            vListaParametros.Add(datosParametrosFechaHasta);

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarEventosPorFecha", vListaParametros);
                        
            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Evento evento = new Evento();

                    //ID
                    evento.ID = Convert.ToInt32(row[0]);
                    //Cliente
                    Usuario usuarioCliente = new Usuario();
                    usuarioCliente.ID = Convert.ToInt32(row[1]);
                    Usuario_DAL usuario_DAL = new Usuario_DAL();
                    usuario_DAL.Consulta(ref usuarioCliente);
                    evento.Cliente = usuarioCliente;
                    //Organizador
                    if (!(row[2] is  DBNull))
                    {
                        Usuario usuarioOrganizador = new Usuario();
                        usuarioOrganizador.ID = Convert.ToInt32(row[2]);
                        usuario_DAL.Consulta(ref usuarioOrganizador);
                        evento.Organizador = usuarioOrganizador;
                    }
                    //FechaDeCreacion
                    evento.FechaDeCreacion = Convert.ToDateTime(row[3]);
                    //FechaDelEvento
                    evento.FechaDelEvento = Convert.ToDateTime(row[4]);
                    //CantidadDeAsistentes
                    evento.CantidadDeAsistentes = Convert.ToInt32(row[5]);
                    //Presupuesto
                    evento.Presupuesto = Convert.ToDouble(row[6]);
                    //ImporteTotal
                    evento.ImporteTotal = Convert.ToDouble(row[7]);
                    //Estado
                    switch (row[8])
                    {
                        case "Nuevo":
                            evento.Estado = EstadoEvento.Nuevo;
                            break;
                        case "Generado":
                            evento.Estado = EstadoEvento.Generado;
                            break;
                        case "EnCurso":
                            evento.Estado = EstadoEvento.EnCurso;
                            break;
                        case "Pendiente":
                            evento.Estado = EstadoEvento.Pendiente;
                            break;
                        case "Cancelado":
                            evento.Estado = EstadoEvento.Cancelado;
                            break;
                        case "Finalizado":
                            evento.Estado = EstadoEvento.Finalizado;
                            break;
                        case "Cerrado":
                            evento.Estado = EstadoEvento.Cerrado;
                            break;
                    }
                    //ListaDeContratos
                    Contrato_DAL contrato_DAL = new Contrato_DAL();
                    evento.ListaDeContratos = contrato_DAL.ListarPorEvento(ref evento);
                    //Calificación
                    if (evento.Estado == EstadoEvento.Cerrado)
                    {
                        Calificacion_DAL calificacion_DAL = new Calificacion_DAL();
                        calificacion_DAL.Consulta(ref evento);
                    }
                    //Comentarios
                    Comentario_DAL comentario_DAL = new Comentario_DAL();
                    comentario_DAL.ListarComentarios(ref evento);
                    eventos.Add(evento);
                }
            }
            return eventos;

        }

        public List<Evento> ListarPendientesDeAsignacion()
        {
            List<Evento> eventos = new List<Evento>();
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarEventosPorUsuario",new List<DatosParametros>());
            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Evento evento = new Evento();

                    //ID
                    evento.ID = Convert.ToInt32(row[0]);
                    //FechaDeCreacion
                    evento.FechaDeCreacion = Convert.ToDateTime(row[3]);
                    //FechaDelEvento
                    evento.FechaDelEvento = Convert.ToDateTime(row[4]);
                    //CantidadDeAsistentes
                    evento.CantidadDeAsistentes = Convert.ToInt32(row[5]);
                    //Presupuesto
                    evento.Presupuesto = Convert.ToDouble(row[6]);
                    //ImporteTotal
                    evento.ImporteTotal = Convert.ToDouble(row[7]);
                    //Cliente
                    Usuario usuarioCliente = new Usuario();
                    usuarioCliente.ID = Convert.ToInt32(row[1]);
                    Usuario_DAL usuario_DAL = new Usuario_DAL();
                    usuario_DAL.Consulta(ref usuarioCliente);
                    evento.Cliente = usuarioCliente;
                             
                    //ListaDeContratos
                    Contrato_DAL contrato_DAL = new Contrato_DAL();
                    evento.ListaDeContratos = contrato_DAL.ListarPorEvento(ref evento);
                    //Estado
                    switch (row[8])
                    {
                        case "Nuevo":
                            evento.Estado = EstadoEvento.Nuevo;
                            break;
                        case "Generado":
                            evento.Estado = EstadoEvento.Generado;
                            break;
                        case "EnCurso":
                            evento.Estado = EstadoEvento.EnCurso;
                            break;
                        case "Pendiente":
                            evento.Estado = EstadoEvento.Pendiente;
                            break;
                        case "Cancelado":
                            evento.Estado = EstadoEvento.Cancelado;
                            break;
                        case "Finalizado":
                            evento.Estado = EstadoEvento.Finalizado;
                            break;
                        case "Cerrado":
                            evento.Estado = EstadoEvento.Cerrado;
                            break;
                    }
                    //Comentarios
                    Comentario_DAL comentario_DAL = new Comentario_DAL();
                    comentario_DAL.ListarComentarios(ref evento);

                    if(evento.Organizador== null && evento.Estado == EstadoEvento.Generado)
                    {
                        eventos.Add(evento);
                    }
                }
            }
            return eventos;
        }        
        
        public void ModificarEvento(ref Evento evento)
        {

            try
            {
                Evento vEvento = evento;
                List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Ev_ID", SqlDbType.Int, Convert.ToString(vEvento.ID)),
                    new DatosParametros("@Ev_ID_Cliente", SqlDbType.Int, Convert.ToString(vEvento.Cliente.ID)),
                    new DatosParametros("@Ev_FechaDeCreacion", SqlDbType.DateTime, Convert.ToString(vEvento.FechaDeCreacion)),
                    new DatosParametros("@Ev_FechaDelEvento", SqlDbType.DateTime, Convert.ToString(vEvento.FechaDelEvento)),
                    new DatosParametros("@Ev_CantidadDeAsistentes", SqlDbType.Int, Convert.ToString(vEvento.CantidadDeAsistentes)),
                    new DatosParametros("@Ev_Presupuesto", SqlDbType.Float, Convert.ToString(vEvento.Presupuesto)),
                    new DatosParametros("@Ev_ImporteTotal", SqlDbType.Float, Convert.ToString(vEvento.ImporteTotal)),
                    new DatosParametros("@Ev_Estado", SqlDbType.VarChar, Convert.ToString(vEvento.Estado))
                };

                if (evento.Organizador != null)
                {
                    DatosParametros datosParametros = new DatosParametros("@Ev_ID_Organizador", SqlDbType.Int, vEvento.Organizador.ID.ToString());
                    vListaParametros.Add(datosParametros);
                }
                Comando.Ejecucion("ModificacionEvento", vListaParametros);
                
                //Contratos
                if (vEvento.ListaDeContratos.Count > 0)
                {
                    Contrato_DAL contrato_DAL = new Contrato_DAL();
                    foreach (Contrato contrato in vEvento.ListaDeContratos)
                    {
                        Contrato c = contrato;
                        contrato_DAL.Modificacion(ref c);
                    }
                }

                //Comentarios
                if (vEvento.Comentarios.Count > 0)
                {
                    Comentario_DAL comentario_DAL = new Comentario_DAL();
                    foreach (Comentario comentario in vEvento.Comentarios)
                    {
                        if (comentario.EsNuevo)
                        {
                            Comentario c = comentario;
                            comentario_DAL.Alta(ref c, ref evento);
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
