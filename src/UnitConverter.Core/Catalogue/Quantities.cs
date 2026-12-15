using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Catalogue;

public static class Quantities
{
    public static readonly Quantity Length = new("Length", "l", Dimension.Length);
    public static readonly Quantity Mass = new("Mass", "m", Dimension.Mass);
    public static readonly Quantity Temperature = new("Temperature", "T", Dimension.Temperature);
}
