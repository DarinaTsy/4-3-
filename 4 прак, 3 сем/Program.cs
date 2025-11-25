using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Text;

namespace Practice4
{
    internal static class Program
    {
        //========== 1 задание ==========

        public static void Months()
        {
            string[] mon12 = { "January", "February", "March",
                "April", "May", "June", "July", "August", "September",
                "October", "November", "December" };

            int n;
            while (true)
            {
                Console.Write("Введите длину названия месяца (>0): ");
                n = int.Parse(Console.ReadLine());
                if (n > 0)
                    break;
            }
            //===== 1А =======
            //оператор запроса
            var selectedMonths = from m in mon12
                                 where m.Length == n
                                 select m;
            
            Console.WriteLine($"\nМесяцы с длиной названия равной {n} (по операторам запроса): ");
            if (!selectedMonths.Any())
                Console.WriteLine("\nТаких месяцев нет.");
            foreach (string mon in selectedMonths)
                Console.Write(mon + " ");

            //методы расширения
            var selectedMonths_2 = mon12.Where(m => m.Length == n);

            Console.WriteLine($"\nМесяцы с длиной названия равной {n} (по методам расширения)");
            if (!selectedMonths_2.Any())
                Console.WriteLine("\nТаких месяцев нет.");
            foreach (string mon_2 in selectedMonths_2)
                Console.Write(mon_2 + " ");

            //===== 1Б =======
            //оператор запроса
            var WinterSummerMon = from m in mon12
                                  where m == "June" || m == "July"
                                  || m == "August" || m == "January"
                                  || m == "December" || m == "February"
                                  select m;
            Console.WriteLine("\nМесяцы зимние и летние (по операторам запроса): ");
            foreach (string mon in WinterSummerMon)
                Console.Write(mon + " ");

            //методы расширения
            var WinterSummerMon_2 = mon12.Where(m => new[]
            {"January",
                "February",
                "June",
                "July",
                "August",
                "December"}.Contains(m));
            Console.WriteLine("\nМесяцы зимние и летние (по методам расширения)");
            foreach (string mon_2 in WinterSummerMon_2)
                Console.Write(mon_2 + " ");

            //======= 1В ========
            //оператор запроса
            var MonSort = from m in mon12
                          orderby m
                          select m;
            Console.WriteLine("\nМесяцы в алфавитном порядке (по операторам запроса)");
            foreach (string mon in MonSort)
                Console.Write(mon + " ");

            //методы расширения
            var MonSort_2 = mon12.OrderBy(m => m);
            Console.WriteLine("\nМесяцы в алфавитном порядке (по методам расширения)");
            foreach (string mon_2 in MonSort_2)
                Console.Write(mon_2 + " ");

            //======= 1Г ========
            //оператор запроса
            var Mon4U = (from m in mon12
                         where m.Contains("u") && m.Length >= 4
                         select m).Count();
            Console.Write("\nКол-во месяцев, содержащие u и с длиной названия не менее 4 (по операторам запроса)\n");
            Console.WriteLine(Mon4U);

            //методы расширения
            var Mon4U_2 = mon12.Count(m => m.Contains("u") && m.Length >= 4);
            Console.Write("Кол-во месяцев, содержащие u и с длиной названия не менее 4 (по методам расширения)\n");
            Console.WriteLine(Mon4U_2);

            return;
        }

        //========== 2 задание ==========
        public class AirCompany
        {
            //закрытые поля
            private string Destination;     // Пункт назначения
            private int NumberOfFlight;       // Номер рейса
            private TimeSpan DepartureTime; // Время вылета
            private string Day;       // День недели

            // дни недели
            private static readonly string[] DaysInWeek =
            {"Понедельник", "Вторник", "Среда",
                "Четверг", "Пятница", "Суббота", "Воскресенье" };

            // открытые cвойства 
            public string destination
            {
                get => Destination;
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("Пункт назначения не может быть пустым");

                    Destination = value;
                }
            }

            public int numberOfFlight
            {
                get => NumberOfFlight; 
                set
                {
                    if (value <= 0)
                        throw new ArgumentException("Номер рейса должен быть положительным");

                    NumberOfFlight = value;
                }
            }

            public TimeSpan departureTime
            {
                get => DepartureTime;
                set
                {
                    if (value < TimeSpan.Zero || value >= TimeSpan.FromHours(24))
                        throw new ArgumentException("Некорректное время вылета");

                    DepartureTime = value;
                }
            }

            public string day
            {
                get => Day;
                set
                {
                    if (Array.IndexOf(DaysInWeek, value) == -1)
                        throw new ArgumentException("Некорректный день недели");

                    Day = value;
                }
            }

            // конструкторы
            public AirCompany() : this("", 1, TimeSpan.Zero, "") { }

            public AirCompany(string destination, int flightNumber,
                           TimeSpan departureTime, string dayOfWeek)
            {
                Destination = destination;      //проверка c помощью set
                NumberOfFlight = flightNumber;
                DepartureTime = departureTime;
                Day = dayOfWeek;
            }

            //Индексатор для пункта назначения
            public char this[int index]
            {
                get
                {
                    // Проверка выхода за границы массива - длины слова
                    if (index < 0 || index >= destination.Length)
                        throw new IndexOutOfRangeException("Индекс вне диапазона");

                    return destination[index];
                }
            }

            // ----- Переопределение ToString() -----
            public override string ToString()
            {
                return $"Пункт: {Destination}, Рейс: {NumberOfFlight}, " +
                       $"Вылет: {DepartureTime:hh\\:mm}, День: {Day}";
            }
        }

        //=========== 3 задание ============

