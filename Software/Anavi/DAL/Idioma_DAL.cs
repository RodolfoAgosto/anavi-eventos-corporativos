using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Idioma_DAL
    {
        public SqlTransaction Transaccion { get; set; }
       
        public void Alta(ref Idioma pIdioma)
        {
            try
            {
                List<DatosParametros> vListaParametros = new List<DatosParametros>
                {
                    new DatosParametros("@Idi_Nombre", SqlDbType.VarChar, pIdioma.Nombre)
                };
                Comando.Ejecucion("AltaIdioma", vListaParametros);
                DataTable vdt;
                vdt = Comando.EjecucionRetornoDataTable("ConsultarIDIdioma", vListaParametros);
                pIdioma.ID = Convert.ToInt16(vdt.Rows[0].ItemArray[0]);
                Traduccion_DAL vTraduccionDAL = new Traduccion_DAL();
                vTraduccionDAL.CrearTraducciones(pIdioma);

            }
            catch (Exception ex)
            {
               string error =  ex.Message;
            }
        }

        public List<Idioma> ConsultaTodos()
        {
            List<Idioma> vListaIdioma = new List<Idioma>();
            List<DatosParametros> vListaParametros = new List<DatosParametros>();
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ConsultaListaIdiomas", vListaParametros);
            Traduccion_DAL traduccion_DAL = new Traduccion_DAL();

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    Idioma idioma = new BE.Idioma(Convert.ToInt16(row.ItemArray[0]), Convert.ToString(row.ItemArray[1]));
                    idioma.ListaTraducciones = traduccion_DAL.ListarTraducciones(idioma);
                    vListaIdioma.Add(idioma);
                }
            }
            return vListaIdioma;
        }

        public void Actualizar(Idioma pIdioma)
        {
            try
            {
                List<DatosParametros> vListaParametros = new List<DatosParametros>();
                Traduccion_DAL vTraduccionDAL = new Traduccion_DAL();
                foreach (Traduccion vTraduccion in pIdioma.ListaTraducciones)
                {
                    vListaParametros.Clear();
                    vListaParametros.Add(new DatosParametros("@Tra_IDIdioma", SqlDbType.BigInt, Convert.ToString(pIdioma.ID)));
                    vListaParametros.Add(new DatosParametros("@Tra_IDMensaje", SqlDbType.BigInt, Convert.ToString(vTraduccion.IDMensaje)));
                    vListaParametros.Add(new DatosParametros("@Tra_MensajeTraducido", SqlDbType.VarChar, vTraduccion.MensajeTraducido));
                    Comando.Ejecucion("ModificacionTraduccion", vListaParametros);
                }
            }
            catch (Exception ex)
            {
                string v = ex.Message;
            }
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
