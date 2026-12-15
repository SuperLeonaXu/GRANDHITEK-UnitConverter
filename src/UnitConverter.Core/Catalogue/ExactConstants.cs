namespace UnitConverter.Core.Catalogue;

internal static class ExactConstants
{
    public const double MetresPerInch = 0.0254;
    public const double MetresPerFoot = 12 * MetresPerInch;
    public const double KilogramsPerPound = 0.45359237;
    public const double KelvinOffsetCelsius = 273.15;
    public const double KelvinsPerDegreeFahrenheit = 5.0 / 9.0;
    public const double KelvinOffsetFahrenheit = KelvinOffsetCelsius - 32 * KelvinsPerDegreeFahrenheit;
    public const double StandardGravity = 9.80665;
    public const double NewtonsPerPoundForce = StandardGravity * KilogramsPerPound;
    public const double PascalsPerBar = 100000;
    public const double PascalsPerMillibar = PascalsPerBar / 1000;
    public const double PascalsPerAtmosphere = 101325;
    public const double PascalsPerTorr = PascalsPerAtmosphere / 760;
    public const double PascalsPerPsi = NewtonsPerPoundForce / (MetresPerInch * MetresPerInch);
}
