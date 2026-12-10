using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using BE;

namespace BLL
{
    public class BLL_Compra
    {
        public DAL_Compra DAL = new DAL_Compra();

        public List<Compra> Listar(int IdCliente)
        {
            return DAL.ListarCliente(IdCliente);
        }
        public void Alta(Compra compra)
        {
            DAL.Alta(compra);
        }
    }
}
