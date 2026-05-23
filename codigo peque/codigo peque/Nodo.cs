using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codigo_peque
{
    public class Nodo
    {
        public Ruta Datos;
        public Nodo Izquierda, Derecha;
        public int Nivel;

        public Nodo(Ruta datos, int nivel)
        {
            Datos = datos;
            Nivel = nivel;
        }
    }
}
