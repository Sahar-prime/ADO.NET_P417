using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DZ_04_1
{
    class Program
    {
        static string connString 
            = ConfigurationManager.
            ConnectionStrings["CoffeeShopConn"].ConnectionString;
        static SqlDataAdapter adapter;
        static DataSet dataSet;
        static DataTable coffeeTable;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            InitDisconnectedMode();

            while (true)
            {
                Console.WriteLine("\n=== МАГАЗИН КОФЕ (Отсоединенный режим) ===");
                Console.WriteLine("1. Показать весь кофе");
                Console.WriteLine("2. [З1] Добавить кофе");
                Console.WriteLine("3. [З1] Редактировать кофе");
                Console.WriteLine("4. [З1] Удалить кофе");
                Console.WriteLine("5. [З2] Кофе с упоминанием вишни в описании");
                Console.WriteLine("6. [З2] Кофе с себестоимостью в диапазоне");
                Console.WriteLine("7. [З2] Кофе с количеством грамм в диапазоне");
                Console.WriteLine("8. [З2] Кофе из указанных стран");
                Console.WriteLine("9. [З3] Страна и количество сортов кофе");
                Console.WriteLine("10. [З3] Среднее количество грамм по каждой стране");
                Console.WriteLine("11. [З3] Топ-3 самых дешевых и дорогих по конкретной стране");
                Console.WriteLine("12. [З3] Топ-3 самых дешевых и дорогих по всем странам");
                Console.WriteLine("13. [З4] Топ-3 стран по количеству сортов");
                Console.WriteLine("14. [З4] Топ-3 стран по количеству грамм в наличии");
                Console.WriteLine("15. [З4] Топ-3 по видам (арабика, робуста, купаж) и по каждому виду");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": PrintRows(coffeeTable.AsEnumerable()); break;
                    case "2": AddCoffee(); break;
                    case "3": EditCoffee(); break;
                    case "4": DeleteCoffee(); break;
                    case "5": FilterByCherry(); break;
                    case "6": FilterByCostRange(); break;
                    case "7": FilterByGramsRange(); break;
                    case "8": FilterByCountries(); break;
                    case "9": CountByCountry(); break;
                    case "10": AvgGramsByCountry(); break;
                    case "11": Top3CheapAndExpensiveByCountry(); break;
                    case "12": Top3CheapAndExpensiveAll(); break;
                    case "13": Top3CountriesByVarietyCount(); break;
                    case "14": Top3CountriesByTotalGrams(); break;
                    case "15": Top3ByTypes(); break;
                    case "0": return;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        static void InitDisconnectedMode()
        {
            SqlConnection conn = new SqlConnection(connString);
            adapter = new SqlDataAdapter("SELECT * FROM Coffee", conn);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            dataSet = new DataSet();
            adapter.Fill(dataSet, "Coffee");
            coffeeTable = dataSet.Tables["Coffee"];
            coffeeTable.PrimaryKey = new DataColumn[] { coffeeTable.Columns["Id"] };
        }

        static void SyncWithDatabase()
        {
            adapter.Update(dataSet, "Coffee");
            coffeeTable.Clear();
            adapter.Fill(dataSet, "Coffee");
            Console.WriteLine("[БД CoffeeShopDB успешно обновлена]");
        }

        static void PrintRows(IEnumerable<DataRow> rows)
        {
            Console.WriteLine("\nID | Название | Страна | Вид | Граммы | Себестоимость | Описание");
            Console.WriteLine(new string('-', 85));
            foreach (var r in rows)
            {
                Console.WriteLine($"{r["Id"]} | {r["Name"]} | {r["Country"]} | {r["CoffeeType"]} | {r["Grams"]}г | {r["CostPrice"]}р. | {r["Description"]}");
            }
        }

        static void AddCoffee()
        {
            DataRow newRow = coffeeTable.NewRow();
            Console.Write("Название: ");
            newRow["Name"] = Console.ReadLine();
            Console.Write("Страна: "); 
            newRow["Country"] = Console.ReadLine();
            Console.Write("Вид (арабика / робуста / купаж/бленд): "); 
            newRow["CoffeeType"] = Console.ReadLine();
            Console.Write("Описание: "); 
            newRow["Description"] = Console.ReadLine();
            Console.Write("Граммы: "); 
            newRow["Grams"] = int.Parse(Console.ReadLine());
            Console.Write("Себестоимость: "); 
            newRow["CostPrice"] = decimal.Parse(Console.ReadLine());

            coffeeTable.Rows.Add(newRow);
            SyncWithDatabase();
        }

        static void EditCoffee()
        {
            Console.Write("Введите ID кофе для редактирования: ");
            int id = int.Parse(Console.ReadLine());
            DataRow row = coffeeTable.Rows.Find(id);
            if (row == null) { Console.WriteLine("Запись не найдена."); return; }

            Console.Write($"Новое название ({row["Name"]}): ");
            string name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name)) row["Name"] = name;

            Console.Write($"Новые граммы ({row["Grams"]}): ");
            string grams = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(grams)) row["Grams"] = int.Parse(grams);

            Console.Write($"Новая себестоимость ({row["CostPrice"]}): ");
            string cost = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(cost)) row["CostPrice"] = decimal.Parse(cost);

            SyncWithDatabase();
        }

        static void DeleteCoffee()
        {
            Console.Write("Введите ID кофе для удаления: ");
            int id = int.Parse(Console.ReadLine());
            DataRow row = coffeeTable.Rows.Find(id);
            if (row == null) { Console.WriteLine("Запись не найдена."); return; }

            row.Delete();
            SyncWithDatabase();
        }

        static void FilterByCherry()
        {
            var res = coffeeTable.AsEnumerable()
                .Where(r => r.Field<string>("Description")?
                .IndexOf("вишн", StringComparison.OrdinalIgnoreCase) >= 0);
            PrintRows(res);
        }

        static void FilterByCostRange()
        {
            Console.Write("Мин. себестоимость: ");
            decimal min = decimal.Parse(Console.ReadLine());
            Console.Write("Макс. себестоимость: "); 
            decimal max = decimal.Parse(Console.ReadLine());

            var res = coffeeTable.AsEnumerable()
                .Where(r => r.Field<decimal>("CostPrice")
                    >= min && r.Field<decimal>("CostPrice") <= max);
            PrintRows(res);
        }

        static void FilterByGramsRange()
        {
            Console.Write("Мин. грамм: "); 
            int min = int.Parse(Console.ReadLine());
            Console.Write("Макс. грамм: "); 
            int max = int.Parse(Console.ReadLine());

            var res = coffeeTable.AsEnumerable()
                .Where(r => r.Field<int>("Grams") 
                >= min && r.Field<int>("Grams") <= max);
            PrintRows(res);
        }

        static void FilterByCountries()
        {
            Console.Write("Введите страны через запятую: ");
            var countries = 
                Console.ReadLine().Split(',').
                    Select(c => c.Trim().ToLower()).ToList();

            var res = coffeeTable.AsEnumerable()
                .Where(r => countries.Contains(r.Field<string>("Country").ToLower()));
            PrintRows(res);
        }

        static void CountByCountry()
        {
            var groups = coffeeTable.AsEnumerable()
                .GroupBy(r => r.Field<string>("Country"))
                .Select(g => new { Country = g.Key, Count = g.Count() });

            foreach (var item in groups)
                Console.WriteLine($"{item.Country}: {item.Count} шт.");
        }

        static void AvgGramsByCountry()
        {
            var groups = coffeeTable.AsEnumerable()
                .GroupBy(r => r.Field<string>("Country"))
                .Select(g => new { Country = g.Key, 
                    AvgGrams = g.Average(r => r.Field<int>("Grams")) });

            foreach (var item in groups)
                Console.WriteLine($"{item.Country}: в среднем {item.AvgGrams:F1} г.");
        }

        static void Top3CheapAndExpensiveByCountry()
        {
            Console.Write("Введите страну: ");
            string country = Console.ReadLine();

            var byCountry = coffeeTable.AsEnumerable()
                .Where(r => r.Field<string>("Country").
                Equals(country, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"\n--- 3 самых дешевых ({country}) ---");
            PrintRows(byCountry.OrderBy(r => r.Field<decimal>("CostPrice")).Take(3));

            Console.WriteLine($"\n--- 3 самых дорогих ({country}) ---");
            PrintRows(byCountry.OrderByDescending(r => r.Field<decimal>("CostPrice")).Take(3));
        }

        static void Top3CheapAndExpensiveAll()
        {
            Console.WriteLine("\n--- 3 самых дешевых по всем странам ---");
            PrintRows(coffeeTable.AsEnumerable().OrderBy(r => r.Field<decimal>("CostPrice")).Take(3));

            Console.WriteLine("\n--- 3 самых дорогих по всем странам ---");
            PrintRows(coffeeTable.AsEnumerable().
                OrderByDescending(r => r.Field<decimal>("CostPrice")).Take(3));
        }

        static void Top3CountriesByVarietyCount()
        {
            var top = coffeeTable.AsEnumerable()
                .GroupBy(r => r.Field<string>("Country"))
                .Select(g => new { Country = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count).Take(3);
            Console.WriteLine("\n--- Топ-3 стран по количеству сортов ---");
            foreach (var item in top) Console.WriteLine($"{item.Country}: {item.Count}");
        }
        static void Top3CountriesByTotalGrams()
        {
            var top = coffeeTable.AsEnumerable()
                .GroupBy(r => r["Country"].ToString())
                .Select(g => new { Country = g.Key, 
                    TotalGrams = g.Sum(r => Convert.ToInt32(r["Grams"])) })
                .OrderByDescending(x => x.TotalGrams)
                .Take(3);

            Console.WriteLine("\n--- Топ-3 стран по количеству грамм ---");
            foreach (var item in top) Console.WriteLine($"{item.Country}: {item.TotalGrams} г.");
        }

        static void Top3ByTypes()
        {
            string[] types = { "арабика", "робуста", "купаж/бленд" };
            foreach (var t in types)
            {
                Console.WriteLine($"\n--- Топ-3 вида '{t}' по количеству грамм ---");
                var top = coffeeTable.AsEnumerable()
                    .Where(r => r["CoffeeType"].ToString().
                    Equals(t, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(r => Convert.ToInt32(r["Grams"]))
                    .Take(3);
                PrintRows(top);
            }

            Console.WriteLine("\n--- Топ-3 по каждому виду (общая группировка) ---");
            var allGrouped = coffeeTable.AsEnumerable()
                .GroupBy(r => r["CoffeeType"].ToString());

            foreach (var group in allGrouped)
            {
                Console.WriteLine($"\nВид: {group.Key}");
                PrintRows(group.OrderByDescending(r => Convert.ToInt32(r["Grams"])).Take(3));
            }
        }
    }
}

/*
 * В App.config
 * <connectionStrings>
		<add name="CoffeeShopConn"
             connectionString="Data Source=.\SQLDEVELOPER;
			 Initial Catalog=CoffeeShopDB;
			 Integrated Security=True;
			 TrustServerCertificate=True;"
             providerName="System.Data.SqlClient" />
	</connectionStrings>
 */