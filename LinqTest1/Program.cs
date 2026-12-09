using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MoreLinq.Extensions;

namespace LinqTest1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinqMethod1();
            //List<Product> products = GetProducts();
            //int maxPrice = products.Max(p => p.Price);
            //var item = products.First(x => x.Price == maxPrice);
            //var maxItem = products.Maxima(p => p.Price);
        }
        private static void LinqMethod1()
        {
            //массив - источник данных
            string[] countries =
                {
                    "Albania", "UK",
                    "Lithuania", "Andorra", "Austria",
                    "Latvia", "Liechtenstein", "Switzerland",
                    "Ireland", "Sweden","Italy", "France",
                    "Liechtenstein", "Spain", "Turkey", "Germany",
                    "Switzerland", "Monaco", "Montenegro",
                    "Norway", "Finland", "Turkey", "UK", "Poland",
                    "Portugal", "Lithuania", "Luxembourg"
                };

            //LINQ запрос
            var result = countries.Where(c => c.StartsWith("L")).Distinct();

            Console.WriteLine("Countries beginning with L:");
            //продолжение работы с запросом
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
            Console.Write("Press Enter to complete");
            Console.ReadLine();
        }

    }
}