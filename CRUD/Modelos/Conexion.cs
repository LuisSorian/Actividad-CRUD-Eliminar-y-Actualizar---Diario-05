using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Modelos
{
    public class Conexion
    {
        private static string servidor = "LAB03-DS-EQ14\\SQLEXPRESS";
        private static string basededatos = "LuisCrud";

        public static SqlConnection conectar()
        {
            string cadena = $"Data source={servidor};Initial Catalog={basededatos};Integrated Security = true;";
            SqlConnection conexion = new SqlConnection(cadena);
            conexion.Open();
            return conexion;

        }
    }
}
