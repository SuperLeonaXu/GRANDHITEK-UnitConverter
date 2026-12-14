using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Catalogue;

public sealed class LengthUnits : IUnitProvider
{
    public static readonly Unit Metre = new("metre", "m", Quantities.Length, new LinearConversion(1));
    public static readonly Unit Foot = new("foot", "ft", Quantities.Length, new LinearConversion(ExactConstants.MetresPerFoot));

    public IReadOnlyList<Unit> Units { get; } = [Metre, Foot];
}
