using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace homework31
{
    public class Gallows
    {
        private int attempts = 6;

        public char[] CreateMask(string word)
        {
            char[] masked = new char[word.Length];
            for (int i = 0; i < word.Length; i++)
            {
                masked[i] = '_';
            }

            return masked;
        }

        public char[] RevealLetter(string word, char ch, char[] masked)
        {
            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == ch)
                {
                    masked[i] = ch;
                }
            }

            return masked;
        }

        public void GameLoop()
        {
            attempts = 6;
            GallowsWords word = new GallowsWords();

            string gameWord = word.GetWord("words_encrypted.txt");

            char[] mask = CreateMask(gameWord);

            while (true)
            {
                Console.WriteLine(new string(mask) + "\n");
                Console.WriteLine($"Attempts: {attempts}");

                var stages = new string[]
                {


@"+---+
|   O
|  /|\
|  / \
|
|",


@"+---+
|   O
|  /|\
|  /
|
|",

@"+---+
|   O
|  /|\
|
|
|",

@"+---+
|   O
|  /|
|
|
|",

@"+---+
|   O
|   |
|
|
|",

@"+---+
|   O
|
|
|
|",

@"+---+
|
|
|
|
|",
                };

                var table = new Table();
                table.Border = TableBorder.Rounded;
                table.AddColumn("HANGMAN");

                int index = attempts;

                table.AddRow(stages[index]);

                AnsiConsole.Write(table);

                char ch = Console.ReadLine()[0];

                mask = RevealLetter(gameWord, ch, mask);

                if (!gameWord.Contains(ch))
                    attempts--;

                Console.Clear();

                if (attempts == 0)
                {
                    AnsiConsole.MarkupLine("[bold red]Game Over![/]");
                    break;
                }

                if (!mask.Contains('_'))
                {
                    AnsiConsole.MarkupLine("[bold green]Game Over![/]");
                    break;
                }
            }
        }
    }
}
