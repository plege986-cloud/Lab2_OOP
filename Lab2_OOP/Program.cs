using System;

namespace Lab2_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n Лабораторна робота №2");
                Console.WriteLine("1. Високосний рік");
                Console.WriteLine("2. Числовий трикутник");
                Console.WriteLine("3. Хто хоче стати мільйонером");
                Console.WriteLine("4. Калькулятор");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть завдання: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Class1.Run();
                        break;
                    case "2":
                        Class2.Run();
                        break;
                    case "3":
                        Class3.Run();
                        break;
                    case "4":
                        Class4.Run();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }
}