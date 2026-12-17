using System;
using System.Configuration;
using System.Globalization;
using System.Linq;
using MailingListApp.Data;
using MailingListApp.Models;

namespace MailingListApp
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            string connectionString = ConfigurationManager
                .ConnectionStrings["MailingListConnection"]?
                .ConnectionString;

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                Console.WriteLine("Ошибка: строка подключения 'MailingListConnection' не найдена в App.config.");
                return;
            }

            var repo = new MailingRepository(connectionString);

            while (true)
            {
                Console.WriteLine("\n================ СПИСОК РАССЫЛКИ (DAPPER) ================");
                Console.WriteLine("--- ЗАДАНИЕ 1: Добавление (INSERT) ---");
                Console.WriteLine(" 1. Добавить страну");
                Console.WriteLine(" 2. Добавить город");
                Console.WriteLine(" 3. Добавить покупателя");
                Console.WriteLine(" 4. Добавить раздел");
                Console.WriteLine(" 5. Добавить акционный товар");

                Console.WriteLine("\n--- ЗАДАНИЕ 2: Обновление (UPDATE) ---");
                Console.WriteLine(" 6. Обновить страну");
                Console.WriteLine(" 7. Обновить город");
                Console.WriteLine(" 8. Обновить покупателя");
                Console.WriteLine(" 9. Обновить раздел");
                Console.WriteLine("10. Обновить акционный товар");

                Console.WriteLine("\n--- ЗАДАНИЕ 3: Удаление (DELETE) ---");
                Console.WriteLine("11. Удалить страну");
                Console.WriteLine("12. Удалить город");
                Console.WriteLine("13. Удалить покупателя");
                Console.WriteLine("14. Удалить раздел");
                Console.WriteLine("15. Удалить акционный товар");

                Console.WriteLine("\n--- ЗАДАНИЕ 4: Выборки (SELECT) ---");
                Console.WriteLine("16. Показать города конкретной страны");
                Console.WriteLine("17. Показать разделы конкретного покупателя");
                Console.WriteLine("18. Показать акционные товары конкретного раздела");

                Console.WriteLine("\n 0. Выход");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            string countryName = ReadString("Введите название страны: ");
                            int newCountryId = repo.AddCountry(new Country { Name = countryName });
                            Console.WriteLine($"Страна добавлена с ID: {newCountryId}");
                            break;

                        case "2":
                            string cityName = ReadString("Введите название города: ");
                            int countryIdForCity = ReadInt("Введите ID страны: ");
                            int newCityId = repo.AddCity(new City
                            {
                                Name = cityName,
                                CountryId = countryIdForCity
                            });
                            Console.WriteLine($"Город добавлен с ID: {newCityId}");
                            break;

                        case "3":
                            var newCustomer = new Customer
                            {
                                FullName = ReadString("Введите ФИО покупателя: "),
                                BirthDate = ReadDate("Введите дату рождения (дд.мм.гггг): "),
                                Gender = ReadString("Введите пол (М/Ж): "),
                                Email = ReadString("Введите Email: "),
                                CityId = ReadInt("Введите ID города: ")
                            };
                            int newCustomerId = repo.AddCustomer(newCustomer);
                            Console.WriteLine($"Покупатель добавлен с ID: {newCustomerId}");
                            break;

                        case "4":
                            string sectionName = ReadString("Введите название раздела: ");
                            int newSectionId = repo.AddSection(new Section { Name = sectionName });
                            Console.WriteLine($"Раздел добавлен с ID: {newSectionId}");
                            break;

                        case "5":
                            var newItem = new PromotionalItem
                            {
                                Title = ReadString("Введите название акционного товара: "),
                                SectionId = ReadInt("Введите ID раздела: "),
                                StartDate = ReadDate("Введите дату начала акции (дд.мм.гггг): "),
                                EndDate = ReadDate("Введите дату окончания акции (дд.мм.гггг): ")
                            };
                            int newItemId = repo.AddPromotionalItem(newItem);
                            Console.WriteLine($"Акционный товар добавлен с ID: {newItemId}");
                            break;

                        case "6":
                            var updCountry = new Country
                            {
                                Id = ReadInt("Введите ID страны для обновления: "),
                                Name = ReadString("Введите новое название страны: ")
                            };
                            PrintUpdateResult(repo.UpdateCountry(updCountry));
                            break;

                        case "7":
                            var updCity = new City
                            {
                                Id = ReadInt("Введите ID города для обновления: "),
                                Name = ReadString("Введите новое название города: "),
                                CountryId = ReadInt("Введите новый ID страны: ")
                            };
                            PrintUpdateResult(repo.UpdateCity(updCity));
                            break;

                        case "8":
                            var updCustomer = new Customer
                            {
                                Id = ReadInt("Введите ID покупателя для обновления: "),
                                FullName = ReadString("Введите новое ФИО: "),
                                BirthDate = ReadDate("Введите новую дату рождения (дд.мм.гггг): "),
                                Gender = ReadString("Введите новый пол (М/Ж): "),
                                Email = ReadString("Введите новый Email: "),
                                CityId = ReadInt("Введите новый ID города: ")
                            };
                            PrintUpdateResult(repo.UpdateCustomer(updCustomer));
                            break;

                        case "9":
                            var updSection = new Section
                            {
                                Id = ReadInt("Введите ID раздела для обновления: "),
                                Name = ReadString("Введите новое название раздела: ")
                            };
                            PrintUpdateResult(repo.UpdateSection(updSection));
                            break;

                        case "10":
                            var updItem = new PromotionalItem
                            {
                                Id = ReadInt("Введите ID товара для обновления: "),
                                Title = ReadString("Введите новое название товара: "),
                                SectionId = ReadInt("Введите новый ID раздела: "),
                                StartDate = ReadDate("Введите новую дату начала (дд.мм.гггг): "),
                                EndDate = ReadDate("Введите новую дату окончания (дд.мм.гггг): ")
                            };
                            PrintUpdateResult(repo.UpdatePromotionalItem(updItem));
                            break;

                        case "11":
                            int delCountryId = ReadInt("Введите ID страны для удаления: ");
                            PrintDeleteResult(repo.DeleteCountry(delCountryId));
                            break;

                        case "12":
                            int delCityId = ReadInt("Введите ID города для удаления: ");
                            PrintDeleteResult(repo.DeleteCity(delCityId));
                            break;

                        case "13":
                            int delCustomerId = ReadInt("Введите ID покупателя для удаления: ");
                            PrintDeleteResult(repo.DeleteCustomer(delCustomerId));
                            break;

                        case "14":
                            int delSectionId = ReadInt("Введите ID раздела для удаления: ");
                            PrintDeleteResult(repo.DeleteSection(delSectionId));
                            break;

                        case "15":
                            int delItemId = ReadInt("Введите ID акционного товара для удаления: ");
                            PrintDeleteResult(repo.DeletePromotionalItem(delItemId));
                            break;

                        case "16":
                            int searchCountryId = ReadInt("Введите ID страны: ");
                            var cities = repo.GetCitiesByCountry(searchCountryId).ToList();
                            if (!cities.Any())
                                Console.WriteLine("Города для указанной страны не найдены.");
                            else
                                foreach (var city in cities)
                                    Console.WriteLine($"ID: {city.Id} | Город: {city.Name}");
                            break;
                        case "17":
                            int searchCustomerId = ReadInt("Введите ID покупателя: ");
                            var sections = repo.GetSectionsByCustomer(searchCustomerId).ToList();
                            if (!sections.Any())
                                Console.WriteLine("Разделы для указанного покупателя не найдены.");
                            else
                                foreach (var sec in sections)
                                    Console.WriteLine($"ID: {sec.Id} | Раздел: {sec.Name}");
                            break;
                        case "18":
                            int searchSectionId = ReadInt("Введите ID раздела: ");
                            var items = repo.GetPromotionalItemsBySection(searchSectionId).ToList();
                            if (!items.Any())
                                Console.WriteLine("Акционные товары для указанного раздела не найдены.");
                            else
                                foreach (var item in items)
                                    Console.WriteLine($"ID: {item.Id} | Товар: {item.Title} | Акция: {item.StartDate:dd.MM.yyyy} - {item.EndDate:dd.MM.yyyy}");
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при работе с БД: {ex.Message}");
                }
            }
        }

        private static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Значение не может быть пустым.");
            }
        }
        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                    return result;
                Console.WriteLine("Ошибка: введите корректное целое число.");
            }
        }
        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (DateTime.TryParseExact(input, new[] { "dd.MM.yyyy", "yyyy-MM-dd", "d.M.yyyy" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Ошибка: введите дату в формате дд.мм.гггг (например, 25.12.2026).");
            }
        }
        private static void PrintUpdateResult(bool isSuccess)
        {
            Console.WriteLine(isSuccess
                ? "Запись успешно обновлена." : "Запись с указанным ID не найдена.");
        }
        private static void PrintDeleteResult(bool isSuccess)
        {
            Console.WriteLine(isSuccess
                ? "Запись успешно удалена." : "Запись с указанным ID не найдена.");
        }
    }
}