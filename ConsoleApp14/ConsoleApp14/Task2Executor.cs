using System;
using System.IO;
using System.Threading;
using System.Text.RegularExpressions;

public static class Task2Executor
{
    private static object fileLock = new object();
    private static string fileContent = "";
    private static int sentenceCount = 0;

    public static void Execute()
    {
        Console.WriteLine("\n==/ Задание 2: Критические секции (файловая обработка) /==\n");

        string filePath = "test_file.txt";
        CreateTestFile(filePath);

        Console.WriteLine($"Создан тестовый файл: {filePath}");
        Console.WriteLine("Первый поток: подсчитывает количество предложений");
        Console.WriteLine("Второй поток: заменяет все '!' на '#' после завершения первого\n");

        Thread countThread = new Thread(() => CountSentences(filePath));
        Thread modifyThread = new Thread(() => ModifyFile(filePath));

        countThread.Start();
        modifyThread.Start();

        countThread.Join();
        modifyThread.Join();

        Console.WriteLine("\nОба потока завершили работу!");
        Console.WriteLine($"Итоговое количество предложений: {sentenceCount}");

        Console.WriteLine("\nСодержимое файла после модификации:");
        Console.WriteLine(File.ReadAllText(filePath));

        File.Delete(filePath);
    }

    private static void CreateTestFile(string filePath)
    {
        string testContent = @"Это первое предложение. А это второе!
Третье предложение с восклицательным знаком! 
Четвертое предложение. Пятое с двумя знаками!! 
Шестое предложение! Седьмое. Восьмое! Девятое.";

        File.WriteAllText(filePath, testContent);
    }

    private static void CountSentences(string filePath)
    {
        Console.WriteLine("Поток подсчета: начал работу...");

        lock (fileLock)
        {
            fileContent = File.ReadAllText(filePath);
            Console.WriteLine("Поток подсчета: файл прочитан");

            string[] sentences = Regex.Split(fileContent, @"[.!?]+");
            sentenceCount = sentences.Length - 1;
            Console.WriteLine($"Поток подсчета: найдено {sentenceCount} предложений");
            Thread.Sleep(1000);
        }

        Console.WriteLine("Поток подсчета: завершил работу");
    }

    private static void ModifyFile(string filePath)
    {
        Console.WriteLine("Поток модификации: ожидаю завершения подсчета...");

        lock (fileLock)
        {
            Console.WriteLine("Поток модификации: начал модификацию файла");

            string modifiedContent = fileContent.Replace('!', '#');
            File.WriteAllText(filePath, modifiedContent);

            Console.WriteLine("Поток модификации: все '!' заменены на '#'");
            Thread.Sleep(500); 
        }

        Console.WriteLine("Поток модификации: завершил работу");
    }
}