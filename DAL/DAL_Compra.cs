using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DAL_Compra
    {
        public Acceso ACC = new Acceso();

        public void Alta(Compra C)
        {
            //int nuevoId = ACC.LeerEscalar("SELECT MAX(ID_COMPRA) FROM COMPRA") + 1;
            string sql = "INSERT INTO COMPRA (ID_PRODUCTO, ID_CLIENTE, CANTIDAD) VALUES (@p, @c,@cant)";
            var pars = new List<SqlParameter>
            {
                new SqlParameter("@p", C.IdProducto),
                new SqlParameter("@c", C.IdCliente),
                new SqlParameter("@cant", C.Cantidad)
            };
            ACC.Escribir(sql, pars);
        }

        public List<Compra> ListarCliente(int IdCliente)
        {
            var lista = new List<Compra>();
            var productos = new DAL_Producto().Listar();
            string sql = "SELECT * FROM COMPRA WHERE ID_CLIENTE = @id";
            DataTable DT = ACC.Leer(sql, new List<SqlParameter> { new SqlParameter("@id", IdCliente) });

            foreach (DataRow DR in DT.Rows)
            {
                int idProducto = Convert.ToInt32(DR["ID_PRODUCTO"]);
                var producto = productos.Find(p => p.IdProducto == idProducto);
                lista.Add(new Compra
                {
                    IdCompra = Convert.ToInt32(DR["ID_COMPRA"]),
                    IdCliente = IdCliente,
                    IdProducto = idProducto,
                    Cantidad = Convert.ToInt32(DR["CANTIDAD"]),
                    NombreProducto = producto != null ? producto.Nombre : "",
                    PrecioProducto = producto != null ? producto.Precio : 0
                });
                
            }
            return lista;
        }
    }
}
