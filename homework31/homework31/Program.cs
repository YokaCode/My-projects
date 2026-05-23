using homework31;
using Spectre.Console;

var game = new Gallows();

AnsiConsole.MarkupLine("[bold green]Welcome to Hangman![/]");

AnsiConsole.WriteLine();

AnsiConsole.MarkupLine("[yellow]Press Enter to start...[/]");
Console.ReadLine();

CryptoWords.Encrypt("words.txt");

while (true)
{
    Console.Clear();

    var choice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[green]Choose what to do:[/]")
            .AddChoices("Start game", "Exit")
    );

    if (choice == "Start game")
    {
        game.GameLoop();

        AnsiConsole.MarkupLine("[yellow]Game ended. Press Enter to return to menu...[/]");
        Console.ReadLine();
    }
    else if (choice == "Exit")
    {
        Console.WriteLine("Stopping...");
        return;
    }
}