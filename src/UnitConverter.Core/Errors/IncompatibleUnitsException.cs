using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Errors;

public sealed class IncompatibleUnitsException(Unit from, Unit to)
    : UnitConversionException($"Cannot convert {from.Name} ({from.Symbol}, {from.Quantity.Name}) " +
                              $"to {to.Name} ({to.Symbol}, {to.Quantity.Name}).");
