using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using System.Text.RegularExpressions;

namespace DAL
{
    public class BackUpRestore_DAL
    {
        private string databaseName;
        private string fullpath;

        private BackUpRestore_DAL()
        {
        }

        private static readonly BackUpRestore_DAL _instancia = new BackUpRestore_DAL();

        public static BackUpRestore_DAL GetInstancia()
        {
            return _instancia;
        }

        public void RealizarBackUp(string pDestino)
        {
            try
            {
                List<DatosParametros> vListaParametros = new List<DatosParametros>();
                //{
                //    new DatosParametros("@Destino", SqlDbType.VarChar, pDestino.Replace("//","/"))
                //};
                DatosParametros datosParametros = new DatosParametros("@Destino", SqlDbType.VarChar, pDestino);

                vListaParametros.Add(datosParametros);
                Comando.Ejecucion("RegistrarBackUp", vListaParametros);
                Comando.Ejecucion("RealizarBackup", vListaParametros);
            }
            catch (Exception ex)
            {
                string m = ex.Message;
            }
        }

        public void RealizarRestore(string pOrigen)
        {
            SqlCommand comm = new SqlCommand();

            try
            {
                comm.Connection = Conexion.ObjetoConexionMaster();
                comm.CommandType = CommandType.Text;
                comm.CommandText = "USE [master] ALTER DATABASE Anavi SET SINGLE_USER WITH ROLLBACK IMMEDIATE;RESTORE DATABASE Anavi FROM DISK = @Origen WITH REPLACE,RECOVERY; ALTER DATABASE Anavi SET MULTI_USER WITH ROLLBACK IMMEDIATE;";


                SqlParameter nuevoParametro = new SqlParameter()
                {
                    SqlDbType = SqlDbType.VarChar,
                    ParameterName = "@Origen",
                    Value = pOrigen
                };
                comm.Parameters.Add(nuevoParametro);

                if (comm.Connection.State != ConnectionState.Open)
                { 
                    comm.Connection.Open();
                };

                comm.ExecuteNonQuery();
                comm.Connection.Close();
            }
            catch (Exception)
            {
               comm.Connection.Close();
            }

        }

        public List<BackUp> ListarBackUp()
        {

            List<BackUp> lista = new List<BackUp>();
            DataTable vDataTable;
            vDataTable = Comando.EjecucionRetornoDataTable("ConsultaListaRestaurador", null/* TODO Change to default(_) if this is not a reference type */);

            if (vDataTable.Rows.Count > 0)
            {
                foreach (DataRow row in vDataTable.Rows)
                {
                    BackUp backUp_SEG = new BackUp()
                    {
                        ID = Convert.ToInt16(row.ItemArray[0]),
                        Path = Convert.ToString(row.ItemArray[1]),
                        Fecha = Convert.ToDateTime(row.ItemArray[2])
                    };
                    lista.Add(backUp_SEG);
                }
            }
            return lista;
        }
    
    }
}
