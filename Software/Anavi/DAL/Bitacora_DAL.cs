using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using System.Data;

namespace DAL
{
    public class Bitacora_DAL
    {
        public void Alta(ref Bitacora pObjeto)
        {
            try
            {
                // Crea una instancia del tipo especificado usando el constructor predeterminado de ese tipo.
                Bitacora vBitacora;
                vBitacora = pObjeto;
                List<DatosParametros> vListaParametros = new List<DatosParametros>()
                {
                    new DatosParametros("@Bit_CodigoUsuario", SqlDbType.VarChar, vBitacora.CodigoUsuario),
                    new DatosParametros("@Bit_CodigoBitacora", SqlDbType.VarChar, vBitacora.CodigoBitacora),
                    new DatosParametros("@Bit_Informacion", SqlDbType.VarChar, vBitacora.Informacion),
                    new DatosParametros("@Bit_TipoDeObjeto", SqlDbType.VarChar, vBitacora.TipoDeObjeto),
                    new DatosParametros("@Bit_IdentificadorDeObjeto", SqlDbType.VarChar, vBitacora.IdentificadorDeObjeto)
                };
                Comando.Ejecucion("RegistrarBitacora", vListaParametros);
            }
            catch (Exception)
            {
            }
        }

        public void Alta(ref UsuarioBitacora usuarioBitacora)
        {
            try
            {
                UsuarioBitacora vUsuario = usuarioBitacora;
                List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@BitUs_ID_Usuario", SqlDbType.Int, vUsuario.ID.ToString()),
                    new DatosParametros("@BitUs_NombreUsuario", SqlDbType.VarChar, vUsuario.NombreUsuario),
                    new DatosParametros("@BitUs_Password", SqlDbType.VarChar, vUsuario.Password),
                    new DatosParametros("@BitUs_NuevaPassword", SqlDbType.VarChar, vUsuario.NuevaPassword),
                    new DatosParametros("@BitUs_Nombre", SqlDbType.VarChar, vUsuario.Nombre),
                    new DatosParametros("@BitUs_Apellido", SqlDbType.VarChar, vUsuario.Apellido),
                    new DatosParametros("@BitUs_Email", SqlDbType.VarChar, vUsuario.Email),
                    new DatosParametros("@BitUs_DNI", SqlDbType.VarChar, vUsuario.DNI),
                    new DatosParametros("@BitUs_Sexo", SqlDbType.VarChar, vUsuario.Sexo),
                    new DatosParametros("@BitUs_Telefono", SqlDbType.VarChar, vUsuario.Telefono),
                    new DatosParametros("@BitUs_CUIT", SqlDbType.VarChar, vUsuario.CUIT),
                    new DatosParametros("@BitUs_Domicilio", SqlDbType.VarChar, vUsuario.Domicilio),
                    new DatosParametros("@BitUs_TipoUsuario", SqlDbType.VarChar, vUsuario.TipoUsuario),
                    new DatosParametros("@BitUs_FechaAlta", SqlDbType.Date, vUsuario.FechaAlta.ToString()),
                    new DatosParametros("@BitUs_IntentosPendientes", SqlDbType.Int, vUsuario.IntentosPendientes.ToString()),
                    new DatosParametros("@BitUs_Bloqueado", SqlDbType.Bit, Convert.ToString(vUsuario.Bloqueado)),
                    new DatosParametros("@BitUs_Habilitado", SqlDbType.Bit, Convert.ToString(vUsuario.Habilitado)),
                    new DatosParametros("@BitUs_EmailCheck", SqlDbType.Bit, Convert.ToString(vUsuario.EmailCheck)),
                    new DatosParametros("@BitUs_RazonSocial", SqlDbType.VarChar, vUsuario.RazonSocial),
                    new DatosParametros("@BitUs_UsuarioRegistrador", SqlDbType.VarChar, vUsuario.UsuarioRegistrador)
                };
                Comando.Ejecucion("RegistrarBitacoraUsuario", vListaParametros);
            }
            catch (Exception)
            {
            }

        }

