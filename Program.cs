using System;  
using System.Collections.Generic;  
using System.Linq;  
  
namespace CatalogoRevistas  
{  
    class Program  
    {  
        static void Main(string[] args)  
        {  
            // Crear el catálogo de revistas  
            List<string> catalogoRevistas = new List<string>()  
            {  
                "Marca",  
                "As",  
                "Mundo Deportivo",  
                "Sport",  
                "Don Balón",  
                "FourFourTwo",  
                "Revista Líbero",  
                "Panenka",  
                "El Gráfico",  
                "Campeones",  
                "Cancha",  
            };  
  
            // Menú interactivo  
            while (true)  
            {  
                Console.WriteLine("\n--- Catálogo de Revistas Deportivas ---");  
                Console.WriteLine("1. Buscar título de revista");  
                Console.WriteLine("2. Mostrar catálogo");  
                Console.WriteLine("3. Salir");  
                Console.Write("Ingrese su opción: ");  
  
                string opcion = Console.ReadLine();  
  
                switch (opcion)  
                {  
                    case "1":  
                        BuscarTitulo(catalogoRevistas);  
                        break;  
                    case "2":  
                        MostrarCatalogo(catalogoRevistas);  
                        break;  
                    case "3":  
                        Console.WriteLine("Saliendo del programa...");  
                        return;  
                    default:  
                        Console.WriteLine("Opción inválida. Intente nuevamente.");  
                        break;  
                }  
            }  
        }  
  
        // Función para buscar un título de revista (Iterativa)  
        static void BuscarTitulo(List<string> catalogo)  
        {  
            Console.Write("Ingrese el título de la revista a buscar: ");  
            string tituloBuscado = Console.ReadLine();  
  
            // Búsqueda iterativa  
            bool encontrado = false;  
            foreach (string titulo in catalogo)  
            {  
                if (titulo.ToLower() == tituloBuscado.ToLower()) // Comparación insensible a mayúsculas/minúsculas  
                {  
                    encontrado = true;  
                    break;  
                }  
            }  
  
            if (encontrado)  
            {  
                Console.WriteLine("Encontrado");  
            }  
            else  
            {  
                Console.WriteLine("No encontrado");  
            }  
        }  
  
        //Función para mostrar el catálogo  
        static void MostrarCatalogo(List<string> catalogo)  
        {  
            Console.WriteLine("\n--- Catálogo de Revistas ---");  
            foreach (string revista in catalogo)  
            {  
                Console.WriteLine(revista);  
            }  
        }  
  
  
  
        // Función para buscar un título de revista (Recursiva - opcional, como alternativa)  
        //static bool BuscarTituloRecursivo(List<string> catalogo, string tituloBuscado, int indice = 0)  
        //{  
        //    if (indice >= catalogo.Count)  
        //    {  
        //        return false; // No encontrado  
        //    }  
  
        //    if (catalogo[indice].ToLower() == tituloBuscado.ToLower())  
        //    {  
        //        return true; // Encontrado  
        //    }  
  
        //    return BuscarTituloRecursivo(catalogo, tituloBuscado, indice + 1);  
        //}  
    }  
}  