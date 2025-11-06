using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class Servicio_DAL
    {
        public void Alta(ref Servicio pServicio)
        {
            try
            {
                List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Se_ID_Usuario", SqlDbType.Int, Convert.ToString(pServicio.Usuario.ID)),
                    new DatosParametros("@Se_Nombre", SqlDbType.VarChar, pServicio.Nombre),
                    new DatosParametros("@Se_Descripcion", SqlDbType.VarChar, pServicio.Descripcion),
                    new DatosParametros("@Se_PrecioMinimo", SqlDbType.Float, pServicio.PrecioMinimo.ToString()),
                    new DatosParametros("@Se_CapacidadDeAsistentes", SqlDbType.Int, Convert.ToString(pServicio.CapacidadDeAsistentes)),
                    new DatosParametros("@Se_Disponible", SqlDbType.Bit, pServicio.Disponible.ToString())
                };
                int v = (int)pServicio.Tipo;
                string vs = v.ToString();
                DatosParametros nuevoParametro = new DatosParametros("@Se_Tipo", SqlDbType.VarChar, vs);
                vListaParametros.Add(nuevoParametro);
                pServicio.ID = Convert.ToInt32(Comando.EjecucionScalar("AltaServicio", vListaParametros));
                
                if (pServicio.ListaImagenes.Count() > 0)
                {
                    foreach (Imagen i in pServicio.ListaImagenes)
                    {
                        vListaParametros.Clear();
                        vListaParametros.Add(new DatosParametros("@Im_ID_Servicio", SqlDbType.Int, pServicio.ID.ToString()));
                        vListaParametros.Add(new DatosParametros("@Im_Imagen", SqlDbType.Image,i.ImagenOriginal));
                        Comando.EjecucionScalar("AltaImagenServicio", vListaParametros);
                    }
                }
            }
            catch (Exception)
            {
            }
        }
        public void Modificacion(ref Servicio pServicio)
        {
            try
            {
                Servicio vServicio = pServicio;
                List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Se_ID", SqlDbType.Int, Convert.ToString(pServicio.ID)),
                    new DatosParametros("@Se_ID_Usuario", SqlDbType.Int, Convert.ToString(pServicio.Usuario.ID)),
                    new DatosParametros("@Se_Nombre", SqlDbType.VarChar, pServicio.Nombre),
                    new DatosParametros("@Se_Descripcion", SqlDbType.VarChar, pServicio.Descripcion),
                    new DatosParametros("@Se_PrecioMinimo", SqlDbType.Float, pServicio.PrecioMinimo.ToString()),
                    new DatosParametros("@Se_CapacidadDeAsistentes", SqlDbType.Int, Convert.ToString(pServicio.CapacidadDeAsistentes)),
                    new DatosParametros("@Se_Disponible", SqlDbType.Bit, pServicio.Disponible.ToString())
                };

                int v = (int)pServicio.Tipo;
                string vs = v.ToString();
                DatosParametros nuevoParametro = new DatosParametros("@Se_Tipo", SqlDbType.VarChar, vs);
                vListaParametros.Add(nuevoParametro);
                Comando.Ejecucion("ModificacionServicio", vListaParametros);
                vListaParametros.Clear();
                //Borra las imagenes existentes.
                vListaParametros.Clear();
                vListaParametros.Add(new DatosParametros("@Im_ID_Servicio", SqlDbType.Int, vServicio.ID.ToString()));
                Comando.Ejecucion("BajaImagenServicio", vListaParametros);
                //Agrega las nuevas imagenes.
                if (vServicio.ListaImagenes.Count() > 0)
                {
                    foreach (Imagen i in vServicio.ListaImagenes)
                    {
                        vListaParametros.Clear();
                        vListaParametros.Add(new DatosParametros("@Im_ID_Servicio", SqlDbType.Int, vServicio.ID.ToString()));
                        vListaParametros.Add(new DatosParametros("@Im_Imagen", SqlDbType.Image, i.ImagenOriginal));
                        Comando.Ejecucion("AltaImagenServicio", vListaParametros);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void Consulta(ref Servicio servicio)
        {
            //Consulta en la Base de Datos
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Se_ID_Servicio", SqlDbType.Int, servicio.ID.ToString())
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ConsultarServicio", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                //Usuario
                Usuario usuario = new Usuario();
                usuario.ID = Convert.ToInt32(vDataTable.Rows[0]["ID_Usuario"]);
                Usuario_DAL usuario_DAL = new Usuario_DAL();
                usuario_DAL.Consulta(ref usuario);
                servicio.Usuario = usuario;
                //Nombre
                servicio.Nombre = Convert.ToString(vDataTable.Rows[0]["Nombre"]);
                //Tipo
                servicio.Tipo = (TipoDeServicio)Enum.Parse(typeof(TipoDeServicio), Convert.ToString(vDataTable.Rows[0]["Tipo"]), true);
                //Descripcion
                servicio.Descripcion = Convert.ToString(vDataTable.Rows[0]["Descripcion"]);
                //PrecioMinimo
                servicio.PrecioMinimo = Convert.ToDouble(vDataTable.Rows[0]["PrecioMinimo"]);
                //CapacidadDeAsistentes
                servicio.CapacidadDeAsistentes = Convert.ToInt32(vDataTable.Rows[0]["CapacidadDeAsistentes"]);
                //Disponible
                servicio.Disponible =  Convert.ToBoolean(vDataTable.Rows[0]["Habilitado"]);
                //PorcentajeDeReferencia
                servicio.PorcentajeDeReferencia = Convert.ToDouble(vDataTable.Rows[0]["PorcentajeDeReferencia"]);
                //Agrega las imagenes al servicio.
                List<Imagen> listaImagenes = new List<Imagen>();
                vListaParametros.Clear();
                vListaParametros.Add(new DatosParametros("@Im_ID_Servicio", SqlDbType.Int, servicio.ID.ToString()));
                DataTable vDataTableImagenes;
                vDataTableImagenes = Comando.EjecucionRetornoDataTable("ListarImagenesPorServicio", vListaParametros);
                if (vDataTableImagenes.Rows.Count > 0)
                {
                    foreach (DataRow rowImagenes in vDataTableImagenes.Rows)
                    {
                        Imagen nuevaImagen = new Imagen();
                        nuevaImagen.ID = Convert.ToInt32(rowImagenes[0]);
                        nuevaImagen.ImagenOriginal = (byte[])rowImagenes[2];
                        listaImagenes.Add(nuevaImagen);
                    }
                }
                servicio.ListaImagenes = listaImagenes;
                //Puntaje promedio
                List<DatosParametros> vListaParametrosCalcularPuntaje = new List<DatosParametros>
                {
                new DatosParametros("@Ser_ID_Servicio", SqlDbType.Int, servicio.ID.ToString())
                };                              
                object promedioPuntaje = Comando.EjecucionScalar("CalcularPuntajeServicio", vListaParametrosCalcularPuntaje);
                if (!(promedioPuntaje is DBNull))
                {
                    servicio.PromedioPuntaje = Convert.ToDouble(promedioPuntaje);
                }

            }
            else
            {
                // Si no existe pongo el codigo como vacio=""
                servicio.Nombre = "";
            }

        }
        public void ConsultaPorcentajeDeReferencia(ref Servicio servicio)
        {
            //Consulta en la Base de Datos
            int v = (int)servicio.Tipo;
            string vs = v.ToString();
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@TdS_ID", SqlDbType.Int, vs)
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ConsultaPorcentajeDeReferencia", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                //PorcentajeDeReferencia
                servicio.PorcentajeDeReferencia = Convert.ToDouble(vDataTable.Rows[0]["PorcentajeDeReferencia"]);
            }
            else
            {
                // Si no existe pongo el codigo como vacio=""
                servicio.Nombre = "";
            }
        }
        public List<Servicio> ListarServiciosPorProveedor(ref Servicio pServicio)
        {
            List<Servicio> vListaServicio = new List<Servicio>();
            Servicio vServicio = pServicio;

            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Se_ID_Usuario", SqlDbType.Int, vServicio.Usuario.ID.ToString())
            };

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarServicioPorProveedor", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Usuario usuario = new Usuario();
                    usuario.ID = Convert.ToInt32(row[1]);
                    Usuario_DAL usuario_DAL = new Usuario_DAL();
                    usuario_DAL.Consulta(ref usuario);
                    Servicio nuevoServicio = new Servicio(Convert.ToInt32(row[0]), usuario, Convert.ToString(row[2]), Convert.ToString(row[3]), Convert.ToString(row[4]), Convert.ToDouble(row[5]), Convert.ToInt32(row[6]), Convert.ToBoolean(row[7]), Convert.ToDouble(row[8]));
                    //Agrega las imagenes al servicio.
                    List<Imagen> listaImagenes = new List<Imagen>();
                    vListaParametros.Clear();
                    vListaParametros.Add(new DatosParametros("@Im_ID_Servicio", SqlDbType.Int,nuevoServicio.ID.ToString()));
                    DataTable vDataTableImagenes;
                    vDataTableImagenes = Comando.EjecucionRetornoDataTable("ListarImagenesPorServicio", vListaParametros);
                    if(vDataTableImagenes.Rows.Count > 0)
                    {
                        foreach (DataRow rowImagenes in vDataTableImagenes.Rows)
                        {
                            Imagen nuevaImagen = new Imagen();
                            nuevaImagen.ID = Convert.ToInt32(rowImagenes[0]);
                            nuevaImagen.ImagenOriginal = (byte[])rowImagenes[2];
                            listaImagenes.Add(nuevaImagen);
                        }
                    }
                    nuevoServicio.ListaImagenes = listaImagenes;
                    //Puntaje promedio
                    List<DatosParametros> vListaParametrosCalcularPuntaje = new List<DatosParametros>
                    {
                       new DatosParametros("@Ser_ID_Servicio", SqlDbType.Int, nuevoServicio.ID.ToString())
                    };
                    object promedioPuntaje = Comando.EjecucionScalar("CalcularPuntajeServicio", vListaParametrosCalcularPuntaje);
                    if (!(promedioPuntaje is DBNull))
                    {
                        nuevoServicio.PromedioPuntaje = Convert.ToDouble(promedioPuntaje);
                    }

                    vListaServicio.Add(nuevoServicio);
                }
            }
            return vListaServicio;
        }
        public List<Servicio> ListarServicios(ref Servicio pServicio)
        {
            List<Servicio> vListaServicio = new List<Servicio>();

            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            if(pServicio.ID != 0)
            {
                DatosParametros  nuevoParametro = new DatosParametros("@Ser_ID", SqlDbType.Int, pServicio.ID.ToString());
                vListaParametros.Add(nuevoParametro);
            }
            if (pServicio.Usuario != null)
            {
                DatosParametros nuevoParametro = new DatosParametros("@Ser_ID_Usuario", SqlDbType.Int, pServicio.Usuario.ID.ToString());
                vListaParametros.Add(nuevoParametro);
            }
            int v = (int)pServicio.Tipo;
            string vs = v.ToString();
            DatosParametros nuevoParametroTipo = new DatosParametros("@Ser_Tipo", SqlDbType.VarChar, vs);
            vListaParametros.Add(nuevoParametroTipo);
            
            DatosParametros datosParametros = new DatosParametros("@Ser_Habilitado", SqlDbType.Bit, pServicio.Disponible.ToString());
            vListaParametros.Add(datosParametros);
                    
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarServicios", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Usuario usuario = new Usuario();
                    usuario.ID = Convert.ToInt32(row[1]);
                    Usuario_DAL usuario_DAL = new Usuario_DAL();
                    usuario_DAL.Consulta(ref usuario);
                    Servicio nuevoServicio = new Servicio(Convert.ToInt32(row[0]), usuario, Convert.ToString(row[2]), Convert.ToString(row[3]), Convert.ToString(row[4]), Convert.ToDouble(row[5]), Convert.ToInt32(row[6]), Convert.ToBoolean(row[7]), Convert.ToDouble(row[8]));
                    //Agrega las imagenes al servicio.
                    List<Imagen> listaImagenes = new List<Imagen>();
                    vListaParametros.Clear();
                    vListaParametros.Add(new DatosParametros("@Im_ID_Servicio", SqlDbType.Int, nuevoServicio.ID.ToString()));
                    DataTable vDataTableImagenes;
                    vDataTableImagenes = Comando.EjecucionRetornoDataTable("ListarImagenesPorServicio", vListaParametros);
                    if (vDataTableImagenes.Rows.Count > 0)
                    {
                        foreach (DataRow rowImagenes in vDataTableImagenes.Rows)
                        {
                            Imagen nuevaImagen = new Imagen();
                            nuevaImagen.ID = Convert.ToInt32(rowImagenes[0]);
                            nuevaImagen.ImagenOriginal = (byte[])rowImagenes[2];
                            listaImagenes.Add(nuevaImagen);
                        }
                    }
                    nuevoServicio.ListaImagenes = listaImagenes;
                    //Puntaje promedio
                    List<DatosParametros> vListaParametrosCalcularPuntaje = new List<DatosParametros>
                    {
                       new DatosParametros("@Ser_ID_Servicio", SqlDbType.Int, nuevoServicio.ID.ToString())
                    };                    
                    object promedioPuntaje = Comando.EjecucionScalar("CalcularPuntajeServicio", vListaParametrosCalcularPuntaje);
                    if (!(promedioPuntaje is DBNull))
                    {
                        nuevoServicio.PromedioPuntaje = Convert.ToDouble(promedioPuntaje);
                    }

                    vListaServicio.Add(nuevoServicio);
                }
            }
            return vListaServicio;
        }

    }
}
