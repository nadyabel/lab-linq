using System;
using System.Collections.Generic;
using System.Linq;

namespace LabLinq // ← это должно совпадать с именем твоего проекта!
{
    // Класс, где живёт вся "умная" логика. Он не знает ничего про кнопки и окно.
    public class Logic
    {
        // ===== 1. Генерация массива строк =====
        // Принимает число N — сколько строк создать.
        // Возвращает массив строк, где каждая строка — случайное число.
        public string[] GenerateArray(int n)
        {
            Random rnd = new Random();         // объект для генерации случайных чисел
            string[] result = new string[n];   // создаём пустой массив нужного размера

            for (int i = 0; i < n; i++)        // проходим по всем ячейкам
            {
                // rnd.Next(1000, 1000000) — случайное число от 1000 до 999999
                // .ToString() — превращаем число в строку
                result[i] = rnd.Next(1000, 1000000).ToString();
            }
            return result;                     // возвращаем готовый массив
        }

        // ===== 2. Вспомогательные проверки =====
        // Эти методы принимают ОДНУ строку и говорят "да/нет".

        // Условие 3: длина > 3, и сумма второй и предпоследней цифры = 6
        private bool IsCondition3(string s)
        {
            // Если длина 3 или меньше — сразу нет (нам нужна вторая и предпоследняя)
            if (s.Length <= 3) return false;

            // s[1] — это второй символ (индексы начинаются с 0!)
            // Вычитаем '0', чтобы превратить символ '5' в число 5
            int second = s[1] - '0';

            // s[s.Length - 2] — предпоследний символ
            int preLast = s[s.Length - 2] - '0';

            // Проверяем, что их сумма равна 6
            return (second + preLast) == 6;
        }

        // Условие 4: сумма всех цифр = 13
        private bool IsCondition4(string s)
        {
            int sum = 0;                       // счётчик суммы
            foreach (char c in s)              // идём по каждому символу строки
            {
                sum += c - '0';                // превращаем char в int и прибавляем
            }
            return sum == 13;                  // true, если сумма ровно 13
        }

        // ===== 3. Четыре LINQ-запроса (обычные) =====

        public List<int> GetEvenLinq(string[] data)
        {
            // Where — фильтр (берём только подходящие)
            // Select — превращаем строку обратно в число
            // OrderByDescending — сортируем по убыванию
            // ToList — материализуем в список
            return data
                .Where(s => int.Parse(s) % 2 == 0) // чётные: остаток от деления на 2 равен 0
                .Select(s => int.Parse(s))         // строку → число
                .OrderByDescending(x => x)         // по убыванию
                .ToList();                         // список
        }

        public List<int> GetOddLinq(string[] data)
        {
            return data
                .Where(s => int.Parse(s) % 2 != 0) // нечётные
                .Select(s => int.Parse(s))
                .OrderByDescending(x => x)
                .ToList();
        }

        public List<int> GetCondition3Linq(string[] data)
        {
            return data
                .Where(s => IsCondition3(s))       // используем наш вспомогательный метод
                .Select(s => int.Parse(s))
                .OrderByDescending(x => x)
                .ToList();
        }

        public List<int> GetCondition4Linq(string[] data)
        {
            return data
                .Where(s => IsCondition4(s))
                .Select(s => int.Parse(s))
                .OrderByDescending(x => x)
                .ToList();
        }

        // ===== 4. Те же четыре запроса, но PLINQ =====

        public List<int> GetEvenPlinq(string[] data)
        {
            // Единственное отличие: добавляем .AsParallel() в начале
            return data
                .AsParallel()                      // ← ВОТ ЭТО ГЛАВНОЕ ОТЛИЧИЕ
                .Where(s => int.Parse(s) % 2 == 0)
                .Select(s => int.Parse(s))
                .OrderByDescending(x => x)
                .ToList();
        }

        public List<int> GetOddPlinq(string[] data)
        {
            return data.AsParallel()
                .Where(s => int.Parse(s) % 2 != 0)
                .Select(s => int.Parse(s))
                .OrderByDescending(x => x)
                .ToList();
        }

        public List<int> GetCondition3Plinq(string[] data)
        {
            return data.AsParallel()
                .Where(s => IsCondition3(s))
                .Select(s => int.Parse(s))
                .OrderByDescending(x => x)
                .ToList();
        }

        public List<int> GetCondition4Plinq(string[] data)
        {
            return data.AsParallel()
                .Where(s => IsCondition4(s))
                .Select(s => int.Parse(s))
                .OrderByDescending(x => x)
                .ToList();
        }
    }
}
