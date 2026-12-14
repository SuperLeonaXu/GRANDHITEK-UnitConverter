using UnitConverter.Core.Conversion;

namespace UnitConverter.Cli;

internal static class ResultFormatter
{
    public static string Format(ConversionResult result) =>
        FormattableString.Invariant($"{result.Value:G6} {result.From.Symbol} = {result.ConvertedValue:G6} {result.To.Symbol}");
}
