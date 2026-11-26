using System;

namespace Lab2_OOP
{
    internal class Class3
    {
        public static void Run()
        {
            string[] questions =
            {
                "Які кольори прапора України?",
                "У якому місті знаходиться ДТЕУ?",
                "Скільки бітів в одному байті?",
                "Яка планета найбільша?",
                "Скільки буде 12 * 12?"
            };

            string[,] answers =
            {
                { "Жовтий і блакитний", "Червоний і зелений",
                  "Чорний і жовтий", "Зелений і фіолетовий" },

                { "Вінниця", "Київ", "Львів", "Одеса" },

                { "4", "16", "8", "32" },

                { "Земля", "Марс", "Венера", "Юпітер" },

                { "144", "124", "132", "156" }
            };

            int[] correctAnswers = { 1, 2, 3, 4, 1 };
            int score = 0;

            for (int i = 0; i < questions.Length; i++)
            {
                Console.WriteLine($"\nCurrent User Score: {score}");
                Console.WriteLine($"Питання {i + 1}: {questions[i]}");

                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine($"{j + 1}. {answers[i, j]}");
                }

                Console.Write("Ваша відповідь: ");

                if (int.TryParse(Console.ReadLine(), out int answer)
                    && answer == correctAnswers[i])
                {
                    score += 100;
                    Console.WriteLine("Correct answer");
                }
                else
                {
                    Console.WriteLine("Wrong Answer");
                    break;
                }
            }

            Console.WriteLine($"Final User Score: {score}");

            if (score == 500)
            {
                Console.WriteLine("Вітаємо! Ви перемогли!");
            }
        }
    }
}