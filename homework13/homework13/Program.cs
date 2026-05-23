namespace homework13
{
    internal class Program
    {
        public static Random rand = new Random();
        public static Random chance = new Random();
        static void Main(string[] args)
        {
            int[,] arr =
            {
                { 0, 0, 0, 0 },
                { 0, 0, 0, 0 },
                { 0, 0, 0 ,0 },
                { 0, 0, 0 ,0 }
            };

            int score = 0;

            ReplaceZerosWithTwos(arr);

            while (IfCanBeMoved(arr) != false)
            {
                Console.WriteLine("To move use: UpArrow, BottomArrow, LeftArrow, RightArrow. To quit: esc");
                Console.WriteLine("Score: " + score);
                Show(arr);
                IfCanBeMoved(arr);
                ConsoleKey action = Console.ReadKey(true).Key;
                if (action == ConsoleKey.UpArrow) { MoveUp(ref score, arr); ReplaceRandomZero(arr); }
                if (action == ConsoleKey.DownArrow) { MoveDown(ref score, arr); ReplaceRandomZero(arr); }
                if (action == ConsoleKey.LeftArrow) { MoveLeft(ref score, arr); ReplaceRandomZero(arr); }
                if (action == ConsoleKey.RightArrow) { MoveRight(ref score, arr); ReplaceRandomZero(arr); }
                else if (action == ConsoleKey.Escape) { break; }
                Console.Clear();
            }
            Console.WriteLine("Game Over");
            Console.WriteLine($"Your score: {score}");
        }

        public static void Show(int[,] arr)
        {
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write($"{arr[i, j], 3:d} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public static char[,] CharField(char[,] carr)
        {
            for (int i = 0; i < carr.GetLength(0); i++)
            {
                for (int j = 0; j < carr.GetLength(1); j++)
                {
                    if (carr[i, j] == '0') carr[i, j] = ' ';
                    Console.Write($"{carr[i, j],3:d}");
                }
                Console.WriteLine();
            }
            return carr;
        }

        public static int ZeroCount(int[,] arr)
        {
            int counter = 0;
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] == 0)
                        counter++;
                }
            }
            return counter;
        }

        public static void ReplaceZerosWithTwos(int[,] arr)
        {
            int counter = 0;
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] == 0)
                    {
                        counter++;
                    }
                }
            }

            int placedCount = 0;
            int randomZero = rand.Next(counter);
            int currentZero = 0;
            while (placedCount < 2)
            {
                for (int i = 0; i < arr.GetLength(0); i++)
                {
                    for (int j = 0; j < arr.GetLength(1); j++)
                    {
                        if (arr[i, j] == 0)
                        {
                            if (currentZero == randomZero)
                            {
                                arr[i, j] = 2;
                                placedCount++;
                                break;
                            }
                            currentZero++;
                        }
                    }
                    if (placedCount > 0 && currentZero == randomZero) break;
                }
            }
        }

        public static void ReplaceRandomZero(int[,] arr)
        {
            int counter = 0;
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] == 0)
                        counter++;
                }
            }

            if (counter == 0) return;

            int randomZero = rand.Next(counter);
            int currentZero = 0;

            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] == 0)
                    {
                        if (currentZero == randomZero)
                        {
                            arr[i, j] = (chance.Next(100) < 90) ? 2 : 4;
                            return;
                        }
                        currentZero++;
                    }
                }
            }
        }

        public static void MoveLeft(ref int score, int[,] arr)
        {
            for (int r = 0; r < arr.GetLength(0); r++)
            {
                for (int c = 1; c < arr.GetLength(1); c++)
                {
                    if (arr[r, c] == 0) { continue; }
                    for (int j = c; j > 0; j--)
                    {
                        if (arr[r, j - 1] == 0)
                        {
                            int temp = arr[r, j];
                            arr[r, j] = arr[r, j - 1];
                            arr[r, j - 1] = temp;
                            continue;
                        }
                        if (arr[r, j - 1] == arr[r, j])
                        {
                            arr[r, j - 1] += arr[r, j];
                            score += arr[r, j - 1] + arr[r, j];
                            arr[r, j] = 0;
                            continue;
                        }
                        break;
                    }
                }
            }
        }

        public static void MoveRight(ref int score, int[,] arr)
        {
            for (int r = 0; r < arr.GetLength(0); r++)
            {
                for (int c = arr.GetLength(1) - 2; c >= 0; c--)
                {
                    if (arr[r, c] == 0) { continue; }
                    for (int j = c; j < arr.GetLength(1) - 1; j++)
                    {
                        if (arr[r, j + 1] == 0)
                        {
                            int temp = arr[r, j];
                            arr[r, j] = arr[r, j + 1];
                            arr[r, j + 1] = temp;
                            continue;
                        }
                        if (arr[r, j + 1] == arr[r, j])
                        {
                            arr[r, j + 1] += arr[r, j];
                            score += arr[r, j + 1] + arr[r, j];
                            arr[r, j] = 0;
                            continue;
                        }
                        break;
                    }
                }
            }
        }

        public static void MoveUp(ref int score, int[,] arr)
        {
            for (int k = 0; k < arr.GetLength(1); k++)
            {
                for (int r = 1; r < arr.GetLength(0); r++)
                 {
                    if (arr[r, k] == 0) { continue; }
                    for (int c = r; c > 0; c--)
                    {
                        if (arr[c - 1, k] == 0)
                        {
                            int temp = arr[c, k];
                            arr[c, k] = arr[c - 1, k];
                            arr[c - 1, k] = temp;
                            continue;
                        }
                        if (arr[c - 1, k] == arr[c, k])
                        {
                            arr[c - 1, k] += arr[c, k];
                            score += arr[c - 1, k] + arr[c, k];
                            arr[c, k] = 0;
                            continue;
                        }
                        break;
                    }
                }
            }
        }

        public static void MoveDown(ref int score, int[,] arr)
        {
            for (int k = 0; k < arr.GetLength(1); k++)
            {
                for (int r = arr.GetLength(0) - 2; r >= 0; r--)
                 {
                    if (arr[r, k] == 0) { continue; }
                    for (int c = r; c < arr.GetLength(0) - 1; c++)
                    {
                        if (arr[c + 1, k] == 0)
                        {
                            int temp = arr[c, k];
                            arr[c, k] = arr[c + 1, k];
                            arr[c + 1, k] = temp;
                            continue;
                        }
                        if (arr[c + 1, k] == arr[c, k])
                        {
                            arr[c + 1, k] += arr[c, k];
                            score += arr[c + 1, k] + arr[c, k];
                            arr[c, k] = 0;
                            continue;
                        }
                        break;
                    }
                }
            }
        }

        public static bool IfCanBeMoved(int[,] arr)
        {
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    if (arr[i, j] == 0) return true;
                    if (i + 1 < arr.GetLength(0) && arr[i + 1, j] == arr[i, j]) return true;
                    if (j + 1 < arr.GetLength(1) && arr[i, j + 1] == arr[i, j]) return true;
                }
            }
            return false;
        }
    }
}
