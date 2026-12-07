using System.Globalization;
using System.Numerics;
using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        // Варіант 2: діапазон [-2.9; 60.3], 1 дробовий знак
        private const double MinValue = -2.9;
        private const double MaxValue = 60.3;
        private const int Digits = 1;

        private readonly Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            // Перевірка введення n
            if (!int.TryParse(txtN.Text, out int n) || n <= 0)
            {
                MessageBox.Show("Введіть ціле число n більше нуля.", "Помилка введення",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                txtN.Focus();
                txtN.SelectAll();
                return;
            }

            // Створення та заповнення масиву
            double[] numbers = new double[n];

            for (int i = 0; i < numbers.Length; i++)
            {
                double value = MinValue + random.NextDouble() * (MaxValue - MinValue);
                numbers[i] = Math.Round(value, Digits);
            }

            txtInitial.Text = FormatArray(numbers);

            // Індекси мінімального та максимального елементів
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

            int leftIndex = Math.Min(minIndex, maxIndex);
            int rightIndex = Math.Max(minIndex, maxIndex);
            int startIndex = leftIndex + 1;
            int length = Math.Max(0, rightIndex - leftIndex - 1);

            // 1. Добуток індексів елементів між мінімальним та максимальним
            string info = $"Мінімум: {numbers[minIndex].ToString("F1")} (індекс {minIndex}); " +
                          $"максимум: {numbers[maxIndex].ToString("F1")} (індекс {maxIndex}).\n";

            if (length == 0)
            {
                info += "Між мінімальним та максимальним елементами немає жодного елемента.";
            }
            else
            {
                BigInteger product = BigInteger.One;

                for (int i = startIndex; i < rightIndex; i++)
                {
                    product *= i;
                }

                info += $"Добуток індексів: {product}";
            }

            txtProduct.Text = info;

            // 2. Сортування елементів між мінімальним та максимальним за спаданням
            if (length > 1)
            {
                Array.Sort(numbers, startIndex, length);
                Array.Reverse(numbers, startIndex, length);
            }

            txtSorted.Text = FormatArray(numbers);
        }

        // Перетворення масиву в рядок
        private static string FormatArray(double[] numbers)
        {
            return string.Join("   ", numbers.Select(x => x.ToString("F1", CultureInfo.CurrentCulture)));
        }
    }
}