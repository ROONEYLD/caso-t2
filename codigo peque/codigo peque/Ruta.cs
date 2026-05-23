using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codigo_peque
{
    public class Ruta
    {
        public int Codigo;
        public string Destino;
        public string HoraSalida;
        public double Precio;

        public Ruta(int c, string d, string h, double p)
        {
            Codigo = c;
            Destino = d;
            HoraSalida = h;
            Precio = p;
        }
    }
}
