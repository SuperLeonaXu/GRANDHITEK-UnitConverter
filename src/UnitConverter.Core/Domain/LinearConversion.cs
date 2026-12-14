namespace UnitConverter.Core.Domain;

public sealed class LinearConversion : IUnitConversion
{
    private readonly double factor;

    public LinearConversion(double factor)
    {
        if (factor == 0 || !double.IsFinite(factor))
            throw new ArgumentOutOfRangeException(nameof(factor));

        this.factor = factor;
    }

    public double ToBase(double value) => value * factor;
    public double FromBase(double baseValue) => baseValue / factor;
}
