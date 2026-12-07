using System.CommandLine;
using Artokai.AOC.CliTool.Handlers;
using Artokai.AOC.CliTool.Utils;
using Microsoft.Extensions.Configuration;

namespace Artokai.AOC.CliTool;

public class Program
{
    public static async Task<int> Main(string[] args)
    {
        var configuration = LoadConfiguration();
        var rootCommand = BuildCommands(configuration);
        return await rootCommand.Parse(args).InvokeAsync();
    }

    private static Command BuildCommands(IConfiguration configuration)
    {
        var yearOption = new Option<int>("--year", "-y")
        {
            Description = "The year of the Advent of Code event",
            DefaultValueFactory = _ => DateTime.Now.Year
        };

        var optionalYearOption = new Option<int?>("--year", "-y")
        {
            Description = "The year of the Advent of Code event"
        };

        var dayOption = new Option<int>("--day", "-d")
        {
            Description = "The day of the Advent of Code event",
            DefaultValueFactory = _ => DateTime.Now.Day
        };

        // Init
        var initHandler = new InitHandler(configuration);
        var initCommand = new Command(
            name: "init",
            description: "Initialize a new Advent of Code solution"
        );
        initCommand.Options.Add(yearOption);
        initCommand.Options.Add(dayOption);
        initCommand.SetAction(result => ExecuteAsync(() => initHandler.InvokeAsync(result.GetValue(yearOption), result.GetValue(dayOption))));

        // Setup
        var setupHandler = new SetupHandler();
        var setupCommand = new Command(
            name: "setup",
            description: "Initialize local development environment"
        );
        setupCommand.SetAction(_ => ExecuteAsync(setupHandler.InvokeAsync));

        // Fetch
        var fetchHandler = new FetchHandler(configuration);
        var fetchCommand = new Command(
            name: "fetch",
            description: "(Re)fetch input data from adventofcode.com"
        );
        fetchCommand.Options.Add(yearOption);
        fetchCommand.Options.Add(dayOption);
        fetchCommand.SetAction(result => ExecuteAsync(() => fetchHandler.InvokeAsync(result.GetValue(yearOption), result.GetValue(dayOption))));

        // Solve
        var solveHandler = new SolveHandler(configuration);
        var solveCommand = new Command(
            name: "solve",
            description: "Solve the Advent of Code puzzle"
        );
        solveCommand.Options.Add(yearOption);
        solveCommand.Options.Add(dayOption);
        solveCommand.SetAction(result => ExecuteAsync(() => solveHandler.InvokeAsync(result.GetValue(yearOption), result.GetValue(dayOption))));

        // UpdateDocs
        var updateDocsHandler = new UpdateDocsHandler(configuration);
        var updateDocsCommand = new Command(
            name: "updatedocs",
            description: "Update README files"
        );
        updateDocsCommand.Options.Add(optionalYearOption);
        updateDocsCommand.SetAction(result => ExecuteAsync(() =>
        {
            updateDocsHandler.Invoke(result.GetValue(optionalYearOption));
            return Task.CompletedTask;
        }));

        // Clean
        var cleanHandler = new CleanHandler();
        var cleanCommand = new Command(
            name: "clean",
            description: "Clean dangling obj and bin directories"
        );
        cleanCommand.SetAction(_ => ExecuteAsync(() =>
        {
            cleanHandler.Invoke();
            return Task.CompletedTask;
        }));

        // Root
        var rootCommand = new RootCommand("Advent of Code CLI Tool");
        rootCommand.Subcommands.Add(initCommand);
        rootCommand.Subcommands.Add(setupCommand);
        rootCommand.Subcommands.Add(fetchCommand);
        rootCommand.Subcommands.Add(solveCommand);
        rootCommand.Subcommands.Add(updateDocsCommand);
        rootCommand.Subcommands.Add(cleanCommand);

        return rootCommand;
    }

    private static async Task<int> ExecuteAsync(Func<Task> action)
    {
        try
        {
            await action();
            return 0;
        }
        catch (CliToolException ex)
        {
            if (!Console.IsOutputRedirected) { Console.ForegroundColor = ConsoleColor.Red; }
            Console.Error.WriteLine($"Error: {ex.Message}");
            if (!string.IsNullOrEmpty(ex.Description))
            {
                Console.Error.WriteLine(ex.Description);
            }
            if (!Console.IsOutputRedirected) { Console.ResetColor(); }
            return ex.ReturnValue;
        }
    }

    public static IConfiguration LoadConfiguration()
    {
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Development";
        var builder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environment}.json", optional: true);
        if (environment.Equals("Development", StringComparison.OrdinalIgnoreCase))
        {
            builder.AddUserSecrets<Program>(optional: true);
        }
        builder.AddEnvironmentVariables();
        return builder.Build();
    }
}
