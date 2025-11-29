using System;
using System.Threading;

public static class Task3Executor
{
    private static object arrayLock = new object();
    private static int[] dataArray;
    private static bool isSorted = false;

    public static void Execute()
    {
        Console.WriteLine("\n==/ Задание 3: Критические секции (массивы) /==\n");

        dataArray = GenerateRandomArray(20, 1, 100);

        Console.WriteLine("Исходный массив:");
        PrintArray(dataArray);

        Console.WriteLine("\nПервый поток: сортирует массив по возрастанию");
        Console.WriteLine("Второй поток: ищет число в отсортированном массиве\n");

        Console.Write("Введите число для поиска в массиве: ");
        int searchNumber;
        while (!int.TryParse(Console.ReadLine(), out searchNumber))
        {
            Console.Write("Ошибка! Введите целое число: ");
        }

        Thread sortThread = new Thread(SortArray);
        Thread searchThread = new Thread(() => SearchInArray(searchNumber));

        sortThread.Start();
        searchThread.Start();

        sortThread.Join();
        searchThread.Join();

        Console.WriteLine("\nОба потока завершили работу!");
    }

    private static int[] GenerateRandomArray(int size, int min, int max)
    {
        Random random = new Random();
        int[] array = new int[size];

        for (int i = 0; i < size; i++)
        {
            array[i] = random.Next(min, max + 1);
        }

        return array;
    }

    private static void SortArray()
    {
        Console.WriteLine("Поток сортировки: начал работу...");

        lock (arrayLock)
        {
            Console.WriteLine("Поток сортировки: получил доступ к массиву");

            int n = dataArray.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (dataArray[j] > dataArray[j + 1])
                    {
                        int temp = dataArray[j];
                        dataArray[j] = dataArray[j + 1];
                        dataArray[j + 1] = temp;
                    }
                }
            }

            isSorted = true;
            Console.WriteLine("Поток сортировки: массив отсортирован");
            PrintArray(dataArray);
            Thread.Sleep(1000); 
        }

        Console.WriteLine("Поток сортировки: завершил работу");
    }

    private static void SearchInArray(int number)
    {
        Console.WriteLine("Поток поиска: ожидаю завершения сортировки...");

        while (true)
        {
            lock (arrayLock)
            {
                if (isSorted)
                {
                    Console.WriteLine("Поток поиска: начал поиск числа...");

                    int left = 0;
                    int right = dataArray.Length - 1;
                    bool found = false;
                    int position = -1;

                    while (left <= right)
                    {
                        int mid = left + (right - left) / 2;

                        if (dataArray[mid] == number)
                        {
                            found = true;
                            position = mid;
                            break;
                        }
                        else if (dataArray[mid] < number)
                        {
                            left = mid + 1;
                        }
                        else
                        {
                            right = mid - 1;
                        }
                    }

                    if (found)
                    {
                        Console.WriteLine($"Поток поиска: число {number} найдено на позиции {position}");
                    }
                    else
                    {
                        Console.WriteLine($"Поток поиска: число {number} не найдено в массиве");
                    }

                    break;
                }
            }

            Thread.Sleep(100);
        }

        Console.WriteLine("Поток поиска: завершил работу");
    }

    private static void PrintArray(int[] array)
    {
        Console.WriteLine(string.Join(", ", array));
    }
}