        public List<Bitacora> ListarBitacoras(Bitacora pBitacora, DateTime pFechaHasta)
        {
            try
            {                               
                List<DatosParametros> vListaParametros = new List<DatosParametros>
                {                 
                    new DatosParametros("@Bit_FechaDesde", SqlDbType.DateTime, Convert.ToString(pBitacora.Fecha)),
                    new DatosParametros("@Bit_FechaHasta", SqlDbType.DateTime, Convert.ToString(pFechaHasta)),
                    new DatosParametros("@Bit_CodigoUsuario", SqlDbType.VarChar, pBitacora.CodigoUsuario),
                    new DatosParametros("@Bit_TipoBitacora", SqlDbType.VarChar, pBitacora.Tipo),
                    new DatosParametros("@Bit_CodigoBitacora", SqlDbType.VarChar, pBitacora.CodigoBitacora),
                    new DatosParametros("@Bit_TipoDeObjeto", SqlDbType.VarChar, pBitacora.TipoDeObjeto),
                    new DatosParametros("@Bit_IdentificadorDeObjeto", SqlDbType.VarChar, pBitacora.IdentificadorDeObjeto)
                };

                DataTable vDataTable;
                vDataTable = Comando.EjecucionRetornoDataTable("ListarBitacora", vListaParametros);
                List<Bitacora> vListaBitacora = new List<Bitacora>();
                
                if (vDataTable.Rows.Count > 0)
                {
                    foreach (DataRow row in vDataTable.Rows)
                    {
                        Bitacora vNuevaBitacora = new Bitacora()
                        {
                            ID = Convert.ToInt32(row.ItemArray[0]),
                            CodigoUsuario = Convert.ToString(row.ItemArray[1]),
                            Fecha = Convert.ToDateTime(row.ItemArray[2]),
                            Tipo = Convert.ToString(row.ItemArray[3]),
                            CodigoBitacora = Convert.ToString(row.ItemArray[4]),
                            Detalle = Convert.ToString(row.ItemArray[5]),
                            Informacion = Convert.ToString(row.ItemArray[6]),
                            TipoDeObjeto = Convert.ToString(row.ItemArray[7]),
                            IdentificadorDeObjeto = Convert.ToString(row.ItemArray[8])
                        };
                        vListaBitacora.Add(vNuevaBitacora);
                    }
                }
                return vListaBitacora;
            }
            catch (Exception ex)
            {
                string m = ex.Message;
                return null;
            }
        }
   
        public List<UsuarioBitacora> ListarCambios(Usuario usuario)
        {

            List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Us_ID_Usuario", SqlDbType.Int, Convert.ToString(usuario.ID))
                };

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarBitacoraUsuario", vListaParametros);
            List<UsuarioBitacora> listaUsuarioBitacora = new List<UsuarioBitacora>();
            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    UsuarioBitacora nuevoUsuarioBitacora = new UsuarioBitacora();
                    nuevoUsuarioBitacora.ID_Bitacora = Convert.ToInt32(row.ItemArray[0]);
                    nuevoUsuarioBitacora.ID = Convert.ToInt32(row.ItemArray[1]);
                    nuevoUsuarioBitacora.NombreUsuario = Convert.ToString(row.ItemArray[2]);
                    nuevoUsuarioBitacora.Password = Convert.ToString(row.ItemArray[3]);
                    nuevoUsuarioBitacora.NuevaPassword = Convert.ToString(row.ItemArray[4]);
                    nuevoUsuarioBitacora.Nombre = Convert.ToString(row.ItemArray[5]);
                    nuevoUsuarioBitacora.Apellido = Convert.ToString(row.ItemArray[6]);
                    nuevoUsuarioBitacora.Email = Convert.ToString(row.ItemArray[7]);
                    nuevoUsuarioBitacora.DNI = Convert.ToString(row.ItemArray[8]);
                    nuevoUsuarioBitacora.Sexo = Convert.ToString(row.ItemArray[9]);
                    nuevoUsuarioBitacora.Telefono = Convert.ToString(row.ItemArray[10]);
                    nuevoUsuarioBitacora.CUIT = Convert.ToString(row.ItemArray[11]);
                    nuevoUsuarioBitacora.Domicilio = Convert.ToString(row.ItemArray[12]);
                    nuevoUsuarioBitacora.TipoUsuario = Convert.ToString(row.ItemArray[13]);
                    nuevoUsuarioBitacora.FechaAlta = Convert.ToDateTime(row.ItemArray[14]);
                    nuevoUsuarioBitacora.IntentosPendientes = Convert.ToInt32(row.ItemArray[15]);
                    nuevoUsuarioBitacora.Bloqueado = Convert.ToBoolean(row.ItemArray[16]);
                    nuevoUsuarioBitacora.Habilitado = Convert.ToBoolean(row.ItemArray[17]);
                    nuevoUsuarioBitacora.EmailCheck = Convert.ToBoolean(row.ItemArray[18]);
                    nuevoUsuarioBitacora.RazonSocial = Convert.ToString(row.ItemArray[19]);
                    nuevoUsuarioBitacora.UsuarioRegistrador = Convert.ToString(row.ItemArray[20]);
                    nuevoUsuarioBitacora.FechaDeRegistro = Convert.ToDateTime(row.ItemArray[21]);
                    listaUsuarioBitacora.Add(nuevoUsuarioBitacora);
                }
            }
            return listaUsuarioBitacora;

        }

    }
}
