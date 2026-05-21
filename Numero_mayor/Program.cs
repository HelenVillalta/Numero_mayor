using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Numero_mayor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("IDENTIFICADOR DEL NÚMERO MAYOR");


            Console.WriteLine("Escribe el primer número:");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Escribe el segundo número:");
            int num2 = int.Parse(Console.ReadLine());

            if (num1 > num2 )
            {
                Console.WriteLine("El número mayor es: " + num1);
            }
            else if (num1 < num2)
            { 
                Console.WriteLine("El número mayor es: " + num2);
            }
            else
            {
                Console.WriteLine ("Ambos números son iguales");
            }
        }
    }
}
