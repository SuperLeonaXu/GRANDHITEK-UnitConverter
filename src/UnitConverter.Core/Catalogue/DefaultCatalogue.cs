namespace UnitConverter.Core.Catalogue;

public static class DefaultCatalogue
{
    public static IReadOnlyList<IUnitProvider> Providers { get; } =
        [new LengthUnits(), new MassUnits(), new TemperatureUnits(), new PressureUnits()];
}
