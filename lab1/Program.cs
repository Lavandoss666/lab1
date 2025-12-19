using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Лабораторная работа 1");
                Console.WriteLine("1. Проверить только одно четное число");
                Console.WriteLine("2. Найти максимальное из трех чисел");
                Console.WriteLine("3. Числа в порядке возрастания");
                Console.WriteLine("4. Бьет ли конь фигуру противника");
                Console.WriteLine("5. Бьет ли ферзь фигуру противника");
                Console.WriteLine("6. Проверить корректность даты");
                Console.WriteLine("7. Получить дату следующего дня");
                Console.WriteLine("8. Распечатать число вместе со словом «рубль» в правильном падеже");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите задание (1-8): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Task1();
                        break;

                    case "2":
                        Task2();
                        break;

                    case "3":
                        Task3();
                        break;

                    case "4":
                        Task4();
                        break;

                    case "5":
                        Task5();
                        break;

                    case "6":
                        Task6();
                        break;

                    case "7":
                        Task7();
                        break;


                    case "8":
                        Task8();
                        break;

                    case "0":
                        Console.WriteLine("Выход из программы");
                        return;

                    default:
                        Console.WriteLine("Неверный номер. Повторите попытку");
                        break;
                }

                Console.WriteLine("\nНажмите для продолжения");
                Console.ReadKey();
            }
        }

        static void Task1()
        {
            Console.WriteLine("Введите три числа:");

            int a = inputCheck("Введите 1-е число: ");
            int b = inputCheck("Введите 2-е число: ");
            int c = inputCheck("Введите 3-е число: ");

            int rez = 0;
            if (a % 2 == 0) rez++;
            if (b % 2 == 0) rez++;
            if (c % 2 == 0) rez++;

            Console.WriteLine(rez == 1 ? "Истина" : "Ложь");
        }
        static int inputCheck(string msg)
        {
            int check;
            while (true)
            {
                Console.Write(msg);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(input, out check))
                    return check;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите число: ");
            }
        }

        static void Task2()
        {

            Console.WriteLine("Введите три целых числа:");

            int num1 = Сheck("Введите 1-е число: ");
            int num2 = Сheck("Введите 2-е число: ");
            int num3 = Сheck("Введите 3-е число: ");

            int max = Math.Max(num1, Math.Max(num2, num3));

            Console.WriteLine($"Максимальное: {max}");
        }
        public static int Сheck(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(input, out int n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите число: ");
            }
        }

        static void Task3()
        {
            Console.WriteLine("Введите три целых числа:");

            int a = Сheck1("Введите 1-е число: ");
            int b = Сheck1("Введите 2-е число: ");
            int c = Сheck1("Введите 3-е число: ");

            if (a > b) (a, b) = (b, a);
            if (b > c) (b, c) = (c, b);
            if (a > b) (a, b) = (b, a);

            Console.WriteLine($"Отсортированные числа в порядке возрастания: {a}, {b}, {c}");
        }
        public static int Сheck1(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(input, out int n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }

        static void Task4()
        {
            Console.WriteLine("Введите координаты 1-8: ");
            int knightX = GetNumber("Введите координату коня X: ");
            int knightY = GetNumber("Введите координату коня Y: ");
            int opponentX = GetNumber("Введите координату фигуры противника X: ");
            int opponentY = GetNumber("Введите координату фигуры противника Y: ");

            int dx = Math.Abs(knightX - opponentX);
            int dy = Math.Abs(knightY - opponentY);

            bool rez = (dx == 2 && dy == 1) || (dx == 1 && dy == 2);

            Console.WriteLine(rez ? "\nКонь бьет фигуру" : "\nКонь не бьет фигуру");
        }
        static int GetNumber(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите координату: ");
                    continue;
                }

                if (int.TryParse(input, out int n))
                {
                    if (n >= 1 && n <= 8)
                        return n;
                    else
                        Console.WriteLine("Ошибка! Введите число от 1 до 8: ");
                }
                else
                {
                    Console.WriteLine("Ошибка! Недопустимые символы.Введите целое число: ");
                }
            }
        }
        static void Task5()
        {
            int queenX = Input("Введите координату ферзя X: ");
            int queenY = Input("Введите координату ферзя Y: ");
            int opponentX = Input("Введите координату фигуры противника X: ");
            int opponentY = Input("Введите координату фигуры противника Y: ");

            int dx = Math.Abs(queenX - opponentX);
            int dy = Math.Abs(queenY - opponentY);

            bool rez = (queenX == opponentX) || (queenY == opponentY) || (dx == dy);

            Console.WriteLine(rez ? "\nФерзь бьет фигуру" : "\nФерзь не бьет фигуру");

        }
        static int Input(string text)
        {
            while (true)
            {
                Console.Write(text);
                string input = Console.ReadLine();

                if (input == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите координату: ");
                    continue;
                }

                if (int.TryParse(input, out int n) && n >= 1 && n <= 8)
                    return n;
                else
                    Console.WriteLine("Ошибка! Введите число от 1 до 8: ");
            }
        }

        static void Task6()
        {
            int day = DateCheck("Введите день: ");
            int month = DateCheck("Введите месяц: ");
            int year = DateCheck("Введите год: ");

            Console.WriteLine($"\nДата: {day:00}.{month:00}.{year:0000}");

            bool check = true;

            if (year < 1 || year > 9999)
            {
                check = false;
            }
            else if (month < 1 || month > 12)
            {
                check = false;
            }
            else
            {
                int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

                if (month == 2)
                {
                    bool leapYear = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
                    if (leapYear && (day < 1 || day > 29))
                        check = false;
                    else if (!leapYear && (day < 1 || day > 28))
                        check = false;
                }
                else if (day < 1 || day > days[month - 1])
                {
                    check = false;
                }
            }
            Console.WriteLine(check ? "Дата корректна" : "Дата некорректна");
        }
        static int DateCheck(string text)
        {
            while (true)
            {
                Console.Write(text);
                string s = Console.ReadLine();

                if (s == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите дату: ");
                    continue;
                }

                if (int.TryParse(s, out int n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }

        static void Task7()
        {
            int day = GetDate("Введите день: ");
            int month = GetDate("Введите месяц: ");
            int year = GetDate("Введите год: ");

            Console.WriteLine($"\nТекущая дата: {day}.{month}.{year}");

            int[] days = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

            bool leapYear = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
            if (leapYear) days[1] = 29;

            day++;

            if (day > days[month - 1])
            {
                day = 1;
                month++;

                if (month > 12)
                {
                    month = 1;
                    year++;
                }
            }

            Console.WriteLine($"Дата cледующего дня: {day}.{month}.{year}");
        }

        static int GetDate(string text)
        {
            while (true)
            {
                Console.Write(text);
                string s = Console.ReadLine();

                if (s == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите дату: ");
                    continue;
                }

                if (int.TryParse(s, out int n))
                    return n;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите целое число: ");
            }
        }

        static void Task8()
        {
            int n = GetNum();

            string r;
            if (n % 100 >= 11 && n % 100 <= 14) r = "рублей";
            else if (n % 10 == 1) r = "рубль";
            else if (n % 10 >= 2 && n % 10 <= 4) r = "рубля";
            else r = "рублей";

            Console.WriteLine($"{n} {r}");
        }
        static int GetNum()
        {
            while (true)
            {
                Console.Write("Число от 1 до 999: ");
                string s = Console.ReadLine();

                if (s == "")
                {
                    Console.WriteLine("Ошибка! Поле не может быть пустым. Введите число: ");
                    continue;
                }

                if (int.TryParse(s, out int x) && x >= 1 && x <= 999)
                    return x;
                else
                    Console.WriteLine("Ошибка! Недопустимые символы. Введите число от 1 до 999: ");
            }

        }
    }
}
