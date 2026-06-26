using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_Restaurante.Entidades
{
    public class Producto
    {
        public int productoID { get; set; }

        public int categoriaID { get; set; }
        public string nombre { get; set; }
       
        public decimal precio { get; set; }
        public bool disponible { get; set; }


    }
}
