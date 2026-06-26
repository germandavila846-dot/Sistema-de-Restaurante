using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using Sistema_de_Restaurante.Entidades;

namespace Sistema_de_Restaurante.Datos
{
    public  class CategoriaDAO
    {
        conexion conexion = new conexion();
        public DataTable ObtenerCategorias() 
        {
         DataTable dt = new DataTable();
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlDataAdapter da = new SqlDataAdapter("sp_ObtenerCategorias", cn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.Fill(dt);
            }
            return dt;
        }
        public void InsertarCategoria(Categoria categoria)

        {

            using (SqlConnection cn = conexion.ObtenerConexion())

            {

                SqlCommand cmd = new SqlCommand(

                    "sp_InsertarCategoria", cn);

                cmd.CommandType =

                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(

                    "@Nombre",

                    categoria.nombre);

                cmd.Parameters.AddWithValue(

                    "@Descripcion",

                    categoria.Descripcion);

                cmd.ExecuteNonQuery();

            }

        }

        // Actualizar categoría

        public void ActualizarCategoria(Categoria categoria)

        {

            using (SqlConnection cn = conexion.ObtenerConexion())

            {

                SqlCommand cmd = new SqlCommand(

                    "sp_ActualizarCategoria", cn);

                cmd.CommandType =

                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(

                    "@CategoriaID",

                    categoria.categoriaID);

                cmd.Parameters.AddWithValue(

                    "@Nombre",

                    categoria.nombre);

                cmd.Parameters.AddWithValue(

                    "@Descripcion",

                    categoria.Descripcion);

                cmd.ExecuteNonQuery();

            }

        }

        // Eliminar categoría

        public void EliminarCategoria(int categoriaID)

        {

            using (SqlConnection cn = conexion.ObtenerConexion())

            {

                SqlCommand cmd = new SqlCommand(

                    "sp_EliminarCategoria", cn);

                cmd.CommandType =

                    CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(

                    "@CategoriaID",

                    categoriaID);

                cmd.ExecuteNonQuery();

            }

        }

    }

}
    

