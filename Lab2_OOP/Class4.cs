using System;
using System.Data;

namespace Lab2_OOP
{
    internal class Class4
    {
        public static void Run()
        {
            Console.Write("Введіть математичний вираз: ");
            string expression = Console.ReadLine() ?? "";

            try
            {
                DataTable table = new DataTable();
                object result = table.Compute(expression, "");

                Console.WriteLine($"Відповідь: {result}");
            }
            catch
            {
                Console.WriteLine("Некоректний математичний вираз!");
            }
        }
    }
}