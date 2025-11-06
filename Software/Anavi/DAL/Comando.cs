using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

public class Comando
{
    // Provee la responsabilidad de administrar los SqlCommand que necesiten para la efectiva ejecución de las acciones en la base de datos.

    /* La siguiente funcion es privada y permite obtener un objeto comando listo para ser utilizado (Es llamada por otros métodos de esta clase).*/
    private static SqlCommand _objetoComando;
    private static SqlCommand ObtenerComando(string pNombreProcedimiento, SqlConnection pConexion, List<DatosParametros> pParametros)
    {
        _objetoComando = new SqlCommand
        {
            CommandText = pNombreProcedimiento,
            Connection = pConexion,
            CommandType = CommandType.StoredProcedure
        };
        if (pParametros != null)
        {
            foreach (DatosParametros vParam in pParametros)
            {
                SqlParameter vNuevoParametro = new SqlParameter
                {
                    SqlDbType = vParam.TipoParametro,
                    ParameterName = vParam.NombreParametro,
                    Value = vParam.Valor
                };
                if(vParam.ValorByte != null)
                {
                    vNuevoParametro.Value = vParam.ValorByte;
                }
                _objetoComando.Parameters.Add(vNuevoParametro);
            }
        }
        return _objetoComando;
    }

    /* Se utiliza para crear realizar una consulta que puede devolver varios registros(Devuelve un objeto DataTable).
     * Es posible generar una lista de objetos a partir del DataTable devuelto.*/
    public static DataTable EjecucionRetornoDataTable(string pNombreProcedimiento, List<DatosParametros> pParametros)
    {
        try
        {
            /* Creo el DataAdapter pasandole el objeto Comando al constructor. 
               Para ello debo llamar a la funcion obtenerComando de esta misma clase.*/
            SqlDataAdapter vDataAdapter = new SqlDataAdapter(ObtenerComando(pNombreProcedimiento, Conexion.ObjetoConexion(), pParametros));
            DataTable vDataTable = new DataTable();
            vDataAdapter.Fill(vDataTable);
            return vDataTable;
        }
        catch (Exception ex)
        {            
            throw ex;
        }
    }

    /* EN REVISION (Similar a la definida previamente pero permite utilizar una transaccion.*/
    public static DataTable EjecucionRetornoDataTable(string pNombreProcedimiento, List<DatosParametros> pParametros, ref SqlTransaction pTransaccion)
    {
        // Creo el DataAdapter pasandole el objeto Comando al constructor. Para ellos debo llamar a la funcion obtenerComando de esta clase.
        SqlCommand vComando;
        vComando = ObtenerComando(pNombreProcedimiento, Conexion.ObjetoConexion(null/* TODO Change to default(_) if this is not a reference type */), pParametros);
        vComando.Transaction = pTransaccion;
        SqlDataAdapter vDataAdapter = new SqlDataAdapter(vComando);
        DataTable vDataTable = new DataTable();
        vDataAdapter.Fill(vDataTable);
        return vDataTable;
    }

    /* Ejecuta la consulta y devuelve la primera columna de la primera fila del conjunto de resultados que devuelve la consulta. 
     * Se ignoran columnas o filas adicionales.*/
    public static object EjecucionScalar(string pNombreProcedimiento, List<DatosParametros> pParametros)
    {
        try
        {
            return ObtenerComando(pNombreProcedimiento, Conexion.ObjetoConexion(), pParametros).ExecuteScalar();
        }
        catch (Exception ex)
        {            
            return ex;
        }
    }

    public static void Ejecucion(string pNombreProcedimiento, List<DatosParametros> pParametros)
    {
        try
        {
            if (pNombreProcedimiento == "RestaurarBaseAuzonia")
            {
                ObtenerComando(pNombreProcedimiento, Conexion.ObjetoConexionMaster(), pParametros).ExecuteNonQuery();
            }
            else
            {
                ObtenerComando(pNombreProcedimiento, Conexion.ObjetoConexion(), pParametros).ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            string v = ex.Message;
        }
    }
       
    /* Ejecuta una instrucción Transact-SQL contra la conexión.*/
    public static void Ejecucion(string pNombreProcedimiento, List<DatosParametros> pParametros, ref SqlTransaction pTransaccion)
    {
        try
        {
            SqlCommand vComando;
            vComando = ObtenerComando(pNombreProcedimiento, Conexion.ObjetoConexion(null/* TODO Change to default(_) if this is not a reference type */), pParametros);
            vComando.Transaction = pTransaccion;
            vComando.ExecuteNonQuery();
        }
        catch (Exception)
        {
        }
    }

}
