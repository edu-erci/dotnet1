// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, mundo!");

using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello2, Paco!");

            var nombre1 = "Roberto";
            var nombre = "Rigoberto";
            var nombre2 = "Ruperto";

            string nombre3 = "Rodolfo";


            string interpolado = $"Hola, {nombre1} y {nombre2}!" + " probamos " + nombre3;
            Console.WriteLine(interpolado);

            Console.WriteLine($"Hello3, {nombre}!");

            double numero = 3.1416;
            Console.WriteLine($"El valor de pi es {numero}");

            float numero2 = 3.1F;
            Console.WriteLine($"Tengo el número: {numero2 + numero}");

            const string Pais = "España";
            Console.WriteLine($"Vivo en {Pais}");

            var miDiccionario = new Dictionary<int, string>();
            miDiccionario.Add(1, "Lunes");
            miDiccionario.Add(2, "Martes");

            foreach (var item in miDiccionario)
            {
                Console.WriteLine($"Clave: {item.Key}, Valor: {item.Value}");
            }

            var hashSet = new HashSet<string>();
            hashSet.Add("Manzana");
            hashSet.Add("Banana");
            hashSet.Add("Manzana"); // Duplicado, no se añadirá

            Console.WriteLine("Contenido del HashSet:");
            foreach (var fruta in hashSet)
            {
                Console.WriteLine(fruta);
            }
            ;

            var myTuple = (1, "Hola", 3.14);
            Console.WriteLine($"Tuple values: {myTuple.Item1}, {myTuple.Item2}, {myTuple.Item3}");

            var tuple2 = (Id: 1, Nombre: "Paco", Valor: 3.14);
            Console.WriteLine($"Tuple2 values: {tuple2.Id}, {tuple2.Nombre}, {tuple2.Valor}");

            // var tuple3 = ("Manolo", "Paco", "pepe");
            // foreach (var item in tuple3)
            // {
            //     Console.WriteLine(item);
            // };
            // foreach (var item in myTuple)
            // {
            //     Console.WriteLine(item);
            // }

            var (item1, item2, item3) = myTuple;
            Console.WriteLine($"Destructured values: {item1}, {item2}, {item3}");
        }
    }
}