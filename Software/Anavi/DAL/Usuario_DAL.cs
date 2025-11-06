using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{
    public class Usuario_DAL
    {
        public void Alta(ref Usuario pUsuario)
        {
            // Crea una instancia del tipo especificado usando el constructor predeterminado de ese tipo.
            Usuario vUsuario;
            GestorIntegridad_DAL vGestorIntegridad = new GestorIntegridad_DAL();
            vUsuario = pUsuario;
            List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Us_NombreUsuario", SqlDbType.VarChar, vUsuario.NombreUsuario),
                    new DatosParametros("@Us_Password", SqlDbType.VarChar, vUsuario.Password),
                    new DatosParametros("@Us_NuevaPassword", SqlDbType.VarChar, vUsuario.NuevaPassword),
                    new DatosParametros("@Us_Nombre", SqlDbType.VarChar, vUsuario.Nombre),
                    new DatosParametros("@Us_Apellido", SqlDbType.VarChar, vUsuario.Apellido),
                    new DatosParametros("@Us_Email", SqlDbType.VarChar, vUsuario.Email),
                    new DatosParametros("@Us_DNI", SqlDbType.VarChar, vUsuario.DNI),
                    new DatosParametros("@Us_Sexo", SqlDbType.VarChar, vUsuario.Sexo),
                    new DatosParametros("@Us_Telefono", SqlDbType.VarChar, vUsuario.Telefono),
                    new DatosParametros("@Us_CUIT", SqlDbType.VarChar, vUsuario.CUIT),
                    new DatosParametros("@Us_Domicilio", SqlDbType.VarChar, vUsuario.Domicilio),
                    new DatosParametros("@Us_TipoUsuario", SqlDbType.VarChar, vUsuario.TipoUsuario),
                    new DatosParametros("@Us_Bloqueado", SqlDbType.Bit, Convert.ToString(vUsuario.Bloqueado)),
                    new DatosParametros("@Us_Habilitado", SqlDbType.Bit, Convert.ToString(vUsuario.Habilitado)),
                    new DatosParametros("@Us_EmailCheck", SqlDbType.Bit, Convert.ToString(vUsuario.EmailCheck)),
                    new DatosParametros("@Us_DigitoVH", SqlDbType.VarChar, "Prueba")
                };
            Comando.Ejecucion("AltaUsuario", vListaParametros);
            Consulta(ref vUsuario);
            Modificacion(ref vUsuario);
            vGestorIntegridad.GuardarDVV("Usuario");
        }

        public void Baja(ref Usuario pUsuario)
        {
            GestorIntegridad_DAL vGestorIntegridad = new GestorIntegridad_DAL();
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Us_NombreUsuario", SqlDbType.VarChar, pUsuario.NombreUsuario),
                new DatosParametros("@Us_Email", SqlDbType.VarChar, pUsuario.Email)
            };
            Comando.Ejecucion("BajaUsuario", vListaParametros);
            Consulta(ref pUsuario);
            CalcularDVH(ref pUsuario);
            Modificacion(ref pUsuario);
            vGestorIntegridad.GuardarDVV("Usuario");
        }

        public void Consulta(ref Usuario pUsuario)
        {
            Usuario vUsuario = pUsuario;

            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Us_Email", SqlDbType.VarChar, vUsuario.Email)
            };
            if (vUsuario.NombreUsuario != "" && vUsuario.NombreUsuario != null)
            {
                vListaParametros.Add(new DatosParametros("@Us_NombreUsuario", SqlDbType.VarChar, vUsuario.NombreUsuario.ToString()));
            };
            if (pUsuario.ID != 0)
            {
                vListaParametros.Add(new DatosParametros("@Us_ID", SqlDbType.Int, vUsuario.ID.ToString()));
            };
            DataTable vDataTable = Comando.EjecucionRetornoDataTable("ConsultaUsuario", vListaParametros);
            if (vDataTable.Rows.Count != 0)
            {
                vUsuario.ID = Convert.ToInt32(vDataTable.Rows[0]["ID"]);
                vUsuario.NombreUsuario = Convert.ToString(vDataTable.Rows[0]["NombreUsuario"]);
                vUsuario.Password = Convert.ToString(vDataTable.Rows[0]["Password"]);
                vUsuario.NuevaPassword = Convert.ToString(vDataTable.Rows[0]["NuevaPassword"]);
                vUsuario.Nombre = Convert.ToString(vDataTable.Rows[0]["Nombre"]);
                vUsuario.Apellido = Convert.ToString(vDataTable.Rows[0]["Apellido"]);
                vUsuario.Email = Convert.ToString(vDataTable.Rows[0]["Email"]);
                vUsuario.DNI = Convert.ToString(vDataTable.Rows[0]["DNI"]);
                vUsuario.Sexo = Convert.ToString(vDataTable.Rows[0]["Sexo"]);
                vUsuario.Telefono = Convert.ToString(vDataTable.Rows[0]["Telefono"]);
                vUsuario.CUIT = Convert.ToString(vDataTable.Rows[0]["CUIT"]);
                vUsuario.Domicilio = Convert.ToString(vDataTable.Rows[0]["Domicilio"]);
                vUsuario.TipoUsuario = Convert.ToString(vDataTable.Rows[0]["TipoUsuario"]);
                vUsuario.FechaAlta = Convert.ToDateTime(vDataTable.Rows[0]["FechaAlta"]);
                vUsuario.IntentosPendientes = Convert.ToInt32(vDataTable.Rows[0]["IntentosPendientes"]);
                vUsuario.Bloqueado = Convert.ToBoolean(vDataTable.Rows[0]["Bloqueado"]);
                vUsuario.Habilitado = Convert.ToBoolean(vDataTable.Rows[0]["Habilitado"]);
                vUsuario.EmailCheck = Convert.ToBoolean(vDataTable.Rows[0]["EmailCheck"]);
                vUsuario.DigitoVH = Convert.ToString(vDataTable.Rows[0]["DigitoVH"]);
                if (vDataTable.Rows[0]["Latitud"] != DBNull.Value) {  
                vUsuario.Latitud = Convert.ToDouble(vDataTable.Rows[0]["Latitud"]);
                }
                if (vDataTable.Rows[0]["Longitud"] != DBNull.Value)
                {
                    vUsuario.Longitud = Convert.ToDouble(vDataTable.Rows[0]["Longitud"]);
                }
                //if (!IsDBNull(vDataTable.Rows(0).Item("DigitoVerificadorH")))
                //    vUsuario.DigitoVH = vDataTable.Rows(0).Item("DigitoVerificadorH");
                Permiso_DAL vPermisoDAL = new Permiso_DAL();
                vUsuario.ListaPermisos = vPermisoDAL.ConsultaVarios(ref vUsuario);
                vUsuario.RazonSocial = Convert.ToString(vDataTable.Rows[0]["RazonSocial"]);
                if(vDataTable.Rows[0]["Imagen"].ToString() != "")
                {
                    Imagen imagen = new Imagen();
                    vUsuario.Imagen = imagen;
                    vUsuario.Imagen.ImagenOriginal = (Byte[])(vDataTable.Rows[0]["Imagen"]);
                }
                //Puntaje promedio
                if (vUsuario.TipoUsuario == "Empleado")
                {
                   List<DatosParametros> vListaParametrosCalcularPuntaje = new List<DatosParametros>
                    {
                       new DatosParametros("@Org_ID_Organizador", SqlDbType.Int, vUsuario.ID.ToString())
                    };
                   object promedioPuntaje = Comando.EjecucionScalar("CalcularPuntajeOrganizador", vListaParametrosCalcularPuntaje);
                   if (!(promedioPuntaje is DBNull))
                {
                    vUsuario.PromedioPuntaje = Convert.ToDouble(promedioPuntaje);
                }                    
                }
            }
            else
            {
                // Si no existe pongo el codigo como vacio=""
                vUsuario.NombreUsuario = "";
            }
        
        }

        public List<Usuario> ConsultaIncremental(ref Usuario pObjeto)
        {
            return null;
        }

        public List<Usuario> ConsultaRango(ref Usuario pObjeto1, ref Usuario pObjeto2)
        {
            return null;
        }

        public List<Usuario> ConsultaVarios(ref Usuario pUsuario)
        {
            List<Usuario> vListaUsuarios = new List<Usuario>();
            Usuario vUsuario = pUsuario;

            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {

                new DatosParametros("@Us_NombreUsuario", SqlDbType.VarChar, vUsuario.NombreUsuario),
                new DatosParametros("@Us_Nombre", SqlDbType.VarChar, vUsuario.Nombre),
                new DatosParametros("@Us_Apellido", SqlDbType.VarChar, vUsuario.Apellido),
                new DatosParametros("@Us_Email", SqlDbType.VarChar, vUsuario.Email),
                new DatosParametros("@Us_DNI", SqlDbType.VarChar, vUsuario.DNI),
                new DatosParametros("@Us_CUIT", SqlDbType.VarChar, vUsuario.CUIT),
                new DatosParametros("@Us_TipoUsuario", SqlDbType.VarChar, vUsuario.TipoUsuario)
            };
    
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ConsultaListaUsuarios", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Usuario usuario = new Usuario();
                    usuario.ID = Convert.ToInt32(row["ID"]);
                    usuario.NombreUsuario = Convert.ToString(row["NombreUsuario"]);
                    usuario.Password = Convert.ToString(row["Password"]);
                    usuario.NuevaPassword = Convert.ToString(row["NuevaPassword"]);
                    usuario.Nombre = Convert.ToString(row["Nombre"]);
                    usuario.Apellido = Convert.ToString(row["Apellido"]);
                    usuario.Email = Convert.ToString(row["Email"]);
                    usuario.DNI = Convert.ToString(row["DNI"]);
                    usuario.Sexo = Convert.ToString(row["Sexo"]);
                    usuario.Telefono = Convert.ToString(row["Telefono"]);
                    usuario.CUIT = Convert.ToString(row["CUIT"]);
                    usuario.Domicilio = Convert.ToString(row["Domicilio"]);
                    usuario.TipoUsuario = Convert.ToString(row["TipoUsuario"]);
                    usuario.FechaAlta = Convert.ToDateTime(row["FechaAlta"]);
                    usuario.IntentosPendientes = Convert.ToInt32(row["IntentosPendientes"]);
                    usuario.Bloqueado = Convert.ToBoolean(row["Bloqueado"]);
                    usuario.Habilitado = Convert.ToBoolean(row["Habilitado"]);
                    usuario.EmailCheck = Convert.ToBoolean(row["EmailCheck"]);
                    usuario.DigitoVH = Convert.ToString(row["DigitoVH"]);
                    if (row["Latitud"] != DBNull.Value)
                    {
                        usuario.Latitud = Convert.ToDouble(row["Latitud"]);
                    }
                    if (row["Longitud"] != DBNull.Value)
                    {
                        usuario.Longitud = Convert.ToDouble(row["Longitud"]);
                    }
                    //if (!IsDBNull(vDataTable.Rows(0).Item("DigitoVerificadorH")))
                    //    vUsuario.DigitoVH = vDataTable.Rows(0).Item("DigitoVerificadorH");
                    Permiso_DAL permisoDAL = new Permiso_DAL();
                    usuario.ListaPermisos = permisoDAL.ConsultaVarios(ref vUsuario);
                    usuario.RazonSocial = Convert.ToString(row["RazonSocial"]);
                    if ((vDataTable.Rows[0]["Imagen"] != DBNull.Value) && usuario.Imagen != null ) {
                        usuario.Imagen.ImagenOriginal = (Byte[])(vDataTable.Rows[0]["Imagen"]);
                    }
                    vListaUsuarios.Add(usuario);
                }
            }

            Permiso_DAL vPermisoDAL = new Permiso_DAL();

            foreach (Usuario i in vListaUsuarios)
            {
                Usuario usuario = i;
                i.ListaPermisos = vPermisoDAL.ConsultaVarios(ref usuario);
            }

            return vListaUsuarios;
        }

        public void Modificacion(ref Usuario pUsuario)
        {
            Usuario vUsuario = pUsuario;
            GestorIntegridad_DAL vGestorIntegridad = new GestorIntegridad_DAL();

            CalcularDVH(ref pUsuario);

            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Us_ID", SqlDbType.Int, Convert.ToString(vUsuario.ID)),
                new DatosParametros("@Us_NombreUsuario", SqlDbType.VarChar, vUsuario.NombreUsuario),
                new DatosParametros("@Us_Password", SqlDbType.VarChar, vUsuario.Password),
                new DatosParametros("@Us_NuevaPassword", SqlDbType.VarChar, vUsuario.NuevaPassword),
                new DatosParametros("@Us_Nombre", SqlDbType.VarChar, vUsuario.Nombre),
                new DatosParametros("@Us_Apellido", SqlDbType.VarChar, vUsuario.Apellido),
                new DatosParametros("@Us_Email", SqlDbType.VarChar, vUsuario.Email),
                new DatosParametros("@Us_DNI", SqlDbType.VarChar, vUsuario.DNI),
                new DatosParametros("@Us_Sexo", SqlDbType.VarChar, vUsuario.Sexo),
                new DatosParametros("@Us_Telefono", SqlDbType.VarChar, vUsuario.Telefono),
                new DatosParametros("@Us_CUIT", SqlDbType.VarChar, vUsuario.CUIT),
                new DatosParametros("@Us_Domicilio", SqlDbType.VarChar, vUsuario.Domicilio),
                new DatosParametros("@Us_TipoUsuario", SqlDbType.VarChar, vUsuario.TipoUsuario),
                new DatosParametros("@Us_FechaAlta", SqlDbType.Date, Convert.ToString( vUsuario.FechaAlta)),
                new DatosParametros("@Us_IntentosPendientes", SqlDbType.BigInt, Convert.ToString(vUsuario.IntentosPendientes)),
                new DatosParametros("@Us_Bloqueado", SqlDbType.Bit, Convert.ToString(vUsuario.Bloqueado)),
                new DatosParametros("@Us_Habilitado", SqlDbType.Bit, Convert.ToString(vUsuario.Habilitado)),
                new DatosParametros("@Us_EmailCheck", SqlDbType.Bit, Convert.ToString(vUsuario.EmailCheck)),
                new DatosParametros("@Us_DigitoVerificadorH", SqlDbType.VarChar, Convert.ToString(vUsuario.DigitoVH)),
                new DatosParametros("@Us_Latitud", SqlDbType.Float, Convert.ToString(vUsuario.Latitud)),
                new DatosParametros("@Us_Longitud", SqlDbType.Float, Convert.ToString(vUsuario.Longitud)),
                new DatosParametros("@Us_RazonSocial", SqlDbType.VarChar, Convert.ToString(vUsuario.RazonSocial)),
            };

            if(vUsuario.Imagen != null)
            {
                DatosParametros datosParametros = new DatosParametros("@Us_Imagen", SqlDbType.Image, vUsuario.Imagen.ImagenOriginal);
                vListaParametros.Add(datosParametros);
            }

            Comando.Ejecucion("ModificacionUsuario", vListaParametros);
            
            vGestorIntegridad.GuardarDVV("Usuario");
        }

        public void CalcularDVH(ref Usuario pUsuario)
        {
            pUsuario.DigitoVH = "";
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.ID;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.NombreUsuario;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Password;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.NuevaPassword;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Nombre;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Apellido;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Email;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.DNI;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Sexo;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Telefono;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.CUIT;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Domicilio;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.TipoUsuario;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.FechaAlta;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.IntentosPendientes;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Bloqueado;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.Habilitado;
            pUsuario.DigitoVH = pUsuario.DigitoVH + pUsuario.EmailCheck;
            GestorCriptografia vGestorCriptografia = new GestorCriptografia();
            pUsuario.DigitoVH = vGestorCriptografia.Hash(pUsuario.DigitoVH);
        }

        public DataTable ConsultarCambios(string pCodigo)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Us_Codigo", SqlDbType.VarChar, pCodigo)
            };

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarCambiosBitacoraUsuario", vListaParametros);
            return vDataTable;
        }
    
    }

}
