using UnitConverter.Core.Catalogue;
using UnitConverter.Core.Conversion;
using UnitConverter.Core.Registry;

namespace UnitConverter.Cli;

public static class Program
{
    public static int Main(string[] args)
    {
        var app = CreateApp(Console.Out, Console.Error);
        return args is ["interactive"]
            ? app.RunInteractive(Console.In, showPrompt: !Console.IsInputRedirected)
            : app.Run(args);
    }

    public static CliApp CreateApp(TextWriter output, TextWriter error)
    {
        var registry = new UnitRegistry(DefaultCatalogue.Providers);
        var service = new ConversionService(registry, new Core.Conversion.UnitConverter());
        return new CliApp(service, registry, output, error);
    }
}
