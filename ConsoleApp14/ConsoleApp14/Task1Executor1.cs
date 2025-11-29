using System;
using System.Collections.Generic;
using System.Threading;

public static class Task1Executor
{
    private static AutoResetEvent dataGeneratedEvent = new AutoResetEvent(false);
    private static List<int> numbers = new List<int>();
    private static object lockObject = new object();

    public static void Execute()
    {
        Console.WriteLine("\n==/ Задание 1: Механизм событий /==\n");
        Console.WriteLine("Первый поток генерирует 1000 чисел (0-5000)");
        Console.WriteLine("Три потока ожидают завершения генерации и анализируют данные\n");

        Thread maxThread = new Thread(FindMax);
        Thread minThread = new Thread(FindMin);
        Thread avgThread = new Thread(FindAverage);

        maxThread.Start();
        minThread.Start();
        avgThread.Start();

        Thread generatorThread = new Thread(GenerateNumbers);
        generatorThread.Start();

        generatorThread.Join();
        maxThread.Join();
        minThread.Join();
        avgThread.Join();

        Console.WriteLine("\nВсе потоки завершили работу!");
    }

    private static void GenerateNumbers()
    {
        Console.WriteLine("Поток генерации: начал генерацию 1000 чисел...");
        Random random = new Random();

        lock (lockObject)
        {
            numbers.Clear();
            for (int i = 0; i < 1000; i++)
            {
                numbers.Add(random.Next(0, 5001));
            }
        }

        Console.WriteLine($"Поток генерации: сгенерировано {numbers.Count} чисел");
        Console.WriteLine("Поток генерации: сигнализирую о завершении генерации...");

        dataGeneratedEvent.Set();
    }

    private static void FindMax()
    {
        Console.WriteLine("Поток максимума: ожидаю завершения генерации...");
        dataGeneratedEvent.WaitOne();

        lock (lockObject)
        {
            if (numbers.Count > 0)
            {
                int max = numbers[0];
                foreach (int num in numbers)
                {
                    if (num > max) max = num;
                }
                Console.WriteLine($"Поток максимума: максимальное число = {max}");
            }
        }

        dataGeneratedEvent.Set();
    }

    private static void FindMin()
    {
        Console.WriteLine("Поток минимума: ожидаю завершения генерации...");
        dataGeneratedEvent.WaitOne(); 

        lock (lockObject)
        {
            if (numbers.Count > 0)
            {
                int min = numbers[0];
                foreach (int num in numbers)
                {
                    if (num < min) min = num;
                }
                Console.WriteLine($"Поток минимума: минимальное число = {min}");
            }
        }

        dataGeneratedEvent.Set();
    }

    private static void FindAverage()
    {
        Console.WriteLine("Поток среднего: ожидаю завершения генерации...");
        dataGeneratedEvent.WaitOne(); 

        lock (lockObject)
        {
            if (numbers.Count > 0)
            {
                double sum = 0;
                foreach (int num in numbers)
                {
                    sum += num;
                }
                double average = sum / numbers.Count;
                Console.WriteLine($"Поток среднего: среднее арифметическое = {average:F2}");
            }
        }
    }
}