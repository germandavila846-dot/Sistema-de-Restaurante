using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Sistema_de_Restaurante.Datos
{
    public class conexion 
    {
     
        private string cadenaConexion = "Server=GERMAN\\SQLEXPRESS;Database=RestauranteDB;Trusted_Connection=True;";

        public SqlConnection ObtenerConexion()
        {
            SqlConnection conexion = new SqlConnection(cadenaConexion);
            conexion.Open();
            return conexion;


        }
    }
   
    
}
