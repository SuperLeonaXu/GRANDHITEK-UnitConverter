namespace UnitConverter.Core.Errors;

public sealed class UnknownUnitException(string symbol)
    : UnitConversionException($"Unknown unit '{symbol}'.");
