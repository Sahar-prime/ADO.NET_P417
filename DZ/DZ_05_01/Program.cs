using System;
using System.Linq;

namespace DZ_05_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using (var db = new CountriesDataDataContext())
            {
                Console.WriteLine("=== ЗАДАНИЕ 2 ===");

                // 1. Отобразить всю информацию о странах
                var allCountriesInfo = db.Countries.Select(c => new
                {
                    c.Name,
                    c.Area,
                    c.Population,
                    Continent = c.Continent.Name,
                    Capital = c.Cities.FirstOrDefault(city => city.IsCapital).Name
                });
                Console.WriteLine("\n1. Вся информация о странах:");
                foreach (var c in allCountriesInfo)
                    Console.WriteLine($"{c.Name} | Часть света: {c.Continent} | Столица: {c.Capital} | Площадь: {c.Area} | Население: {c.Population}");

                // 2. Отобразить название стран
                var countryNames = db.Countries.Select(c => c.Name);
                Console.WriteLine("\n2. Названия стран: " + string.Join(", ", countryNames));

                // 3. Отобразить название столиц
                var capitalNames = db.Cities
                    .Where(city => city.IsCapital)
                    .Select(city => city.Name);
                Console.WriteLine("\n3. Названия столиц: " + string.Join(", ", capitalNames));

                // 4. Отобразить название крупных городов конкретной страны (например, Россия)
                string targetCountry = "Россия";
                var bigCities = db.Cities
                    .Where(city => city.Country.Name == targetCountry && !city.IsCapital)
                    .Select(city => city.Name);
                Console.WriteLine($"\n4. Крупные города ({targetCountry}): " + string.Join(", ", bigCities));

                // 5. Отобразить название столиц с количеством жителей больше пяти миллионов
                var bigCapitals = db.Cities
                    .Where(city => city.IsCapital && city.Population > 5_000_000)
                    .Select(city => city.Name);
                Console.WriteLine("\n5. Столицы с населением > 5 млн: " + string.Join(", ", bigCapitals));

                // 6. Отобразить название всех европейских стран
                var europeanCountries = db.Countries
                    .Where(c => c.Continent.Name == "Европа")
                    .Select(c => c.Name);
                Console.WriteLine("\n6. Европейские страны: " + string.Join(", ", europeanCountries));

                // 7. Отобразить название стран с площадью большей конкретного числа
                double minArea = 600_000;
                var largeCountries = db.Countries
                    .Where(c => c.Area > minArea)
                    .Select(c => c.Name);
                Console.WriteLine($"\n7. Страны с площадью > {minArea}: " + string.Join(", ", largeCountries));


                Console.WriteLine("\n=== ЗАДАНИЕ 3 ===");

                // 1. Отобразить все столицы, у которых в названии есть буквы 'a', 'p'
                var capitalsWithAP = db.Cities
                    .Where(city => city.IsCapital && (city.Name.Contains("a") || city.Name.Contains("p") || city.Name.Contains("A") || city.Name.Contains("P")))
                    .Select(city => city.Name);
                Console.WriteLine("\n1. Столицы с буквами 'a' или 'p': " + string.Join(", ", capitalsWithAP));

                // 2. Отобразить все столицы, у которых название начинается с буквы 'k'
                var capitalsStartWithK = db.Cities
                    .Where(city => city.IsCapital && city.Name.StartsWith("K"))
                    .Select(city => city.Name);
                Console.WriteLine("\n2. Столицы на букву 'K': " + string.Join(", ", capitalsStartWithK));

                // 3. Отобразить название стран, у которых площадь находится в указанном диапазоне
                double areaFrom = 300_000;
                double areaTo = 700_000;
                var countriesInAreaRange = db.Countries
                    .Where(c => c.Area >= areaFrom && c.Area <= areaTo)
                    .Select(c => c.Name);
                Console.WriteLine($"\n3. Страны с площадью от {areaFrom} до {areaTo}: " + string.Join(", ", countriesInAreaRange));

                // 4. Отобразить название стран, у которых количество жителей больше указанного числа
                long minPopulation = 70_000_000;
                var populatedCountries = db.Countries
                    .Where(c => c.Population > minPopulation)
                    .Select(c => c.Name);
                Console.WriteLine($"\n4. Страны с населением > {minPopulation}: " + string.Join(", ", populatedCountries));


                Console.WriteLine("\n=== ЗАДАНИЕ 4 ===");

                // 1. Показать топ-5 стран по площади
                var top5AreaCountries = db.Countries
                    .OrderByDescending(c => c.Area)
                    .Take(5)
                    .Select(c => new { c.Name, c.Area });
                Console.WriteLine("\n1. Топ-5 стран по площади:");
                foreach (var c in top5AreaCountries) Console.WriteLine($"   {c.Name} - {c.Area}");

                // 2. Показать топ-5 столиц по количеству жителей
                var top5PopCapitals = db.Cities
                    .Where(city => city.IsCapital)
                    .OrderByDescending(city => city.Population)
                    .Take(5)
                    .Select(city => new { city.Name, city.Population });
                Console.WriteLine("\n2. Топ-5 столиц по населению:");
                foreach (var city in top5PopCapitals) Console.WriteLine($"   {city.Name} - {city.Population}");

                // 3. Показать страну с самой большой площадью
                var largestCountry = db.Countries
                    .OrderByDescending(c => c.Area)
                    .FirstOrDefault();
                Console.WriteLine($"\n3. Страна с самой большой площадью: {largestCountry?.Name} ({largestCountry?.Area})");

                // 4. Показать столицу с самым большим количеством жителей
                var largestCapital = db.Cities
                    .Where(city => city.IsCapital)
                    .OrderByDescending(city => city.Population)
                    .FirstOrDefault();
                Console.WriteLine($"\n4. Столица с самым большим населением: {largestCapital?.Name} ({largestCapital?.Population})");

                // 5. Показать страну с самой маленькой площадью в Европе
                var smallestEuroCountry = db.Countries
                    .Where(c => c.Continent.Name == "Европа")
                    .OrderBy(c => c.Area)
                    .FirstOrDefault();
                Console.WriteLine($"\n5. Самая маленькая страна в Европе: {smallestEuroCountry?.Name} ({smallestEuroCountry?.Area})");

                // 6. Показать среднюю площадь стран в Европе
                var avgEuroArea = db.Countries
                    .Where(c => c.Continent.Name == "Европа")
                    .Average(c => c.Area);
                Console.WriteLine($"\n6. Средняя площадь стран в Европе: {avgEuroArea:F2}");

                // 7. Показать топ-3 городов по количеству жителей для конкретной страны
                var top3CitiesInCountry = db.Cities
                    .Where(city => city.Country.Name == targetCountry)
                    .OrderByDescending(city => city.Population)
                    .Take(3)
                    .Select(city => new { city.Name, city.Population });
                Console.WriteLine($"\n7. Топ-3 городов ({targetCountry}):");
                foreach (var city in top3CitiesInCountry) Console.WriteLine($"   {city.Name} - {city.Population}");

                // 8. Показать общее количество стран
                int totalCountries = db.Countries.Count();
                Console.WriteLine($"\n8. Общее количество стран: {totalCountries}");

                // 9. Показать часть света с максимальным количеством стран
                var topContinent = db.Continents
                    .OrderByDescending(cont => cont.Countries.Count)
                    .Select(cont => new { cont.Name, Count = cont.Countries.Count })
                    .FirstOrDefault();
                Console.WriteLine($"\n9. Часть света с макс. количеством стран: {topContinent?.Name} ({topContinent?.Count})");

                // 10. Показать количество стран в каждой части света
                var countriesPerContinent = db.Continents
                    .Select(cont => new { cont.Name, Count = cont.Countries.Count });
                Console.WriteLine("\n10. Количество стран по частям света:");
                foreach (var item in countriesPerContinent) Console.WriteLine($"   {item.Name}: {item.Count}");
            }

            Console.ReadLine();
        }
    }
}
