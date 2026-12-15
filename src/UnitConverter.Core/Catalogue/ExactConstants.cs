namespace UnitConverter.Core.Catalogue;

internal static class ExactConstants
{
    public const double MetresPerInch = 0.0254;
    public const double MetresPerFoot = 12 * MetresPerInch;
    public const double KilogramsPerPound = 0.45359237;
    public const double KelvinOffsetCelsius = 273.15;
    public const double KelvinsPerDegreeFahrenheit = 5.0 / 9.0;
    public const double KelvinOffsetFahrenheit = KelvinOffsetCelsius - 32 * KelvinsPerDegreeFahrenheit;
}
