using System;

namespace tree
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Ingresa el Nombre");
            string Nombre = Console.ReadLine();

            Console.WriteLine("Ingresa tu Edad");
            int Edad = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingresa la Dirección:");
            tring Direccion = Console.ReadLine();

            Console.WriteLine("Ingresa el Email:");
            string Email = Console.ReadLine();

            Console.WriteLine( "Nombre: " + Nombre +"  Edad: " + Edad +" Dirección: " + Direccion + "  Email: " + Email);

            string txtd = (Direccion);
            Console.WriteLine("lee el txt:" + txtd.Length);

            string txt = (Nombre);
            string txt1 = (Email);
            Console.WriteLine(txt.ToUpper());
            Console.WriteLine(txt1.ToLower());





            //double res1 = Math.Pow(2 + 4, 2); 
            // double res2 = Math.Pow(4 * 8, 3);
            //double resultado = res1 / res2;
            //Console.WriteLine("El Resultado es:" + resultado);


            //int re1= Math.Max(5, 10);
            // Console.WriteLine(re1);

            // int re2 = Math.Min(5, 10);
            // Console.WriteLine(re2);

            // double re3 = Math.Sqrt(64);
            // Console.WriteLine(re3);

            // double re4 = Math.Abs(-4.7);
            // Console.WriteLine(re4);

            // double re5 = Math.Round(9.99);
            // Console.WriteLine(re5);

            //string txt = "abcdefghijklmnopqrstuvwxyz";
            //Console.WriteLine("lee esl txt:" + txt.Length);



        }
    }
}