using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            Console.Write("ingresa tu nombre: ");
            nombre = Console.ReadLine().ToUpper();

            Console.WriteLine("bienvenido "+nombre);

            Console.ReadKey();
        }
    }
}
