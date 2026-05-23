using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace homework10
{
    internal class BullsNCowsFunc
    {
        public static bool fourDigitNumber(int user)
        {
            int temp = user;
            int digits = 0;
            while (temp > 0)
            {
                digits++;
                temp /= 10;
            }

            if (digits < 4 || digits > 4) return false;
            else return true;
        }

        public static int bulls(int computer, int user)
        {
            int counter = 0;
            int cd1 = computer / 1000;
            int cd2 = computer / 100; cd2 %= 10;
            int cd3 = computer % 100; cd3 /= 10;
            int cd4 = computer % 100; cd4 %= 10;

            int ud1 = user / 1000;
            int ud2 = user / 100 % 10;
            int ud3 = user / 10 % 10;
            int ud4 = user % 10;

            if (cd1 == ud1) counter++;
            if (cd2 == ud2) counter++;
            if (cd3 == ud3) counter++;
            if (cd4 == ud4) counter++;

            return counter;
        }

        public static int cows(int computer, int user)
        {
            int counter = 0;

            int cd1 = computer / 1000;
            int cd2 = computer / 100; cd2 %= 10;
            int cd3 = computer % 100; cd3 /= 10;
            int cd4 = computer % 100; cd4 %= 10;

            int ud1 = user / 1000;
            int ud2 = user / 100 % 10;
            int ud3 = user / 10 % 10;
            int ud4 = user % 10;

            int c1_used = 0, c2_used = 0, c3_used = 0, c4_used = 0;

            if (ud1 != cd1)
            {
                if (ud1 == cd2 && c2_used == 0) { counter++; c2_used = 1; }
                else if (ud1 == cd3 && c3_used == 0) { counter++; c3_used = 1; }
                else if (ud1 == cd4 && c4_used == 0) { counter++; c4_used = 1; }
            }

            if (ud2 != cd2)
            {
                if (ud2 == cd1 && c1_used == 0) { counter++; c1_used = 1; }
                else if (ud2 == cd3 && c3_used == 0) { counter++; c3_used = 1; }
                else if (ud2 == cd4 && c4_used == 0) { counter++; c4_used = 1; }
            }

            if (ud3 != cd3)
            {
                if (ud3 == cd1 && c1_used == 0) { counter++; c1_used = 1; }
                else if (ud3 == cd2 && c2_used == 0) { counter++; c2_used = 1; }
                else if (ud3 == cd4 && c4_used == 0) { counter++; c4_used = 1; }
            }

            if (ud4 != cd4)
            {
                if (ud4 == cd1 && c1_used == 0) { counter++; c1_used = 1; }
                else if (ud4 == cd2 && c2_used == 0) { counter++; c2_used = 1; }
                else if (ud4 == cd3 && c3_used == 0) { counter++; c3_used = 1; }
            }

            return counter;
        }
        public static int cowsScore(int computer, int user)
        {
            int cd1 = computer / 1000;
            int cd2 = computer / 100; cd2 %= 10;
            int cd3 = computer % 100; cd3 /= 10;
            int cd4 = computer % 100; cd4 %= 10;

            int ud1 = user / 1000;
            int ud2 = user / 100 % 10;
            int ud3 = user / 10 % 10;
            int ud4 = user % 10;

            int score = 0;
            if (ud1 == cd2 || ud1 == cd3 || ud1 == cd4) score += 5;
            if (ud2 == cd1 || ud2 == cd3 || ud2 == cd4) score += 5;
            if (ud3 == cd1 || ud3 == cd2 || ud3 == cd4) score += 5;
            if (ud4 == cd1 || ud4 == cd2 || ud4 == cd3) score += 5;

            return score;
        }

        public static int bullsScore(int computer, int user)
        {
            int score = 0;

            int cd1 = computer / 1000;
            int cd2 = computer / 100; cd2 %= 10;
            int cd3 = computer % 100; cd3 /= 10;
            int cd4 = computer % 100; cd4 %= 10;

            int ud1 = user / 1000;
            int ud2 = user / 100 % 10;
            int ud3 = user / 10 % 10;
            int ud4 = user % 10;

            if (cd1 == ud1) score += 10;
            if (cd2 == ud2) score += 10;
            if (cd3 == ud3) score += 10;
            if (cd4 == ud4) score += 10;

            return score;
        }
    }
}
