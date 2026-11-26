using System;

namespace Lab2_OOP
{
    internal class Class2
    {
        public static void Run()
        {
            Console.Write("Введіть висоту трикутника: ");

            if (!int.TryParse(Console.ReadLine(), out int height)
                || height <= 0)
            {
                Console.WriteLine("Некоректна висота!");
                return;
            }

            for (int i = 1; i <= height; i++)
            {
                Console.Write(new string(' ', height - i));

                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i + " ");
                }

                Console.WriteLine();
            }
        }
    }
}