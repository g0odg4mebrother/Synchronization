using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("==/ ПРАКТИЧЕСКОЕ ЗАДАНИЕ ПО МЕХАНИЗМАМ СИНХРОНИЗАЦИИ /==\n");

        while (true)
        {
            Console.WriteLine("Выберите задание:");
            Console.WriteLine("1 - Механизм событий (Event)");
            Console.WriteLine("2 - Критические секции (файловая обработка)");
            Console.WriteLine("3 - Критические секции (массивы)");
            Console.WriteLine("0 - Выход");

            Console.Write("Ваш выбор: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Task1Executor.Execute();
                    break;
                case "2":
                    Task2Executor.Execute();
                    break;
                case "3":
                    Task3Executor.Execute();
                    break;
                case "0":
                    Console.WriteLine("Выход из программы...");
                    return;
                default:
                    Console.WriteLine("Неверный выбор! Попробуйте снова.");
                    break;
            }

            Console.WriteLine("\n" + new string('=', 60) + "\n");
        }
    }
}