using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Catalogue;

public sealed class MassUnits : IUnitProvider
{
    public static readonly Unit Kilogram = new("kilogram", "kg", Quantities.Mass, new LinearConversion(1));
    public static readonly Unit Gram = new("gram", "g", Quantities.Mass, new LinearConversion(0.001));
    public static readonly Unit Pound = new("pound", "lb", Quantities.Mass, new LinearConversion(ExactConstants.KilogramsPerPound));

    public IReadOnlyList<Unit> Units { get; } = [Kilogram, Gram, Pound];
}
