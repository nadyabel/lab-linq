using System;
using System.Diagnostics;   // для Stopwatch
using System.Linq;          // для .Take()
using System.Windows;

namespace LabLinq
{
    public partial class MainWindow : Window
    {
        // Создаём экземпляр нашей логики
        private Logic _logic = new Logic();

        public MainWindow()
        {
            InitializeComponent();   // обязательно, генерируется автоматически
        }

        // Этот метод вызывается при нажатии на кнопку
        private void BtnRun_Click(object sender, RoutedEventArgs e)
        {
            // ---- 1. Проверяем ввод ----
            if (!int.TryParse(TxtN.Text, out int n) || n <= 0)
            {
                MessageBox.Show("Введите положительное число N");
                return;
            }

            // ---- 2. Генерируем массив ----
            string[] data = _logic.GenerateArray(n);

            // ---- 3. Замеряем обычный LINQ ----
            Stopwatch sw = Stopwatch.StartNew();

            var evenLinq = _logic.GetEvenLinq(data);
            var oddLinq = _logic.GetOddLinq(data);
            var cond3Linq = _logic.GetCondition3Linq(data);
            var cond4Linq = _logic.GetCondition4Linq(data);

            sw.Stop();
            long timeLinq = sw.ElapsedMilliseconds;

            // ---- 4. Замеряем PLINQ ----
            sw.Restart();    // обнуляем и снова запускаем

            var evenPlinq = _logic.GetEvenPlinq(data);
            var oddPlinq = _logic.GetOddPlinq(data);
            var cond3Plinq = _logic.GetCondition3Plinq(data);
            var cond4Plinq = _logic.GetCondition4Plinq(data);

            sw.Stop();
            long timePlinq = sw.ElapsedMilliseconds;

            // ---- 5. Выводим результаты ----
            // Take(20) — берём только первые 20 элементов, чтобы не тормозило окно
            // string.Join(", ", ...) — склеиваем через запятую
            TxtLinqResult.Text =
                $"Время: {timeLinq} мс\n\n" +
                $"1. Чётные ({evenLinq.Count}):\n" +
                $"{string.Join(", ", evenLinq.Take(20))}\n\n" +
                $"2. Нечётные ({oddLinq.Count}):\n" +
                $"{string.Join(", ", oddLinq.Take(20))}\n\n" +
                $"3. Сумма(2-й и предпоследней) = 6 ({cond3Linq.Count}):\n" +
                $"{string.Join(", ", cond3Linq.Take(20))}\n\n" +
                $"4. Сумма всех цифр = 13 ({cond4Linq.Count}):\n" +
                $"{string.Join(", ", cond4Linq.Take(20))}";

            TxtPlinqResult.Text =
                $"Время: {timePlinq} мс\n\n" +
                $"1. Чётные ({evenPlinq.Count}):\n" +
                $"{string.Join(", ", evenPlinq.Take(20))}\n\n" +
                $"2. Нечётные ({oddPlinq.Count}):\n" +
                $"{string.Join(", ", oddPlinq.Take(20))}\n\n" +
                $"3. Сумма(2-й и предпоследней) = 6 ({cond3Plinq.Count}):\n" +
                $"{string.Join(", ", cond3Plinq.Take(20))}\n\n" +
                $"4. Сумма всех цифр = 13 ({cond4Plinq.Count}):\n" +
                $"{string.Join(", ", cond4Plinq.Take(20))}";
        }
    }
}