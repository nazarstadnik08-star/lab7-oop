using System;
using LinkedListLibrary; 

namespace ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;// Встановлення кодування для коректного відображення символів
            SinglyLinkedList list = new SinglyLinkedList();// Створення нового односпрямованого списку

            Console.WriteLine("=== Використання списку (Варіант 11) ===");
            Console.Write("Скільки чисел ввести? ");
            if (!int.TryParse(Console.ReadLine(), out int count)) return;// Читання кількості чисел для введення і перевірка на коректність

            for (int i = 0; i < count; i++)
            {
                Console.Write($"Число {i + 1}: ");
                if (short.TryParse(Console.ReadLine(), out short val))// Читання числа і перевірка на коректність
                    list.AddFirst(val);
            }

            Console.WriteLine("\nЕлементи списку (через foreach):");
            foreach (var x in list) Console.Write(x + " ");

            Console.WriteLine($"\n\nПерше кратне 3: {list.FindFirstMultiple(3)}");// Виведення першого елемента, кратного 3
            Console.WriteLine($"Добуток менших за середнє: {list.ProductSmallerThanAverage()}");// Виведення добутку елементів, менших за середнє значення
            list.RemoveGreaterNodes();
            Console.WriteLine("Після видалення елементів більших за середнє:");// Виведення елементів списку після видалення більших за середнє значення
            foreach (var x in list) Console.Write(x + " ");
        }
    }
}