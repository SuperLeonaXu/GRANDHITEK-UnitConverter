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
    public static readonly Dimension Time = new(TimeExponent: 1);
    public static readonly Dimension Temperature = new(TemperatureExponent: 1);

    public Dimension Multiply(Dimension other) => new(
        LengthExponent + other.LengthExponent,
        MassExponent + other.MassExponent,
        TimeExponent + other.TimeExponent,
        CurrentExponent + other.CurrentExponent,
        TemperatureExponent + other.TemperatureExponent,
        AmountExponent + other.AmountExponent,
        LuminousIntensityExponent + other.LuminousIntensityExponent);

    public Dimension Divide(Dimension other) => Multiply(other.Pow(-1));

    public Dimension Pow(int power) => new(
        LengthExponent * power,
        MassExponent * power,
        TimeExponent * power,
        CurrentExponent * power,
        TemperatureExponent * power,
        AmountExponent * power,
        LuminousIntensityExponent * power);
}
