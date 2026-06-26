using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Sistema_de_Restaurante.Entidades
{
    public class Detalle_Del_Pedido
    {
        public int DetalleID { get; set; }
        public int pedidoID { get; set; }
        public int productoID { get; set; }
        public int cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
