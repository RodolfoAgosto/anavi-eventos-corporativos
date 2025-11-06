using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{
    public class Traduccion_DAL
    {
        public SqlTransaction Transaccion { get; set; }

        public void CrearTraducciones(Idioma pIdioma)
        {
            try
            {
                DataTable vDTMensajes;
                List<DatosParametros> vParametros = new List<DatosParametros>();
                vDTMensajes = Comando.EjecucionRetornoDataTable("ListarMensajes", vParametros);
                foreach (DataRow vMensaje in vDTMensajes.Rows)
                {
                    vParametros.Clear();
                    vParametros.Add(new DatosParametros("@Tra_IDIdioma", SqlDbType.Int,Convert.ToString(pIdioma.ID)));
                    vParametros.Add(new DatosParametros("@Tra_IDMensaje", SqlDbType.Int, Convert.ToString(vMensaje.ItemArray[0])));
                    vParametros.Add(new DatosParametros("@Tra_MensajeTraducido", SqlDbType.NVarChar, Convert.ToString(vMensaje.ItemArray[2])));
                    Comando.Ejecucion("AltaTraduccion", vParametros);
                };
            }
            catch (Exception ex)
            {
                string v = ex.Message;
            }
        }

        public List<Traduccion> ListarTraducciones(Idioma pIdioma)
        {
            List<Traduccion> vlistaTraducciones = new List<Traduccion>();
            DataTable dt;
            List<DatosParametros> vParametros = new List<DatosParametros>()
            {
                new DatosParametros("@Tra_IDIdioma", SqlDbType.BigInt, Convert.ToString(pIdioma.ID))
            };
            dt = Comando.EjecucionRetornoDataTable("ListarTraduccionesPorIdioma", vParametros);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow vRow in dt.Rows)
                {
                    vlistaTraducciones.Add(new Traduccion(Convert.ToInt16(vRow.ItemArray[0]), Convert.ToString(vRow.ItemArray[1]), Convert.ToString(vRow.ItemArray[2]), Convert.ToString(vRow.ItemArray[3]), Convert.ToString(vRow.ItemArray[4])));
                }
                return vlistaTraducciones;
            }
            return null;
        }

        public List<Traduccion> ListarTraducciones(Idioma pIdioma, string pPropietario)
        {
            List<Traduccion> vlistaTraducciones = new List<Traduccion>();
            DataTable dt;
            List<DatosParametros> vParametros = new List<DatosParametros>()
            {
               new DatosParametros("@Tra_IDIdioma", SqlDbType.BigInt, Convert.ToString(pIdioma.ID)),
               new DatosParametros("@Men_Propietario", SqlDbType.VarChar, pPropietario)
            };
            dt = Comando.EjecucionRetornoDataTable("ListarTraduccionesPorPropietario", vParametros);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow vRow in dt.Rows) { 
                    vlistaTraducciones.Add(new Traduccion(Convert.ToInt16(vRow.ItemArray[0]), Convert.ToString(vRow.ItemArray[1]), Convert.ToString(vRow.ItemArray[2]), Convert.ToString(vRow.ItemArray[3]), Convert.ToString(vRow.ItemArray[4])));
                }
                return vlistaTraducciones;
            }
            return null;
        }

        public void IniciarTransaccion()
        {
            SqlConnection _conexion = Conexion.ObjetoConexion();
            this.Transaccion = _conexion.BeginTransaction();
        }

        public void Commit()
        {
            this.Transaccion.Commit();
        }

        public void RollBack()
        {
            this.Transaccion.Rollback();
        }
    }

}
