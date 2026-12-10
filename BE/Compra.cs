using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Compra
    {
        public int IdCompra { get; set; }
        public int IdCliente { get; set; }
        public int IdProducto { get; set; }

        public int Cantidad { get; set; }

        public string NombreProducto { get; set; }
        public decimal PrecioProducto { get; set; }

    }
}
