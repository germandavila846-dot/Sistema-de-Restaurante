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
    public class Detalle_Del_PedidoDAO
    {
        conexion conexion = new conexion();

        public DataTable ObtenerDetalle()

        {

            DataTable dt = new DataTable();

            using(SqlConnection cn = conexion.ObtenerConexion())

            {

                SqlCommand cmd = new SqlCommand("sp_ObtenerDetallePedido", cn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@PedidoID", 1);

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                da.Fill(dt);

            }

            return dt;

        }
            public void AgregarDetalle(Detalle_Del_Pedido detalle)
            {
            using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_AgregarDetallePedido", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@PedidoID", detalle.pedidoID);
                    cmd.Parameters.AddWithValue("@ProductoID", detalle.productoID);
                    cmd.Parameters.AddWithValue("@Cantidad", detalle.cantidad);
                   
                    cmd.ExecuteNonQuery();
            }

            }
        public void ActualizarDetalle(Detalle_Del_Pedido detalle)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_ActualizarDetallePedido", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", detalle.DetalleID);
                cmd.Parameters.AddWithValue("@Cantidad", detalle.cantidad);
                cmd.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);
                cmd.ExecuteNonQuery();
            }
        }
        public void EliminarDetalle(int detalleID)
        {
            using (SqlConnection cn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarDetallePedido", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DetalleID", detalleID);
                cmd.ExecuteNonQuery();
            }
        }





    }

}

