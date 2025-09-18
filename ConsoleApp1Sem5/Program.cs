using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ConsoleApp1Sem5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i = 5; i >0; i--) //i+5 4 3 2 1 
            {
                Console.Clear(); //Limpiar la consola
                Console.Beep(950,675);
                Console.WriteLine("♫►║║║ "+i+ "║║║♫");
                Thread.Sleep(1000);
            }
            // Un programa que pida las notas de n alumnos y muestre: el promedio grupal, el números de
            //aprobados y desaprobados, así como el mayor y el menor puntaje obtenido.

            Console.WriteLine("Ingrese la cantidad de notas a registrar");
            int cantidad = int.Parse(Console.ReadLine());//cantidad = 4 
            int aprobado=0; int desaprobado = 0;
            float acumulado = 0;
            //++ = 1+ +=2 = 2 en 2 , i-- = 1- , -=4
            for (int i = 0; i < cantidad; i++) //repetitiva = iterativa

            {//i=1 ; 0<3(true) ; 
                Console.WriteLine("Ingrese nota"+(i+1)+" : ");   // 1 2 3 
                float nota = float.Parse(Console.ReadLine()); //nota=20
                if (nota >= 11.5 & nota <=20)
                {
                    aprobado++; //aprobados = aprobados+1 
                }
                else
                {
                    desaprobado++;
                }
                acumulado += nota; // acumulado = acumulado+nota;
                
               
            }
            Console.WriteLine("El N° de aprobados: " + aprobado);
            Console.WriteLine("El N° de desaprobados: " + aprobado);
            Console.WriteLine("El promedio grupal: " + acumulado/cantidad);
        }
    }
}
