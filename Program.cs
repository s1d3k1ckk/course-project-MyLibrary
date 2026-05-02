using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    class Program
    {
        const int MaxValue = 100;
        static string[] Title = new string[MaxValue];
        static int[] Year = new int[MaxValue];
        static int[] Quantity = new int[MaxValue];
        static int Count = 0;

        static void Main(string[] args)
        {
            Console.Title = "Управление библиотекой";
            bool isRunnig = true;
            while (isRunnig)
            {
                Console.Clear();
                ShowMenu();
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ViewTitle();
                        Console.ReadKey();
                        break;
                    case "2":
                        AddYear();
                        Console.ReadKey();
                        break;
                    case "3":
                        isRunnig = false;
                        Console.Write("Программа завершена");
                        break;
                    default:
                        Console.WriteLine("Вы ввели неправильную команду!");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("========== Система управлением библиотеки ==========");
            Console.WriteLine("1.Просмотр библиотеки");
            Console.WriteLine("2.Добавить книгу");
            Console.WriteLine("3.Выход");
            Console.WriteLine("Выберите действия");
        }

        static void ViewTitle()
        {
            Console.WriteLine("Список книг");
            if (Count == 0)
            {
                Console.WriteLine("Список книг пуст");
                return;
            }
            Console.WriteLine("{0, -20} {1, -10} {2, -10}", "Название книги", "Год издания", "Количество страниц");
            Console.WriteLine(new string('-', 45));
            for (int i = 0; i < Count; i++)
            {
                Console.WriteLine("{0, -20} {1, -10} {2, -10}",
                    Title[i], Year[i], Quantity[i]);
            }
            Console.WriteLine($"Количество записей {Count}");
        }

        static void AddYear()
        {
            Console.WriteLine("Добавление книги");
            if (Count >= MaxValue)
            {
                Console.WriteLine("Ошибка добавления, мест больше нет");
                return;
            }

            try
            {
                Console.WriteLine("Введите название книги");
                string title = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(title))
                {
                    Console.WriteLine("Название не может быть пустым!");
                    return;
                }

                Console.WriteLine("Введите год издания книги");
                if (!int.TryParse(Console.ReadLine(), out int publication) || publication < 0)
                {
                    Console.WriteLine("Некорректный год издания!");
                    return;
                }

                Console.WriteLine("Введите количество страниц книги");
                if (!int.TryParse(Console.ReadLine(), out int pages) || pages <= 0)
                {
                    Console.WriteLine("Некорректное количество страниц!");
                    return;
                }

                Title[Count] = title;
                Year[Count] = publication;
                Quantity[Count] = pages;
                Count++;
                Console.WriteLine("Запись добавлена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
