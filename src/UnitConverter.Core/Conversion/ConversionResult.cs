using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Conversion;

public sealed record ConversionResult(double Value, Unit From, double ConvertedValue, Unit To);
