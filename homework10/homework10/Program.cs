using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace homework10
{
    internal class Program
    {
        public static Random rand = new Random();
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int computer = rand.Next(1000, 10000);
            int user;
            int mainScore = 0;
            int roundScore = 0;
            int attempts = 0;
            int userChoice;

            do
            {
                Console.Write("\nВведіть число: ");
                user = int.Parse(Console.ReadLine());
                bool isFour = BullsNCowsFunc.fourDigitNumber(user);
                Console.WriteLine();
                if (isFour == false)
                {
                    Console.WriteLine("\nПриймається тільки чотиризначне число\n");
                    continue;
                }
                int bullsCount = BullsNCowsFunc.bulls(computer, user);
                Console.WriteLine($"Бики: {bullsCount}");
                int bullsScore = BullsNCowsFunc.bullsScore(computer, user);

                int cowsCount = BullsNCowsFunc.cows(computer, user);
                Console.WriteLine($"Корови: {cowsCount}\n");
                int cowsScore = BullsNCowsFunc.cowsScore(computer, user);
                roundScore = cowsScore + bullsScore;

                if (mainScore < 0) mainScore = 0;
                if (roundScore == 0) { mainScore -= 20; Console.WriteLine($"Нажаль ви не відгадали жодної цифри... -20 балів"); }
                else
                {
                    mainScore += roundScore;
                    Console.WriteLine($"+{roundScore} балів. Так тримати!\n");
                }
                if (bullsCount == 4)
                {
                    computer = rand.Next(1000, 10000);

                    Console.WriteLine($"Всього балів: {mainScore}");
                    Console.WriteLine($"Кількість спроб: {attempts}\n");

                    Console.WriteLine("Хочете продовжити?");
                    Console.WriteLine("1. Так");
                    Console.WriteLine("2. Ні");
                    Console.Write("Ваш вибір: ");
                    userChoice = int.Parse(Console.ReadLine());
                    switch (userChoice)
                    {
                        case 1:
                            computer = rand.Next(1000, 10000);
                            attempts = 0;
                            break;

                        case 2:
                            Console.WriteLine("Вихід...");
                            return;
                    }
                }
            } while (true);
        }
    }
}
