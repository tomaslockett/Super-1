using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DAL
{
    public class DAL_Producto
    {
        public Acceso ACC = new Acceso();

        public List<Producto> Listar()
        {
            var Lista = new List<Producto>();
            DataTable DT = ACC.Leer("SELECT ID_PRODUCTO, NOMBRE, PRECIO FROM PRODUCTO");
            foreach (DataRow DR in DT.Rows)
            {
                Lista.Add(new Producto
                {
                    IdProducto = Convert.ToInt32(DR["ID_PRODUCTO"]),
                    Nombre = DR["NOMBRE"].ToString(),
                    Precio = Convert.ToDecimal(DR["PRECIO"])
                });
            }
            return Lista;
        }
    }
}
