using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using BE;

namespace BLL
{
    public class BLL_Producto
    {
        public DAL_Producto DAL = new DAL_Producto();

        public List<Producto> Listar()
        {
            return DAL.Listar();
        }
    }
}
