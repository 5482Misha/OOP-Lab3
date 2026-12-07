using System;

namespace TwoDimensionalArrayConsole
{
    internal class Program
    {
        // Варіант 2: діапазон [-15.62; 53.36], 2 дробових знаки
        private const double MinValue = -15.62;
        private const double MaxValue = 53.36;
        private const int Digits = 2;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Введення розмірів матриці
            int n = ReadPositiveInt("Введіть кількість рядків n: ");
            int m = ReadPositiveInt("Введіть кількість стовпців m: ");

            // Створення та заповнення матриці
            double[,] matrix = new double[n, m];
            Random random = new Random();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    double value = MinValue + random.NextDouble() * (MaxValue - MinValue);
                    matrix[i, j] = Math.Round(value, Digits);
                }
            }

            Console.WriteLine("\nПочаткова матриця:");
            PrintMatrix(matrix);

            // 1. Кількість рядків, які не містять жодного додатного елемента
            int rowsWithoutPositive = CountRowsWithoutPositive(matrix);

            Console.WriteLine("\n1. Кількість рядків, які не містять жодного додатного елемента:");
            Console.WriteLine($"Результат: {rowsWithoutPositive}");

            Console.WriteLine("Матриця після першої операції (не змінюється):");
            PrintMatrix(matrix);

            // 2. Перестановка стовпців за спаданням суми модулів додатних елементів
            double[] sums = PositiveAbsSums(matrix);

            Console.WriteLine("\n2. Суми модулів додатних елементів по стовпцях:");
            for (int j = 0; j < m; j++)
            {
                Console.WriteLine($"Стовпець {j}: {sums[j].ToString($"F{Digits}")}");
            }

            matrix = SortColumnsBySumDescending(matrix, sums);

            Console.WriteLine("\nМатриця після перестановки стовпців за спаданням сум:");
            PrintMatrix(matrix);

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }

        // Кількість рядків, у яких немає жодного додатного елемента
        static int CountRowsWithoutPositive(double[,] matrix)
        {
            int count = 0;

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                bool hasPositive = false;

                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > 0)
                    {
                        hasPositive = true;
                        break;
                    }
                }

                if (!hasPositive)
                {
                    count++;
                }
            }

            return count;
        }

        // Сума модулів додатних елементів для кожного стовпця
        static double[] PositiveAbsSums(double[,] matrix)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            double[] sums = new double[m];

            for (int j = 0; j < m; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    if (matrix[i, j] > 0)
                    {
                        sums[j] += Math.Abs(matrix[i, j]);
                    }
                }
            }

            return sums;
        }

        // Повертає нову матрицю, у якій стовпці розташовані за спаданням їх сум.
        // Сортування вставками стійке: стовпці з однаковою сумою зберігають порядок.
        static double[,] SortColumnsBySumDescending(double[,] matrix, double[] sums)
        {
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);

            // order[k] — індекс початкового стовпця, який стане k-им
            int[] order = new int[m];
            for (int j = 0; j < m; j++)
            {
                order[j] = j;
            }

            for (int k = 1; k < m; k++)
            {
                int current = order[k];
                int p = k - 1;

                while (p >= 0 && sums[order[p]] < sums[current])
                {
                    order[p + 1] = order[p];
                    p--;
                }

                order[p + 1] = current;
            }

            double[,] result = new double[n, m];

            for (int j = 0; j < m; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    result[i, j] = matrix[i, order[j]];
                }
            }

            return result;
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

        // Метод для виведення матриці
        static void PrintMatrix(double[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j].ToString($"F{Digits}"),10}");
                }

                Console.WriteLine();
            }
        }
    }
}