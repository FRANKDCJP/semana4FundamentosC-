using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana4Fundamentos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //INICIO- INPUT
            string nombre;

            //PROCESO - LOGICA
            Console.WriteLine("ingrese su nombre: ");
            nombre = Console.ReadLine().ToLower();//nombre = juan
            if (nombre == "ana")//condicion logica =verdadero
            {//SALIDA - OUTPUT
                Console.WriteLine("Buenos dias ana!");
            }
            else
            {//SALIDA - OUTPUT
                Console.WriteLine("hola "+nombre+" no te conozco");

            }

        

        }
    }
}
