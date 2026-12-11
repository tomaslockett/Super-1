using BE;
using DAL;
using System;
using System.Collections.Generic;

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
            if (compra.Cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a 0.");
            }
            DAL.Alta(compra);
        }
    }
}
