
using System;
using System.Numerics;

namespace OneDimensionalArrayConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Введення кількості елементів масиву
            int n = ReadPositiveInt("Введіть кількість елементів масиву n: ");

            // Створення та заповнення масиву
            double[] numbers = new double[n];
            Random random = new Random();

            for (int i = 0; i < numbers.Length; i++)
            {
                double value = -2.9 + random.NextDouble() * (60.3 + 2.9);
                numbers[i] = Math.Round(value, 1);
            }

            Console.WriteLine("\nПочатковий масив:");
            PrintArray(numbers);

            // Пошук індексів мінімального та максимального елементів
            int minIndex = 0;
            int maxIndex = 0;

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < numbers[minIndex])
                {
                    minIndex = i;
                }

                if (numbers[i] > numbers[maxIndex])
                {
                    maxIndex = i;
                }
            }

            Console.WriteLine($"\nМінімальний елемент: {numbers[minIndex]}, індекс: {minIndex}");
            Console.WriteLine($"Максимальний елемент: {numbers[maxIndex]}, індекс: {maxIndex}");

            // Визначення меж ділянки між мінімальним та максимальним елементами
            int leftIndex = Math.Min(minIndex, maxIndex);
            int rightIndex = Math.Max(minIndex, maxIndex);

            int startIndex = leftIndex + 1;
            int length = rightIndex - leftIndex - 1;

            // 1. Добуток індексів елементів між мінімальним та максимальним
            BigInteger product = BigInteger.One;

            for (int i = startIndex; i < rightIndex; i++)
            {
                product *= i;
            }

            Console.WriteLine("\n1. Добуток індексів елементів між мінімальним та максимальним:");
            Console.WriteLine($"Результат: {product}");

            Console.WriteLine("Масив після першої операції:");
            PrintArray(numbers);

            // 2. Сортування елементів між мінімальним та максимальним за спаданням
            Array.Sort(numbers, startIndex, length);
            Array.Reverse(numbers, startIndex, length);

            Console.WriteLine("\n2. Сортування елементів між мінімальним та максимальним за спаданням:");
            PrintArray(numbers);

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }

        // Метод для введення додатного цілого числа
        static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Помилка! Введіть ціле число більше нуля.");
            }
        }

        // Метод для виведення масиву
        static void PrintArray(double[] numbers)
        {
            foreach (double number in numbers)
            {
                Console.Write($"{number:F1}\t");
            }

            Console.WriteLine();
        }
    }
}
