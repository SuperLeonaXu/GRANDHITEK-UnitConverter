using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Catalogue;

public sealed class TemperatureUnits : IUnitProvider
{
    public static readonly Unit Kelvin = new("kelvin", "K", Quantities.Temperature, new LinearConversion(1));
    public static readonly Unit Celsius = new("degree Celsius", "°C", Quantities.Temperature,
        new AffineConversion(1, ExactConstants.KelvinOffsetCelsius));
    public static readonly Unit Fahrenheit = new("degree Fahrenheit", "°F", Quantities.Temperature,
        new AffineConversion(ExactConstants.KelvinsPerDegreeFahrenheit, ExactConstants.KelvinOffsetFahrenheit));

    public IReadOnlyList<Unit> Units { get; } = [Kelvin, Celsius, Fahrenheit];
}
