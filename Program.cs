using pract;
using System;
using System.Linq;

namespace Lab_05_C__
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var checker = new Checker();
            var football = new Football("LR5-var5.xls");

            Console.WriteLine("Лабораторная работа 5");
            Console.WriteLine("Файл: LR5-var5.xls\n");

            try
            {
                football.Load();
                Console.WriteLine($"Загружено: стран={football.Countries.Count}, " +
                                  $"клубов={football.Clubs.Count}, " +
                                  $"достижений={football.Achievements.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки: {ex.Message}");
                Console.WriteLine("Проверьте, что LR5-var5.xls лежит в папке с программой.");
                Console.ReadKey();
                return;
            }

            bool running = true;
            while (running)
            {
                PrintMenu();
                string choice = checker.ReadString("Выбор: ");

                try
                {
                    switch (choice)
                    {
                        case "1": football.PrintAll(); break;
                        case "2": DoAddCountry(football, checker); break;
                        case "3": DoAddClub(football, checker); break;
                        case "4": DoAddAchievement(football, checker); break;
                        case "5": DoDeleteCountry(football, checker); break;
                        case "6": DoDeleteClub(football, checker); break;
                        case "7": DoQuery1(football, checker); break;
                        case "8": DoQuery2(football); break;
                        case "9": DoQuery3(football); break;
                        case "10": DoQuery4(football, checker); break;
                        case "11": DoQuery5(football); break;
                        case "12": DoSave(football); break;
                        case "0":
                            running = false;
                            Console.WriteLine("Выход.");
                            break;
                        default:
                            Console.WriteLine("Неверный пункт меню.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

                if (running)
                {
                    Console.WriteLine("\nНажмите Enter для возврата в меню...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        static void PrintMenu()
        {
            Console.WriteLine(" МЕНЮ ");
            Console.WriteLine(" 1. Просмотр всех данных");
            Console.WriteLine(" 2. Добавить страну");
            Console.WriteLine(" 3. Добавить клуб");
            Console.WriteLine(" 4. Добавить достижения");
            Console.WriteLine(" 5. Удалить страну (по id)");
            Console.WriteLine(" 6. Удалить клуб (по id)");
            Console.WriteLine(" 7. Запрос 1: все клубы по диапазону ID (1 табл., перечень)");
            Console.WriteLine(" 8. Запрос 2: общее число клубов (1 табл., значение)");
            Console.WriteLine(" 9. Запрос 3: клубы + страны (2 табл., перечень)");
            Console.WriteLine("10. Запрос 4: золото страны (3 табл., значение)");
            Console.WriteLine("11. Запрос 5: клуб + страна + золото (3 табл., перечень)");
            Console.WriteLine("12. Сохранить в Excel");
            Console.WriteLine(" 0. Выход");
        }

        static void DoAddCountry(Football football, Checker checker)
        {
            string name = checker.ReadName("Название страны: ");
            if (name.Length == 0)
            {
                Console.WriteLine("Пустое название — отмена.");
                return;
            }

            var country = new Country();
            country.CountryName = name;

            bool added = football.AddCountry(country);   
            if (added)
                Console.WriteLine($"Добавлена страна '{name}' с id={country.CountryId}");
            else
                Console.WriteLine($"Страна '{name}' уже существует — дубликат не добавлен.");
        }

        static void DoAddClub(Football football, Checker checker)
        {
            if (football.Countries.Count == 0)
            {
                Console.WriteLine("Сначала добавьте хотя бы одну страну.");
                return;
            }

            Console.WriteLine("Доступные страны:");
            foreach (var c in football.Countries)
                Console.WriteLine($"  {c}");

            string name = checker.ReadName("Название клуба: ");
            if (name.Length == 0)
            {
                Console.WriteLine("Пустое название — отмена.");
                return;
            }

            int countryId = checker.ReadInt("Id страны: ");
            if (!football.Countries.Any(c => c.CountryId == countryId))
            {
                Console.WriteLine($"Страны с id={countryId} не существует.");
                return;
            }

            var club = new Club();
            club.ClubName = name;
            club.CountryId = countryId;

            bool added = football.AddClub(club);   
            if (added)
                Console.WriteLine($"Добавлен клуб '{name}' с id={club.ClubId}");
            else
                Console.WriteLine($"Клуб '{name}' уже существует — дубликат не добавлен.");
        }

        static void DoAddAchievement(Football football, Checker checker)
        {
            if (football.Clubs.Count == 0)
            {
                Console.WriteLine("Сначала добавьте хотя бы один клуб.");
                return;
            }

            Console.WriteLine("Доступные клубы:");
            foreach (var c in football.Clubs)
                Console.WriteLine($"  {c}");

            int clubId = checker.ReadInt("Id клуба: ");
            if (!football.Clubs.Any(c => c.ClubId == clubId))
            {
                Console.WriteLine($"Клуба с id={clubId} не существует.");
                return;
            }

            int gold = checker.ReadInt("Золото: ");
            int silver = checker.ReadInt("Серебро: ");
            int bronze = checker.ReadInt("Бронза: ");

            var ach = new Achievement();
            ach.ClubId = clubId;
            ach.Gold = gold;
            ach.Silver = silver;
            ach.Bronze = bronze;

            bool added = football.AddAchievement(ach);
            if (added)
                Console.WriteLine($"Достижения для клуба {clubId} добавлены.");
            else
                Console.WriteLine($"У клуба {clubId} уже есть достижения — дубликат не добавлен.");
        }

        static void DoDeleteCountry(Football football, Checker checker)
        {
            int id = checker.ReadInt("Id страны для удаления: ");
            bool ok = football.DeleteCountry(id);
            Console.WriteLine(ok ? "Страна удалена." : $"Страны с id={id} не найдено.");
        }

        static void DoDeleteClub(Football football, Checker checker)
        {
            int id = checker.ReadInt("Id клуба для удаления: ");
            bool ok = football.DeleteClub(id);
            Console.WriteLine(ok ? "Клуб (и его достижения) удалён." : $"Клуба с id={id} не найдено.");
        }

        static void DoQuery1(Football football, Checker checker)
        {
            int from = checker.ReadInt("Id от: ");
            int to = checker.ReadInt("Id до: ");

            var result = football.ClubsInIdRange(from, to);

            if (result.Count == 0)
            {
                Console.WriteLine($"Клубов с id в диапазоне [{from}, {to}] не найдено.");
                return;
            }

            Console.WriteLine($"Клубы с id в диапазоне [{from}, {to}]:");
            foreach (var club in result)
                Console.WriteLine($"  {club}");
        }

        static void DoQuery2(Football football)
        {
            int total = football.TotalClubs();
            Console.WriteLine($"Общее количество клубов: {total}");
        }

        static void DoQuery3(Football football)
        {
            var result = football.ClubsWithCountry();
            if (result.Count == 0)
            {
                Console.WriteLine("Нет данных (нужны клубы и страны).");
                return;
            }

            Console.WriteLine("Клуб — Страна:");
            foreach (var (club, country) in result)
                Console.WriteLine($"  {club} — {country}");
        }

        static void DoQuery4(Football football, Checker checker)
        {
            string name = checker.ReadString("Название страны: ");
            if (name.Length == 0)
            {
                Console.WriteLine("Пустой ввод.");
                return;
            }

            int total = football.GoldByCountry(name);
            Console.WriteLine($"Всего золотых медалей у клубов '{name}': {total}");
        }

        static void DoQuery5(Football football)
        {
            var result = football.ClubsWithGold();
            if (result.Count == 0)
            {
                Console.WriteLine("Нет данных (нужны клубы, страны и достижения).");
                return;
            }

            Console.WriteLine("Клуб — Страна — Золото:");
            foreach (var (club, country, gold) in result)
                Console.WriteLine($"  {club} — {country} — {gold}");
        }

        static void DoSave(Football football)
        {
            try
            {
                football.SaveTable();
                Console.WriteLine("Данные сохранены в LR5-var5.xls.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось сохранить: {ex.Message}");
                Console.WriteLine("Возможно, файл открыт в Excel — закройте его.");
            }
        }
    }
}
