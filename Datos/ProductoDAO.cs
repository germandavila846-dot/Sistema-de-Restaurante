using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Sistema_de_Restaurante.Entidades;

namespace Sistema_de_Restaurante.Datos
{
    public class ProductoDAO
    {

        conexion conexion = new conexion();

        public DataTable ObtenerProductos() 
        {
         DataTable dt = new DataTable();
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_ObtenerProductos", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(dt);
            }
            return dt;

        }
        public void insertarProductos(Producto producto)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Nombre", producto.nombre);
                cmd.Parameters.AddWithValue("@Precio", producto.precio);
                cmd.Parameters.AddWithValue("@CategoriaId", producto.categoriaID);
                cmd.Parameters.AddWithValue("@Disponible", producto.disponible);
                
                cmd.ExecuteNonQuery();
            }
        }

        public void ActualizarProducto(Producto producto)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductoId", producto.productoID);
                cmd.Parameters.AddWithValue("@Nombre", producto.nombre);
                cmd.Parameters.AddWithValue("@Precio", producto.precio);
                cmd.Parameters.AddWithValue("@CategoriaId", producto.categoriaID);
                cmd.Parameters.AddWithValue("@Disponible", producto.disponible);
                cmd.ExecuteNonQuery();
            }
        }
        public void EliminarProducto(int productoID)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarProducto", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductoId", productoID);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
