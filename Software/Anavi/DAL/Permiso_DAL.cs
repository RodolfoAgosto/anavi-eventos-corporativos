using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using System.Data;

namespace DAL
{
    public class Permiso_DAL
    {       
        public void Alta(ref Familia pFamilia)
        {
            try
            {
                Permiso vPermiso;
                vPermiso = pFamilia;
                List<DatosParametros> vListaParametros = new List<DatosParametros>{
                new DatosParametros("@Per_Codigo", SqlDbType.VarChar, vPermiso.Codigo),
                new DatosParametros("@Per_Nombre", SqlDbType.VarChar, vPermiso.Nombre)
                };
                Comando.Ejecucion("AltaPermiso", vListaParametros);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Baja(ref Familia pFamilia)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Per_Codigo", SqlDbType.VarChar, pFamilia.Codigo)
            };
            Comando.Ejecucion("BajaFamilia", vListaParametros);
        }

        public List<Permiso> ConsultaVarios(ref Permiso pPermiso)
        {
            List<Permiso> vListaPermiso = new List<Permiso>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Per_Codigo", SqlDbType.VarChar, pPermiso.Codigo));
            vListaParametros.Add(new DatosParametros("@Per_Nombre", SqlDbType.VarChar, pPermiso.Nombre));
            if (pPermiso.EsPerfil)
            {
                vListaParametros.Add(new DatosParametros("@Per_EsFamilia", SqlDbType.Bit, Convert.ToString(pPermiso.EsPerfil)));
            }
            else
            {
                vListaParametros.Add(new DatosParametros("@Per_EsFamilia", SqlDbType.Bit, Convert.ToString(pPermiso.EsPerfil)));
            }

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ConsultaListaPermisos", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    if (Convert.ToBoolean(row.ItemArray[2]))
                    { 
                        vListaPermiso.Add(new Familia(Convert.ToString(row.ItemArray[0]), Convert.ToString(row.ItemArray[1])));
                    }
                    else
                    {
                        vListaPermiso.Add(new Patente(Convert.ToString(row.ItemArray[0]), Convert.ToString(row.ItemArray[1])));
                    }
                }
            }

            foreach (Permiso vPermiso in vListaPermiso)
            {
                if (vPermiso.EsPerfil)
                {
                    Familia vFamilia;
                    vFamilia = (Familia)vPermiso;
                    vFamilia.ListaHijos = ConsultarHijos(vFamilia.Codigo);
                }
            }

            return vListaPermiso;
        }

        public List<Permiso> ConsultaVarios(ref Usuario pUsuario)
        {
            List<Permiso> vListaPermiso = new List<Permiso>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>
            {
                new DatosParametros("@Us_Per_Usuario_ID_Usuario", SqlDbType.Int, Convert.ToString(pUsuario.ID))
            };
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarPermisosPorUsuario", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    if (Convert.ToBoolean(row.ItemArray[2]))
                        vListaPermiso.Add(new Familia(Convert.ToString(row.ItemArray[0]), Convert.ToString(row.ItemArray[1])));
                    else
                        vListaPermiso.Add(new Patente(Convert.ToString(row.ItemArray[0]), Convert.ToString(row.ItemArray[1])));
                }
            }

            foreach (Permiso vPermiso in vListaPermiso)
            {
                if (vPermiso.EsPerfil)
                {
                    Familia vFamilia = (Familia)vPermiso;
                    vFamilia.ListaHijos = ConsultarHijos(vPermiso.Codigo);
                }
            }

            return vListaPermiso;
        }

        public List<Permiso> ConsultaTodos()
        {
            List<Permiso> vListaPermiso = new List<Permiso>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ConsultaListaPermisos", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    if (Convert.ToBoolean(row.ItemArray[2]))
                        vListaPermiso.Add(new Familia(Convert.ToString(row.ItemArray[0]), Convert.ToString(row.ItemArray[1])));
                    else
                        vListaPermiso.Add(new Patente(Convert.ToString(row.ItemArray[0]), Convert.ToString(row.ItemArray[1])));
                }
            }

            foreach (Permiso vPermiso in vListaPermiso)
            {
                if (vPermiso.EsPerfil)
                {
                    Familia familia = (Familia)vPermiso;
                    familia.ListaHijos = ConsultarHijos(vPermiso.Codigo);
                }
            }

            return vListaPermiso;
        }

        public void Modificacion(ref Permiso pPermiso)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Per_Codigo", SqlDbType.VarChar, pPermiso.Codigo));
            vListaParametros.Add(new DatosParametros("@Per_Nombre", SqlDbType.VarChar, pPermiso.Nombre));

            Comando.Ejecucion("ModificacionPermiso", vListaParametros);
        }

        public List<Permiso> ConsultarHijos(string pCodigo)
        {
            List<Permiso> vlistaHijos = new List<Permiso>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Per_Codigo", SqlDbType.VarChar, pCodigo));

            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ListarHijos", vListaParametros);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    if (Convert.ToBoolean(row.ItemArray[2]))
                    {
                        Familia vnuevaFamilia = new Familia(Convert.ToString(row.ItemArray[0]), Convert.ToString(row.ItemArray[1]));
                        vnuevaFamilia.ListaHijos = ConsultarHijos(vnuevaFamilia.Codigo);
                        vlistaHijos.Add(vnuevaFamilia);
                    }
                    else
                        vlistaHijos.Add(new Patente(Convert.ToString(row.ItemArray[0]), Convert.ToString(row.ItemArray[1])));
                }
            }
            return vlistaHijos;
        }

        public void EliminarHijos(ref Permiso pPermiso)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Per_Codigo", SqlDbType.VarChar, pPermiso.Codigo));
            Comando.Ejecucion("EliminarHijos", vListaParametros);
        }

        public void AgregarHijo(string pCodigoPadre, string pCodigoHijo)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Per_CodigoPadre", SqlDbType.VarChar, pCodigoPadre));
            vListaParametros.Add(new DatosParametros("@Per_CodigoHijo", SqlDbType.VarChar, pCodigoHijo));
            Comando.Ejecucion("AgregarHijo", vListaParametros);
        }

        public void QuitarHijo(string pCodigoPadre, string pCodigoHijo)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Per_CodigoPadre", SqlDbType.VarChar, pCodigoPadre));
            vListaParametros.Add(new DatosParametros("@Per_CodigoHijo", SqlDbType.VarChar, pCodigoHijo));
            Comando.Ejecucion("QuitarHijo", vListaParametros);
        }
        
        public void AsignarPermisoAUsuario(int pId_Usuario, string pCodigoPermiso)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Usu_Usuario_ID_Usuario", SqlDbType.Int, Convert.ToString(pId_Usuario)));
            vListaParametros.Add(new DatosParametros("@Per_Permiso_Codigo", SqlDbType.VarChar, Convert.ToString(pCodigoPermiso)));
            Comando.Ejecucion("AsignarPermisoAUsuario", vListaParametros);
        }

        public void DesasignarPermisoAUsuario(int pId_Usuario, object pCodigoPermiso)
        {
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            vListaParametros.Add(new DatosParametros("@Usu_Usuario_ID_Usuario", SqlDbType.Int, Convert.ToString(pId_Usuario)));
            vListaParametros.Add(new DatosParametros("@Per_Permiso_Codigo", SqlDbType.VarChar, Convert.ToString(pCodigoPermiso)));
            Comando.Ejecucion("DesasignarPermisoAUsuario", vListaParametros);
        }

    }
}
