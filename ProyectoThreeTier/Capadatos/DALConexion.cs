using System.Data;
using System.Data.SqlClient;

namespace Capadatos
{
    public class DALConexion
    {
        private SqlConnection Conexion = new SqlConnection(
            "Data Source=DESKTOP-68JDOQ8\\SQLEXPRESS;Initial Catalog=BD_TEST;Integrated Security=True");

        public SqlConnection OpenConnection()
        {
            if (Conexion.State == ConnectionState.Closed)
                Conexion.Open();
            return Conexion;
        }

        public SqlConnection CloseConnection()
        {
            if (Conexion.State == ConnectionState.Open)
                Conexion.Close();
            return Conexion;
        }
    }
}