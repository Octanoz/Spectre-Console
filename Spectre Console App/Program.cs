using Spectre.Console;

//Initial setup
AnsiConsole.MarkupLine("[red bold]Hello World[/]");
AnsiConsole.MarkupLine("[lightgreen]Hello World[/]");
AnsiConsole.MarkupLine("[lightgreen slowblink]Hello World[/]");

AnsiConsole.MarkupLine("[red on white bold]This is the inline markup[/]");

Style danger = new(
    foreground: Color.Red,
    background: Color.White,
    decoration: Decoration.Bold | Decoration.Italic);

AnsiConsole.Write(new Markup("Danger Text from Style\n", danger));

int age = AnsiConsole.Prompt(
    new TextPrompt<int>("What is your age?")
    .Validate((x) => x switch
    {
        < 5 => ValidationResult.Error("You can't type yet"),
        > 120 => ValidationResult.Error("You are impossibly old"),
        _ => ValidationResult.Success()
    }));

string happyText = AnsiConsole.Prompt(
    new TextPrompt<string>("Are you happy?")
    .AddChoice("yes")
    .AddChoice("no")
    .DefaultValue("yes")
    );

AnsiConsole.MarkupLine($"Happy: {happyText}\nAge: {age}");

Console.ReadLine();
AnsiConsole.Clear();
