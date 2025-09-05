using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace Задание_на_05._09
//{         
//    class Program                     // 1.1 
//    {
//        static void Main()
//        {
//            Console.WriteLine(GetInitials("Иван Иванов"));  // Выведет: И.И
//            Console.WriteLine(GetInitials("Петр Петрович Петров"));  // Выведет: П.П
//        }

//        static string GetInitials(string fullName)
//        {
//            if (string.IsNullOrWhiteSpace(fullName))  // проверяет на пустую строку
//                return string.Empty;

//            // Разделяет строку по пробелам
//            string[] parts = fullName.Trim().Split(' ');   // split делит строку trim убирает пробелы в налаче

//            // Берем первые буквы первых двух слов
//            string initials = "";
//            for (int i = 0; i < parts.Length && i < 2; i++)
//            {
//                initials += char.ToUpper(parts[i][0]) + ".";    //toupper делает заглавной буквы
//            }
//            return initials;  
//        }   
//    }
//}




//class Program                 //1.2
//{
//    static void Main()
//    {
//        int number = 3;  // созданная переменная 3
//        int result = Cube(number);
//        Console.WriteLine($"Куб числа {number} = {result}"); // как будет выводится ответ
//    }

//    static int Cube(int n)
//    {
//        return n * n * n; // вызывает куб 3 и умножает и выводится результат
//    }
//}


//class Program                     //1.3 
//{
//    static void Main()
//    {
//        int x = 7; // переменная
//        int y = 3;
//        int min = GetMin(x, y);
//        Console.WriteLine($"Меньшее из {x} и {y} = {min}"); // ответ в консоли 
//    }

//    static int GetMin(int a, int b)  // проверяет меньше ли а или б
//    {
//        if (a < b)
//            return a;
//        else
//            return b;
//    }
//}

//class Program                       //2.1
//{
//    static void Main()
//    {
//        int number = 12345;
//        int digits = CountDigits(number);
//        Console.WriteLine($"Количество цифр в числе {number} = {digits}");
//    }

//    static int CountDigits(int n)
//    {
//        if (n < 0)    //  Превращает отрицательное число  в положительное 
//            n = -n;

//        int count = 0; //хранит числа

//        do
//        {
//            count++;
//            n /= 10;
//        } while (n > 0); //  1 делится на 10  пока n не будет  больше  0 

//        return count;
//    }
//}

//class Program
//{
//    static void Main()              //2.2 
//    {
//        int number = 10;
//        int result = SumOfEven(number);
//        Console.WriteLine($"Сумма чётных чисел от 1 до {number} = {result}");
//    }

//    static int SumOfEven(int n)
//    {
//        int sum = 0;

//        for (int i = 2; i <= n; i += 2)  // 0+2=2 прибавляется +2
//        {
//            sum += i;
//        }

//        return sum;
//    }
//}

//class Program                           //2.3 
//{
//    static void Main()
//    {
//        string word = "Привет";
//        char last = GetLastChar(word); 
//        Console.WriteLine($"Последний символ: {last}");
//    }

//    static char GetLastChar(string text)
//    {
//        return text[text.Length - 1]; // Длина строки и индекс последнего символа
//    }
//}



//class Program                   //3.1   
//{
//    static void Main()
//    {
//        int n = 7;
//        int fib = Fibonacci(n);
//        Console.WriteLine($"{n}-й элемент Фибоначчи = {fib}");
//    }

//    static int Fibonacci(int n)
//    {
//        if (n <= 0)
//            return 0;
//        else if (n == 1)
//            return 1;

//        int a = 0;
//        int b = 1;

//        for (int i = 2; i <= n; i++)
//        {
//            int temp = a + b;
//            a = b;
//            b = temp;
//        }

//        return b;
//    }
//}






class Program                   // domachka
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Мини-библиотека функций ===");
            Console.WriteLine("1. Перевод Цельсий → Фаренгейт");
            Console.WriteLine("2. Среднее арифметическое массива");
            Console.WriteLine("3. Количество гласных в строке");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт меню: ");

            string choice = Console.ReadLine();

            switch (choice) //выбор разделов 
            {
                case "1":
                    ConvertTemperature();
                    break;
                case "2":
                    CalculateAverage();
                    break;
                case "3":
                    CountVowels();
                    break;
                case "0":
                    return; 
                default:
                    Console.WriteLine("Неверный выбор, попробуйте снова.");
                    break;
            }

            Console.WriteLine("\nНажмите любую клавишу, чтобы вернуться в меню...");
            Console.ReadKey();
        }
    }

    //Перевод температуры
    static void ConvertTemperature()   
    {
        Console.Write("Введите температуру в °C: "); 
        double celsius = double.Parse(Console.ReadLine());
        double fahrenheit = celsius * 9 / 5 + 32;
        Console.WriteLine($"Температура в °F: {fahrenheit:F2}");
    }

    //Среднее арифметическое
    static void CalculateAverage()   
    {
        Console.Write("Введите числа через пробел: ");
        double[] numbers = Console.ReadLine()
                                  .Split(' ')
                                  .Select(double.Parse)
                                  .ToArray();

        double average = numbers.Average();
        Console.WriteLine($"Среднее арифметическое: {average:F2}");
    }

    //Подсчет гласных
    static void CountVowels()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine().ToLower();

        char[] vowels = { 'а', 'е', 'ё', 'и', 'о', 'у', 'ы', 'э', 'ю', 'я' };
        int count = input.Count(c => vowels.Contains(c));

        Console.WriteLine($"Количество гласных: {count}");
    }
}
