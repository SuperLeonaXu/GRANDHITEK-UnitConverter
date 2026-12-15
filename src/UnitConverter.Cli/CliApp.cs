using System.Globalization;
using UnitConverter.Core.Conversion;
using UnitConverter.Core.Errors;
using UnitConverter.Core.Registry;

namespace UnitConverter.Cli;

public sealed class CliApp(ConversionService service, IUnitRegistry registry, TextWriter output, TextWriter error)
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
            for (int i = 0; i < registry.Quantities.Count; i++)
            {
                if (i > 0)
                    output.WriteLine();

                var quantity = registry.Quantities[i];
                output.WriteLine($"{quantity.Name}:");
                foreach (var unit in registry.GetUnits(quantity))
                    output.WriteLine($"  {unit.Name} ({unit.Symbol})");
            }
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

        ConversionResult result;
        try
        {
            result = service.Convert(value, args[1], args[2]);
        }
        catch (Exception exception) when (exception is UnitConversionException or OverflowException)
        {
            error.WriteLine(exception.Message);
            return 2;
        }

        output.WriteLine(ResultFormatter.Format(result));
        return 0;
    }
}
