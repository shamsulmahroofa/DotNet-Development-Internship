
using System;
using System.Runtime.InteropServices;
using Spectre.Console;

namespace DotNetEnvironmentExplorer;

internal class Program
{
    private static void Main()
    {
        Console.Title = ".NET Environment Explorer";

        AnsiConsole.Clear();

        AnsiConsole.Write(
            new FigletText(".NET Explorer")
                .Centered()
                .Color(Color.Cyan1));

        AnsiConsole.Write(
            new Rule("[yellow]Environment Information[/]")
                .RuleStyle("grey"));

        var table = new Table()
            .Border(TableBorder.Rounded)
            .BorderColor(Color.Cyan1)
            .AddColumn("[bold yellow]Category[/]")
            .AddColumn("[bold yellow]Property[/]")
            .AddColumn("[bold yellow]Value[/]");

        // .NET Information
        AddRow(table, "Runtime", "Framework",
            RuntimeInformation.FrameworkDescription);

        AddRow(table, "Runtime", "Version",
            Environment.Version.ToString());

        AddRow(table, "Runtime", "Operating System",
            RuntimeInformation.OSDescription);

        // System Architecture
        AddRow(table, "Architecture", "OS Architecture",
            RuntimeInformation.OSArchitecture.ToString());

        AddRow(table, "Architecture", "Process Architecture",
            RuntimeInformation.ProcessArchitecture.ToString());

        AddRow(table, "Architecture", "64-bit OS",
            Environment.Is64BitOperatingSystem.ToString());

        AddRow(table, "Architecture", "64-bit Process",
            Environment.Is64BitProcess.ToString());

        // Application Information
        AddRow(table, "Application", "Machine Name",
            Environment.MachineName);

        AddRow(table, "Application", "User Name",
            Environment.UserName);

        AddRow(table, "Application", "Base Directory",
            AppContext.BaseDirectory);

        AddRow(table, "Application", "Working Directory",
            Environment.CurrentDirectory);

        // Environment Variables
        AddRow(table, "Environment", "DOTNET_ROOT",
            GetEnvironmentVariable("DOTNET_ROOT"));

        AddRow(table, "Environment", "DOTNET_VERSION",
            GetEnvironmentVariable("DOTNET_VERSION"));

        AddRow(table, "Environment", "ASPNETCORE_ENVIRONMENT",
            GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT"));

        AnsiConsole.Write(table);

        AnsiConsole.WriteLine();

        AnsiConsole.MarkupLine(
            "[bold green]Environment inspection completed successfully![/]");

        AnsiConsole.MarkupLine(
            "[grey]Powered by Spectre.Console NuGet package.[/]");

        AnsiConsole.MarkupLine(
            "[yellow]Press any key to exit...[/]");

        Console.ReadKey(true);
    }

    private static void AddRow(
        Table table,
        string category,
        string property,
        string value)
    {
        table.AddRow(
            Markup.Escape(category),
            Markup.Escape(property),
            Markup.Escape(value));
    }

    private static string GetEnvironmentVariable(string name)
    {
        return Environment.GetEnvironmentVariable(name)
            ?? "Not configured";
    }
}
