using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Control_Inscripcione
{
    public class conexionBD
    {
        private static string servidor = "Control_inscripciones";
        private static string dataBase = "LAB03-DS-EQ15\\SQLEXPRESS";



       public static SqlConnection conectar()
        {
            string cadenaConexion = $"Data Source={dataBase};Initial Catalog={servidor};Integrated Security=True";
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;
        }

    }
}
