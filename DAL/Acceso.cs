using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class Acceso
    {
        private readonly string CS = "Data Source=.;Initial Catalog = FinalDAS; Integrated Security = True;";

        public DataTable Leer(string sql, List<SqlParameter> pars = null)
        {
            DataTable DT = new DataTable();
            using (SqlConnection CN = new SqlConnection(CS))
            {
                using (SqlDataAdapter DA = new SqlDataAdapter(sql, CN))
                {
                    if(pars != null)
                    {
                        DA.SelectCommand.Parameters.AddRange(pars.ToArray());
                        
                    }
                    DA.Fill(DT);
                }
            }
            return DT;
        }

        public int Escribir(string sql, List<SqlParameter> pars = null)
        {
            using (SqlConnection CN = new SqlConnection(CS))
            {
                CN.Open();
                SqlTransaction TX = CN.BeginTransaction();
                try
                {
                    using (SqlCommand CMD = new SqlCommand(sql,CN,TX))
                    {
                        if (pars != null)
                        {
                            CMD.Parameters.AddRange(pars.ToArray());
                        }
                        int filas = CMD.ExecuteNonQuery();
                        TX.Commit();
                        return filas;
                    }
                }
                catch
                {
                    TX.Rollback();
                    throw;
                }
            }
        }

        public int LeerEscalar(string sql)
        {
            using (SqlConnection CN = new SqlConnection(CS))
            {
                CN.Open();
                using (SqlCommand CMD = new SqlCommand(sql, CN))
                {
                    object resultado = CMD.ExecuteScalar();
                    return (resultado == null || resultado == DBNull.Value) ? 0 : Convert.ToInt32(resultado);
                }
            }
        }

        //USE FinalDAS;
        //GO

        //INSERT INTO PRODUCTO(ID_PRODUCTO, NOMBRE, PRECIO) VALUES
        //(1, 'Leche Entera 1L', 1500.00),
        //(2, 'Fideos Tallarines 500g', 1200.00),
        //(3, 'Aceite Girasol 900ml', 2400.00),
        //(4, 'Yerba Mate 1kg', 4200.00);

    }
}
