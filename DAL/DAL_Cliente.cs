using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL
{
    public class DAL_Cliente
    {
        //"SELECT * FROM Cliente WHERE Borrado = 0"
        public Acceso ACC = new Acceso();

        public List<Cliente> Listar()
        {
            var Lista = new List<Cliente>();
            DataTable DT = ACC.Leer("SELECT ID, NOMBRE FROM CLIENTE");
            foreach (DataRow DR in DT.Rows)
            {
                Lista.Add(new Cliente
                {
                    id = Convert.ToInt32(DR["ID"]),
                    Nombre = DR["NOMBRE"].ToString(),
                    //Borrado = Convert.ToBoolean(DR["Borrado"])
                });
            }
            return Lista;
        }

        //"INSERT INTO CLIENTE (NOMBRE, BORRADO) VALUES (@n, 0)"

        public void Alta(Cliente C)
        {
            //int nuevoId = ACC.LeerEscalar("SELECT MAX(ID) FROM CLIENTE") + 1;
            ACC.Escribir("INSERT INTO CLIENTE (NOMBRE) VALUES (@n)", new List<SqlParameter> { new SqlParameter("@n", C.Nombre) });
        }
        public void Modificar(Cliente C)
        {
            ACC.Escribir("UPDATE CLIENTE SET NOMBRE = @n WHERE ID = @id", new List<SqlParameter> { new SqlParameter("@n", C.Nombre), new SqlParameter("@id", C.id) });
        }

        public void Baja(int id)
        {
            ACC.Escribir("DELETE FROM CLIENTE WHERE ID = @id", new List<SqlParameter> { new SqlParameter("@id", id) });
        }

        //public void Baja(int id)
        //{
        //    ACC.Escribir("UPDATE CLIENTE SET BORRADO = 1 WHERE ID = @id", new List<SqlParameter> { new SqlParameter("@id", id) });
        //}
    }
}
