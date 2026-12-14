using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Catalogue;

public sealed class LengthUnits : IUnitProvider
{
    public static readonly Unit Metre = new("metre", "m", Quantities.Length, new LinearConversion(1));
    public static readonly Unit Centimetre = new("centimetre", "cm", Quantities.Length, new LinearConversion(0.01));
    public static readonly Unit Millimetre = new("millimetre", "mm", Quantities.Length, new LinearConversion(0.001));
    public static readonly Unit Inch = new("inch", "in", Quantities.Length, new LinearConversion(ExactConstants.MetresPerInch));
    public static readonly Unit Foot = new("foot", "ft", Quantities.Length, new LinearConversion(ExactConstants.MetresPerFoot));

    public IReadOnlyList<Unit> Units { get; } = [Metre, Centimetre, Millimetre, Inch, Foot];
}
