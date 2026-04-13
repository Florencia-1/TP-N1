using System;
using System.Collections.Generic;
using System.Text;

namespace TP_N1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //se declaran variables y vectores
            Console.WriteLine("Bienvenido, por favor ingrese 10 numeros: ");
            int[] numero = new int[10];
            int mayor = 0;
            int cantidad = 0;

            //se cargan los numeros en el vector, validando que sean numericos

            for (int i = 0; i < 10; i++)
            {
                while (!int.TryParse(Console.ReadLine(), out numero[i]))
                {
                    Console.WriteLine("Error, se esperan valores numericos");
                }

            }

            //se recorre el vector para encontrar el mayor numero ingresado
            for (int i = 0; i < 10; i++)
            {
                if (numero[i] > mayor)
                {
                    mayor = numero[i];
                }
            }

            //se recorre el vector para contar cuantas veces se ingreso el mayor numero
            for (int i = 0; i < 10; i++)
            {
                if (numero[i] == mayor)
                {
                    cantidad++;
                }
            }

            //muestra por pantalla el mayor numero y la cantidad de veces que se ingreso
            Console.WriteLine("El mayor numero ingresado es " + mayor + " se ingreso " + cantidad + " veces");


        }
    }
}
