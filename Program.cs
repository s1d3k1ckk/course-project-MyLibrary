using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    class Program
    {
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
            Console.WriteLine("Функция в разработке");
        }

        static void AddYear()
        {
            Console.WriteLine("Добавление книги");
            Console.WriteLine("Функция в разработке");
        }
    }
}
