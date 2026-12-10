using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using BE;

namespace BLL
{
    public class BLL_Cliente
    {
        public DAL_Cliente DAL = new DAL_Cliente();

        public List<Cliente> Listar()
        {
            return DAL.Listar();
        }
        public void Alta(Cliente cliente)
        {
            DAL.Alta(cliente);
        }
        public void Modificar(Cliente cliente)
        {
            DAL.Modificar(cliente);
        }
        public void Baja(int id)
        {
            DAL.Baja(id);
        }
    }
}
