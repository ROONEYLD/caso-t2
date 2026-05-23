using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace codigo_peque
{
    internal class Program
    {
        static void Main(string[] args)
        {
          RutasBus empresa = new RutasBus();

            // Datos iniciales
            empresa.AgregarRuta(50, "Cajamarca", "08:00", 250);

            empresa.AgregarRuta( 20, "Lima", "06:30", 450);

            empresa.AgregarRuta(80, "Trujillo", "10:00", 300);

            empresa.AgregarRuta( 30, "Chiclayo", "07:00", 200);



            int op = 0;

            while (op != 8)
            {
                Console.WriteLine( "\n1.Agregar");

                Console.WriteLine("2.Listar");

                Console.WriteLine( "3.Buscar");

                Console.WriteLine( "4.Ver Árbol");

                Console.WriteLine("5.Niveles");

                Console.WriteLine( "6.Ramas");

                Console.WriteLine("7.Eliminar");

                Console.WriteLine( "8.Salir");


                Console.Write("Opción: ");

                int.TryParse(Console.ReadLine(),
                out op);
                switch (op)
                {
                    case 1:
                        empresa.AgregarRuta(); break;

                    case 2:
                        empresa.MostrarRutas(); break;

                    case 3:
                        empresa.BuscarRuta();break;

                    case 4:
                        empresa.MostrarArbol(); break;

                    case 5:
                        empresa.MostrarNiveles(); break;

                    case 6:
                        empresa.MostrarRamas(); break;

                    case 7:
                        empresa.EliminarRuta(); break;

                    case 8:
                        Console.WriteLine("Programa finalizado");break;

                    default:
                        Console.WriteLine( "Opción inválida");
                        break;
                }

            }

        }
    }
}
