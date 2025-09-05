using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_1
{
    internal class Program
    {


        static void Main(string[] args)
        {
            ejer1();
            Console.ReadKey();
        }
        static void ejer1()
        {
            string nombre; carrera;
            Console.WriteLine("ingrese su nombre");
            nombre = Console.ReadLine();
            Console.Write("ingrese su carrera");
            carrera = Console.ReadLine();
            Console.WriteLine($"\n{nombre}, biemvenido al curso de fundamento de algoritmo de {carrera}");

            
        }



        }
    }
}
