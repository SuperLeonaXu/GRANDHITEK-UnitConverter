namespace UnitConverter.Core.Domain;

public readonly record struct Dimension(
    int LengthExponent = 0,
    int MassExponent = 0,
    int TimeExponent = 0,
    int CurrentExponent = 0,
    int TemperatureExponent = 0,
    int AmountExponent = 0,
    int LuminousIntensityExponent = 0)
{
    public static readonly Dimension Length = new(LengthExponent: 1);
    public static readonly Dimension Mass = new(MassExponent: 1);
    public static readonly Dimension Temperature = new(TemperatureExponent: 1);
}
