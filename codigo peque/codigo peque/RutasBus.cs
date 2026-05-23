using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codigo_peque
{
    internal class RutasBus
    {
        Nodo raiz = null;

        public Nodo Insertar(Nodo n, Ruta r, int nivel)
        {
            if (n == null)
              return new Nodo(r, nivel);

             if (r.Codigo < n.Datos.Codigo)
                n.Izquierda = Insertar(n.Izquierda, r, nivel + 1);

            else if (r.Codigo > n.Datos.Codigo)
                n.Derecha = Insertar(n.Derecha, r, nivel + 1);

            return n;
        }

        public void AgregarRuta()
        {
            Console.Write("Código: ");
            int c = int.Parse(Console.ReadLine());

            Console.Write("Destino: ");
            string d = Console.ReadLine();

            Console.Write("Hora: ");
            string h = Console.ReadLine();

            Console.Write("Precio: ");
            double p = double.Parse(Console.ReadLine());

            raiz = Insertar(raiz, new Ruta(c, d, h, p), 1);
        }


        public void AgregarRuta(int c, string d, string h, double p)
        {
            raiz = Insertar(raiz, new Ruta(c, d, h, p), 1);
        }


        public Nodo Buscar(int cod)
        {
            Nodo actual = raiz;

            while (actual != null)
            {
                if (cod == actual.Datos.Codigo)
                    return actual;

               else  if (cod < actual.Datos.Codigo)
                {
                    actual = actual.Izquierda;
                }
                else
                {
                    actual = actual.Derecha;
                }
            }

            return null;
        }


        public void BuscarRuta()
        {
            Console.Write("Código: ");
            int cod = int.Parse(Console.ReadLine());

            Nodo r = Buscar(cod);

            if (r == null)
                Console.WriteLine("No encontrado");

            else
                Console.WriteLine(
                    $"{r.Datos.Destino} {r.Datos.HoraSalida} S/{r.Datos.Precio}");
        }



        public void Mostrar(Nodo n)
        {
            if (n == null) return;

            Mostrar(n.Izquierda);

            Console.WriteLine(
                $"{n.Datos.Codigo} - {n.Datos.Destino}");

            Mostrar(n.Derecha);
        
        }


        public void MostrarRutas()
        {
            Mostrar(raiz);
        }



        public void VerArbol(Nodo n, string esp = "", bool ult = true)
        {
            if (n == null) return;

            Console.WriteLine(
                esp +
                (ult ? "└─" : "├─") +
                n.Datos.Codigo);

            esp += ult ? "  " : "| ";

            VerArbol(n.Izquierda, esp, false);
            VerArbol(n.Derecha, esp, true);
        }


        public void MostrarArbol()
        {
            VerArbol(raiz);
        }



        public int Altura(Nodo n)
        {
            if (n == null)
                return 0;

            return Math.Max(
                Altura(n.Izquierda),
                Altura(n.Derecha)) + 1;
        }


        public void MostrarNiveles()
        {
            Console.WriteLine(
                "Altura: " + Altura(raiz));
        }



        public void Ramas(Nodo n, string camino = "")
        {
            if (n == null)
                return;

            camino += n.Datos.Codigo + " ";

            if (n.Izquierda == null &&
               n.Derecha == null)

                Console.WriteLine(camino);

            Ramas(n.Izquierda, camino);
            Ramas(n.Derecha, camino);
        }



        public void MostrarRamas()
        {
            Ramas(raiz);
        }



        public Nodo Eliminar(Nodo n, int cod)
        {
            if (n == null)
                return null;

            if (cod < n.Datos.Codigo)
                n.Izquierda =
                Eliminar(n.Izquierda, cod);

            else if (cod > n.Datos.Codigo)

                n.Derecha = Eliminar(n.Derecha, cod);

            else
            {
                if (n.Izquierda == null)
                    return n.Derecha;

                if (n.Derecha == null)
                    return n.Izquierda;

                Nodo min = n.Derecha;

                while (min.Izquierda != null)
                    min = min.Izquierda;

                n.Datos = min.Datos;

                n.Derecha =
                Eliminar(n.Derecha,
                min.Datos.Codigo);
            }

            return n;
        }



        public void EliminarRuta()
        {
            Console.Write("Código: ");

            int cod = int.Parse(Console.ReadLine());

            raiz = Eliminar(raiz, cod);
        }
    }
}
