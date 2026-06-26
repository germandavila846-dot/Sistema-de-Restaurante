using Sistema_de_Restaurante.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Restaurante.Datos
{
    public class PedidoDAO
    {
        conexion conexion = new conexion();

        public DataTable ObtenerPedidos()

        {

            DataTable dt = new DataTable();

            using (SqlConnection cn = conexion.ObtenerConexion())

            {

                SqlDataAdapter da = new SqlDataAdapter("sp_ObtenerPedidos", cn);

                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.Fill(dt);

            }

            return dt;

        }

        public void CrearPedido(Pedido pedido)

        {

            using (SqlConnection cn = conexion.ObtenerConexion())

            {

                SqlCommand cmd = new SqlCommand("sp_CrearPedido", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@NombreCliente", pedido.NombreCliente);

                cmd.Parameters.AddWithValue("@Telefono", pedido.telefono);

                cmd.ExecuteNonQuery();

            }

        }

        public void CambiarEstado(int pedidoID, string estado)

        {

            using (SqlConnection cn = conexion.ObtenerConexion())

            {

                SqlCommand cmd = new SqlCommand("sp_ActualizarEstadoPedido", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PedidoID", pedidoID);

                cmd.Parameters.AddWithValue("@Estado", estado);

                cmd.ExecuteNonQuery();

            }

        }

    }

}
    

