using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Restaurante.Entidades
{
    public  class Pedido
    {
        public int pedidoID { get; set; }
        public string numeroPedido { get; set; }
        public string NombreCliente { get; set; }
        public string telefono { get; set; }
        public string estado { get; set; }
        public decimal total { get; set; }
        public  DateTime fechaPedido { get; set; }
    }
}
