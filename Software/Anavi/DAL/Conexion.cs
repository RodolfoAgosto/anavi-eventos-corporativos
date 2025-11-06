using System.Data;
using System.Data.SqlClient;

public class Conexion
{
    // Provee la conexión a la base de datos.
    private static SqlConnection _objetoConexion;
    public static SqlConnection ObjetoConexion(string pStringDeConexion = "Data Source=.\SQLEXPRESS;Initial Catalog=Anavi;Integrated Security=True")
        {
        if (_objetoConexion == null)
        {
            _objetoConexion = new SqlConnection(pStringDeConexion);
        }
        if (_objetoConexion.State == ConnectionState.Closed)
        {
            _objetoConexion.Open();
        }
        return _objetoConexion;
    }
    public static SqlConnection ObjetoConexionMaster(string pStringDeConexion = "Data Source=.;Initial Catalog=master;Integrated Security=True")
    {
        if (_objetoConexion == null)
            _objetoConexion = new SqlConnection(pStringDeConexion);
        if (_objetoConexion.State == ConnectionState.Closed)
        {
            _objetoConexion.Open();
        }
        return _objetoConexion;
    }
}

