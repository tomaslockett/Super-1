using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Cliente
    {
        public int id { get; set; }
        public string Nombre { get; set; }

        //public bool Borrado { get; set; }
        public override string ToString()
        {
            return Nombre;
        }
    }
}
