using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace DZ_04_2
{
    class Program
    {
        static string connString 
            = ConfigurationManager.
            ConnectionStrings["TeaShopConn"].ConnectionString;
        static SqlDataAdapter adapter;
        static DataSet dataSet;
        static DataTable teaTable;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            InitDisconnectedMode();

            while (true)
            {
                Console.WriteLine("\n=== МАГАЗИН ЧАЯ (Отсоединенный режим) ===");
                Console.WriteLine("1. Показать весь чай");
                Console.WriteLine("2. [З1] Добавить чай");
                Console.WriteLine("3. [З1] Редактировать чай");
                Console.WriteLine("4. [З1] Удалить чай");
                Console.WriteLine("5. [З2] Чай с упоминанием вишни в описании");
                Console.WriteLine("6. [З2] Чай с себестоимостью в диапазоне");
                Console.WriteLine("7. [З2] Чай с количеством грамм в диапазоне");
                Console.WriteLine("8. [З2] Чай из указанных стран");
                Console.WriteLine("9. [З3] Страна происхождения и количество чаёв");
                Console.WriteLine("10. [З3] Среднее количество грамм чая по каждой стране");
                Console.WriteLine("11. [З3] Топ-3 самых дешевых и дорогих по конкретной стране");
                Console.WriteLine("12. [З3] Топ-3 самых дешевых и дорогих по всем странам");
                Console.WriteLine("13. [З4] Топ-3 стран по количеству чаёв");
                Console.WriteLine("14. [З4] Топ-3 стран по количеству грамм чая в наличии");
                Console.WriteLine("15. [З4] Топ-3 зелёных, чёрных и по каждому виду по граммам");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": PrintRows(teaTable.AsEnumerable()); break;
                    case "2": AddTea(); break;
                    case "3": EditTea(); break;
                    case "4": DeleteTea(); break;
                    case "5": FilterByCherry(); break;
                    case "6": FilterByCostRange(); break;
                    case "7": FilterByGramsRange(); break;
                    case "8": FilterByCountries(); break;
                    case "9": CountByCountry(); break;
                    case "10": AvgGramsByCountry(); break;
                    case "11": Top3CheapAndExpensiveByCountry(); break;
                    case "12": Top3CheapAndExpensiveAll(); break;
                    case "13": Top3CountriesByTeaCount(); break;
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
            adapter = new SqlDataAdapter("SELECT * FROM Tea", conn);
            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            dataSet = new DataSet();
            adapter.Fill(dataSet, "Tea");
            teaTable = dataSet.Tables["Tea"];
            teaTable.PrimaryKey = new DataColumn[] { teaTable.Columns["Id"] };
        }

        static void SyncWithDatabase()
        {
            adapter.Update(dataSet, "Tea");
            teaTable.Clear();
            adapter.Fill(dataSet, "Tea");
            Console.WriteLine("[БД TeaShopDB успешно обновлена]");
        }

        static void PrintRows(IEnumerable<DataRow> rows)
        {
            Console.WriteLine("\nID | Название | Страна | Вид | Граммы | Себестоимость | Описание");
            Console.WriteLine(new string('-', 85));
            foreach (var r in rows)
            {
                Console.WriteLine($"{r["Id"]} | {r["Name"]} | {r["Country"]} | {r["TeaType"]} | {r["Grams"]}г | {r["CostPrice"]}р. | {r["Description"]}");
            }
        }

        static void AddTea()
        {
            DataRow newRow = teaTable.NewRow();
            Console.Write("Название: "); 
            newRow["Name"] = Console.ReadLine();
            Console.Write("Страна: "); 
            newRow["Country"] = Console.ReadLine();
            Console.Write("Вид (зелёный / чёрный / улун / пуэр): "); 
            newRow["TeaType"] = Console.ReadLine();
            Console.Write("Описание: "); 
            newRow["Description"] = Console.ReadLine();
            Console.Write("Граммы: "); 
            newRow["Grams"] = int.Parse(Console.ReadLine());
            Console.Write("Себестоимость: "); 
            newRow["CostPrice"] = decimal.Parse(Console.ReadLine());

            teaTable.Rows.Add(newRow);
            SyncWithDatabase();
        }

        static void EditTea()
        {
            Console.Write("Введите ID чая для редактирования: ");
            int id = int.Parse(Console.ReadLine());
            DataRow row = teaTable.Rows.Find(id);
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

        static void DeleteTea()
        {
            Console.Write("Введите ID чая для удаления: ");
            int id = int.Parse(Console.ReadLine());
            DataRow row = teaTable.Rows.Find(id);
            if (row == null) { Console.WriteLine("Запись не найдена."); return; }

            row.Delete();
            SyncWithDatabase();
        }

        static void FilterByCherry()
        {
            var res = teaTable.AsEnumerable()
                .Where(r => r["Description"]
                != DBNull.Value && r["Description"].
                ToString().
                IndexOf("вишн", StringComparison.OrdinalIgnoreCase) >= 0);
            PrintRows(res);
        }

        static void FilterByCostRange()
        {
            Console.Write("Мин. себестоимость: ");
            decimal min = decimal.Parse(Console.ReadLine());
            Console.Write("Макс. себестоимость: "); 
            decimal max = decimal.Parse(Console.ReadLine());

            var res = teaTable.AsEnumerable()
                .Where(r => Convert.ToDecimal(r["CostPrice"]) 
                >= min && Convert.ToDecimal(r["CostPrice"]) <= max);
            PrintRows(res);
        }

        static void FilterByGramsRange()
        {
            Console.Write("Мин. грамм: "); int min = int.Parse(Console.ReadLine());
            Console.Write("Макс. грамм: "); int max = int.Parse(Console.ReadLine());

            var res = teaTable.AsEnumerable()
                .Where(r => Convert.ToInt32(r["Grams"]) 
                >= min && Convert.ToInt32(r["Grams"]) <= max);
            PrintRows(res);
        }

        static void FilterByCountries()
        {
            Console.Write("Введите страны через запятую: ");
            var countries = Console.ReadLine().Split(',').
                Select(c => c.Trim().ToLower()).ToList();

            var res = teaTable.AsEnumerable()
                .Where(r => countries.Contains(r["Country"].ToString().ToLower()));
            PrintRows(res);
        }

        static void CountByCountry()
        {
            var groups = teaTable.AsEnumerable()
                .GroupBy(r => r["Country"].ToString())
                .Select(g => new { Country = g.Key, Count = g.Count() });

            foreach (var item in groups)
                Console.WriteLine($"{item.Country}: {item.Count} шт.");
        }

        static void AvgGramsByCountry()
        {
            var groups = teaTable.AsEnumerable()
                .GroupBy(r => r["Country"].ToString())
                .Select(g => new { Country = g.Key, 
                    AvgGrams = g.Average(r => Convert.ToInt32(r["Grams"])) });

            foreach (var item in groups)
                Console.WriteLine($"{item.Country}: в среднем {item.AvgGrams:F1} г.");
        }

        static void Top3CheapAndExpensiveByCountry()
        {
            Console.Write("Введите страну: ");
            string country = Console.ReadLine();

            var byCountry = teaTable.AsEnumerable()
                .Where(r => r["Country"].ToString().
                Equals(country, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine($"\n--- 3 самых дешевых ({country}) ---");
            PrintRows(byCountry.OrderBy(r => Convert.ToDecimal(r["CostPrice"])).Take(3));

            Console.WriteLine($"\n--- 3 самых дорогих ({country}) ---");
            PrintRows(byCountry.OrderByDescending(r 
                => Convert.ToDecimal(r["CostPrice"])).Take(3));
        }

        static void Top3CheapAndExpensiveAll()
        {
            Console.WriteLine("\n--- 3 самых дешевых по всем странам ---");
            PrintRows(teaTable.AsEnumerable().
                OrderBy(r => Convert.ToDecimal(r["CostPrice"])).Take(3));

            Console.WriteLine("\n--- 3 самых дорогих по всем странам ---");
            PrintRows(teaTable.AsEnumerable().
                OrderByDescending(r => Convert.ToDecimal(r["CostPrice"])).Take(3));
        }

        static void Top3CountriesByTeaCount()
        {
            var top = teaTable.AsEnumerable()
                .GroupBy(r => r["Country"].ToString())
                .Select(g => new { Country = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(3); Console.WriteLine("\n--- Топ-3 стран по количеству чаёв ---");
            foreach (var item in top) Console.WriteLine($"{item.Country}: {item.Count}");
        }
        static void Top3CountriesByTotalGrams()
        {
            var top = teaTable.AsEnumerable()
            .GroupBy(r => r["Country"].ToString())
            .Select(g => new { Country = g.Key, TotalGrams
                = g.Sum(r => Convert.ToInt32(r["Grams"])) })
            .OrderByDescending(x => x.TotalGrams)
            .Take(3);
            Console.WriteLine("\n--- Топ-3 стран по количеству грамм ---");
            foreach (var item in top)
                Console.WriteLine($"{item.Country}: {item.TotalGrams} г.");
        }
        static void Top3ByTypes()
        {
            string[] specificTypes = { "зелёный", "чёрный" };
            foreach (var t in specificTypes)
            {
                Console.WriteLine($"\n--- Топ-3 '{t}' чаёв по количеству грамм ---");
                var top = teaTable.AsEnumerable()
                .Where(r => r["TeaType"].
                    ToString().Equals(t, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(r => Convert.ToInt32(r["Grams"]))
                .Take(3);
                PrintRows(top);
            }
            Console.WriteLine("\n--- Топ-3 чая по каждому виду (общая группировка) ---");
            var allGrouped = teaTable.AsEnumerable()
            .GroupBy(r => r["TeaType"].ToString());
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
		<add name="TeaShopConn"
             connectionString="Data Source=.\SQLDEVELOPER;
			 Initial Catalog=TeaShopDB;
			 Integrated Security=True;
			 TrustServerCertificate=True;"
             providerName="System.Data.SqlClient" />
	</connectionStrings>
 */