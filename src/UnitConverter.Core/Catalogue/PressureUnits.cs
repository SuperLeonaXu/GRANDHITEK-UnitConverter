using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Catalogue;

public sealed class PressureUnits : IUnitProvider
{
    public static readonly Unit Pascal = new("pascal", "Pa", Quantities.Pressure, new LinearConversion(1));
    public static readonly Unit Bar = new("bar", "bar", Quantities.Pressure,
        new LinearConversion(ExactConstants.PascalsPerBar));
    public static readonly Unit Millibar = new("millibar", "mbar", Quantities.Pressure,
        new LinearConversion(ExactConstants.PascalsPerMillibar));
    public static readonly Unit Atmosphere = new("standard atmosphere", "atm", Quantities.Pressure,
        new LinearConversion(ExactConstants.PascalsPerAtmosphere));
    public static readonly Unit Torr = new("torr", "Torr", Quantities.Pressure,
        new LinearConversion(ExactConstants.PascalsPerTorr));
    public static readonly Unit Psi = new("pound-force per square inch", "psi", Quantities.Pressure,
        new LinearConversion(ExactConstants.PascalsPerPsi));

    public IReadOnlyList<Unit> Units { get; } = [Pascal, Bar, Millibar, Atmosphere, Torr, Psi];
}
