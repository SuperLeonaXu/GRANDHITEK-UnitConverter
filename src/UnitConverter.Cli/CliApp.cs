using System.Globalization;
using UnitConverter.Core.Conversion;
using UnitConverter.Core.Domain;
using UnitConverter.Core.Errors;

namespace UnitConverter.Cli;

public sealed class CliApp(ConversionService service, IEnumerable<Unit> units, TextWriter output, TextWriter error)
{
    private const string Usage = "Usage: unitconverter <value> <from> <to>";

    public int RunInteractive(TextReader input, bool showPrompt = false)
    {
        output.WriteLine("Welcome to Unit Converter! Enter <value> <from> <to>, list, or help.");
        output.WriteLine("To finish, type exit or quit, or send EOF.");

        while (true)
        {
            if (showPrompt)
                output.Write("> ");

            if (input.ReadLine() is not string line)
                return 0;

            var args = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (args is ["exit" or "quit"])
                return 0;

            Run(args);
        }
    }

    public int Run(string[] args)
    {
        if (args is ["help"])
        {
            output.WriteLine(Usage);
            output.WriteLine("Commands: list (show units), help (show usage), interactive (start a session).");
            output.WriteLine("In a session, type exit or quit to finish.");
            return 0;
        }

        if (args is ["list"])
        {
            foreach (var unit in units)
                output.WriteLine($"{unit.Name} ({unit.Symbol})");
            return 0;
        }

        if (args.Length != 3)
        {
            error.WriteLine(Usage);
            return 1;
        }

        if (!double.TryParse(args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
            || !double.IsFinite(value))
        {
            error.WriteLine($"Expected a finite number, got '{args[0]}'.");
            return 1;
        }

        try
        {
            var result = service.Convert(value, args[1], args[2]);
            output.WriteLine(ResultFormatter.Format(result));
            return 0;
        }
        catch (UnitConversionException exception)
        {
            error.WriteLine(exception.Message);
            return 2;
        }
    }
}
