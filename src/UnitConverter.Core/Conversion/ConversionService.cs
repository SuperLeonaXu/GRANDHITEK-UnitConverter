using UnitConverter.Core.Registry;

namespace UnitConverter.Core.Conversion;

public sealed class ConversionService(IUnitRegistry registry, IUnitConverter converter)
{
    public ConversionResult Convert(double value, string fromSymbol, string toSymbol)
    {
        var from = registry.GetBySymbol(fromSymbol);
        var to = registry.GetBySymbol(toSymbol);
        return new ConversionResult(value, from, converter.Convert(value, from, to), to);
    }
}