        public static void ListAirCompany()
        {
            List<AirCompany> MyList = new List<AirCompany>();

            MyList.Add(new AirCompany("Москва", 12, new TimeSpan(6, 30, 0), "Понедельник"));
            MyList.Add(new AirCompany("Санкт-Петербург", 14, new TimeSpan(8, 10, 0), "Понедельник"));
            MyList.Add(new AirCompany("Новосибирск", 18, new TimeSpan(9, 45, 0), "Вторник"));
            MyList.Add(new AirCompany("Екатеринбург", 22, new TimeSpan(4, 20, 0), "Вторник"));
            MyList.Add(new AirCompany("Казань", 25, new TimeSpan(13, 50, 0), "Среда"));
            MyList.Add(new AirCompany("Москва", 27, new TimeSpan(0, 15, 0), "Среда"));
            MyList.Add(new AirCompany("Самара", 31, new TimeSpan(7, 40, 0), "Четверг"));
            MyList.Add(new AirCompany("Омск", 33, new TimeSpan(10, 30, 0), "Четверг"));
            MyList.Add(new AirCompany("Санкт-Петербург", 37, new TimeSpan(14, 05, 0), "Пятница"));
            MyList.Add(new AirCompany("Омск", 39, new TimeSpan(1, 55, 0), "Пятница"));
            MyList.Add(new AirCompany("Уфа", 42, new TimeSpan(18, 10, 0), "Суббота"));
            MyList.Add(new AirCompany("Красноярск", 44, new TimeSpan(20, 25, 0), "Суббота"));
            MyList.Add(new AirCompany("Пермь", 47, new TimeSpan(3, 50, 0), "Воскресенье"));
            MyList.Add(new AirCompany("Иркутск", 49, new TimeSpan(11, 45, 0), "Воскресенье"));
            MyList.Add(new AirCompany("Москва", 53, new TimeSpan(13, 35, 0), "Понедельник"));
            MyList.Add(new AirCompany("Омск", 55, new TimeSpan(17, 20, 0), "Понедельник"));
            MyList.Add(new AirCompany("Тюмень", 58, new TimeSpan(9, 00, 0), "Вторник"));
            MyList.Add(new AirCompany("Барнаул", 60, new TimeSpan(2, 40, 0), "Вторник"));
            MyList.Add(new AirCompany("Иркутск", 63, new TimeSpan(5, 10, 0), "Среда"));
            MyList.Add(new AirCompany("Хабаровск", 65, new TimeSpan(23, 20, 0), "Среда"));

            // вывод всех полетов
            foreach (var n in MyList)
                Console.WriteLine(n);

            //========= 4 задание ==========

            Console.WriteLine("\nВведите пункт назначения, до которого ищите рейсы: ");
            string destinationInput = Console.ReadLine();
            Console.WriteLine("\nВведите день недели, для которого ищите количество рейсов: ");
            string dayInput = Console.ReadLine();
            Console.WriteLine("\nВведите способ упорядочения времени вылетов (true = ранние в начале списка, false = поздние в начале списка): ");
            bool earlyOrLate = bool.Parse(Console.ReadLine());

            Console.WriteLine("Результаты LINQ-запросов");

            // 1. Список рейсов до заданного пункта назначения
            var flightsToDestination =
                from f in MyList
                where f.destination == destinationInput
                select f;

            var flightsToDestination_1 =
                MyList.Where(f => f.destination == destinationInput);

            Console.WriteLine($"\n1) Рейсы до {destinationInput}:");

            if (!flightsToDestination.Any())
                Console.WriteLine("Таких нет!");

            foreach (var f in flightsToDestination_1)
                Console.WriteLine(f);


            // 2. Количество рейсов по дню недели
            var count =
                (from f in MyList
                 where f.day == dayInput
                 select f).Count();

            var count_1 =
                MyList.Count(f => f.day == dayInput);

            Console.WriteLine($"\n2) Кол-во рейсов в {dayInput}: {count_1}");


            // 3. Рейс, вылетающий в понедельник раньше всех
            var earliestMonday =
                (from f in MyList
                 where f.day == "Понедельник"
                 orderby f.departureTime
                 select f).FirstOrDefault();

            var earliestMonday_1 =
                MyList.Where(f => f.day == "Понедельник")
                      .OrderBy(f => f.departureTime)
                      .FirstOrDefault();

            Console.WriteLine("\n3) Самый ранний рейс в понедельник:");
            Console.WriteLine(earliestMonday_1);


            // рейс, вылетающий в среду или пятницу позже всех
            var latestWedFri =
                (from f in MyList
                 where f.day == "Среда" || f.day == "Пятница"
                 orderby f.departureTime descending
                 select f).FirstOrDefault();

            var latest_1 =
                MyList.Where(f => f.day == "Среда" || f.day == "Пятница")
                      .OrderByDescending(f => f.departureTime)
                      .FirstOrDefault();

            Console.WriteLine("\n4) Самый поздний рейс в среду или пятницу:");
            Console.WriteLine(latest_1);


            // сортировка полетов по времени вылета (по выбору пользователя)
            var sortedFlights =
                earlyOrLate
                    ? (from f in MyList orderby f.departureTime select f)
                    : (from f in MyList orderby f.departureTime descending select f);

            var sortedFlights_1 =
                earlyOrLate
                    ? MyList.OrderBy(f => f.departureTime)
                    : MyList.OrderByDescending(f => f.departureTime);

            Console.WriteLine("\n5) Рейсы, отсортированные по времени вылета:");
            foreach (var f in sortedFlights_1)
                Console.WriteLine(f);
        }
        
    }

}