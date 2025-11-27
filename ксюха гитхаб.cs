using System;
using System.Diagnostics;

namespace ConsoleApp1
{
    class Program
    {
        static void Main()
        {
            bool ans = true;
            do
            {
                Console.WriteLine("Выберите действие");
                Console.WriteLine("1. Угадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                int f = Chislo();
                switch (f)
                {
                    case 1:
                        {
                            Ugaday();
                            break;
                        }
                    case 2:
                        {
                            Avtor();
                            break;
                        }
                    case 3:
                        {
                            Sort();
                            break;
                        }
                    case 4:
                        {
                            if (Exit() == false)
                                ans = false;
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("ОШИБКА, ВВедите чсисло заново");
                            f = Chislo();
                            break;
                        }

                }
            }
            while (ans == true);
        }

        static int Chislo()
        {
            int number;
            while (!int.TryParse(Console.ReadLine(), out number))
                Console.WriteLine("ОШИБКА");
            return number;
        }

        static double Drobi()
        {
            double number2;
            while (!double.TryParse(Console.ReadLine(), out number2))
                Console.WriteLine("ОШИБКА");
            return number2;
        }


        static double Formula(double a , double b)
        {
            const double PI = Math.PI;
            double c = Math.Sin((Math.Pow(a, 3) + Math.Pow(b, 5)) / (2 * Math.PI)) + Math.Sqrt(Math.Cos(a + b));
            double answer = Math.Round(c);
            return answer;
        }
        static void Kakoychislo(double answer)
        {
            int g = Chislo();
            if (g != answer)
            {
                int counter = 1;
                while (counter < 3)
                {
                    if (g != answer)
                        Console.WriteLine(" НЕВЕРНО осталось попыток {0}", 3 - counter);
                    else
                    {
                        Console.WriteLine("Верно");
                        break;
                    }
                    counter++;
                    g = Chislo();
                }
                if (counter == 3)
                    Console.WriteLine("НЕВЕРНО осталось попыток {0}. Правильный ответ: {1}.", 3 - counter, answer);
            }
            else
                Console.WriteLine("Верно!!!!!!!");
        }
        static void Ugaday()
        {
            Console.WriteLine("Введите числа  a и b");
            double a = Drobi();
            double b = Drobi();
            double answer = Formula(a, b);
            Console.WriteLine("Попробуйтне отгадать ответ на функцию \nУ вас есть 3 попытки");
            Kakoychislo(answer);
            Console.WriteLine("Нажмите любую клавишу для выхода в меню...");
            Console.ReadKey();
            Console.Clear();
        }
        static void Avtor()
        {
            Console.Clear();
            Console.WriteLine("Группа: 6105-090301D \nЛевина Ксения Андреевна");
            Console.WriteLine("Нажмите любую клавишу для выхода в меню");
            Console.ReadKey();
            Console.Clear();
        }
        static bool Exit()
        {
            Console.Clear();
            Console.WriteLine("Выйти да/нет");
            string answer = Console.ReadLine().ToLower();
            while (answer != "да" && answer != "нет")
            {
                Console.WriteLine("Ошибка. ВВедите да или нет");
                answer = Console.ReadLine().ToLower();
            }
            Console.Clear();
            if (answer == "да") return false;
            else return true;

        }
        static int length()
        {
            Console.WriteLine("Введите длину массива:");
            int f = Chislo();
            while (f < 0)
            {
                Console.WriteLine("ОШИБКА, длина массива должна быть больше 0, Введите новое число:");
                f = Chislo();

            }
            return f;
        }
        static int[] RandomArray(int n)
        {
            Random rnd = new Random();
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
                a[i] = rnd.Next(-10, 10);
            return a;
        }
        static int[] Copy(int[] n)
        {
            int[] a = new int[n.Length];
            for (int i = 0; i < n.Length; i++)
                a[i] = n[i];
            return a;
        }

        static int[] ShellSort(int[] array)
        {
            if (array == null || array.Length <= 1)
                return array;
            int n = array.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = array[i];
                    int j;
                    for (j = i; j >= gap && array[j - gap] > temp; j -= gap)
                    {
                        array[j] = array[j - gap];
                    }
                    array[j] = temp;
                }
            }
            return array;
        }
        static int[] GnomeSort(int[] array)
        {
            if (array == null || array.Length <= 1)
                return array;
            int index = 0;
            int n = array.Length;

            while (index < n)
            {
                if (index == 0)
                {
                    index++;
                }
                if (array[index] >= array[index - 1])
                {
                    index++;
                }
                else
                {
                    int temp = array[index];
                    array[index] = array[index - 1];
                    array[index - 1] = temp;
                    index--;
                }
            }
            return array;
        }
        static void Sort()
        {
            int[] array = RandomArray(length());
            PrintArray(array);
            Console.WriteLine("\n");
            Console.WriteLine("Массив отсортирован методом Шелла.");
            var stopWatchShella = Stopwatch.StartNew();
            int[] mass1 = Copy(array);
            mass1 = ShellSort(mass1);
            stopWatchShella.Stop();
            double n1 = stopWatchShella.Elapsed.TotalMilliseconds;
            PrintArray(mass1);
            Console.WriteLine("\nВремя сортировки массива методом Шелла равно:{0}", n1);
            Console.WriteLine("Массив отсортированный методом Гномья");
            var stopWatchGnomia = Stopwatch.StartNew();
            int[] mass2 = Copy(array);
            mass2 = GnomeSort(mass2);
            stopWatchGnomia.Stop();
            double n2 = stopWatchGnomia.Elapsed.TotalMilliseconds;
            PrintArray(mass2);
            Console.WriteLine("\nВремя сортировки массива методом Шелла равно:{0}", n2);
            if (n2 < n1)
                Console.WriteLine("Гномья сортировка выполнилась быстрее Шелла на:{0}", n1 - n2);
            else
                Console.WriteLine("Шелли сортировка выполнилась быстрее Гномья на:{0}", n2 - n1);
        }
        static void PrintArray(int[] array)
        {
            if (array.Length < 10)
            {
                Console.WriteLine("Ваш массив:");
                foreach (int i in array)
                    Console.WriteLine("{0}", i);
            }
            else
                Console.WriteLine("Нельзя вывести массив, так как его размер больше 10");
        }
    }
}
