using System;
using IntegerArrayLibrary;

namespace TestIntegerArray
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Тестування класу IntegerArray ===\n");

            IntegerArray arr = new IntegerArray(5);

            Console.WriteLine("Заповнення масиву:");
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = i * 10;
                Console.WriteLine($"arr[{i}] = {arr[i]}");
            }

            Console.WriteLine("\n=== Тест захисту від виходу за межі ===");

            Console.WriteLine("Спроба читання arr[10]:");
            int val = arr[10];

            Console.WriteLine("\nСпроба запису arr[-1] = 999:");
            arr[-1] = 999;

            Console.WriteLine($"\n=== Властивість Length ===");
            Console.WriteLine($"Довжина масиву: {arr.Length}");

            Console.WriteLine("\n=== Коректна робота ===");
            Console.WriteLine("Змінюємо arr[2] = 555:");
            arr[2] = 555;

            Console.WriteLine("Вміст масиву після змін:");
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"arr[{i}] = {arr[i]}");
            }

            Console.WriteLine("\nПрограма завершена. Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}