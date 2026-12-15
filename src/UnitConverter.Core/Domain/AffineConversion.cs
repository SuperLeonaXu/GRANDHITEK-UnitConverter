namespace UnitConverter.Core.Domain;

public sealed class AffineConversion : IUnitConversion
{
    private readonly double factor;
    private readonly double offset;

    public AffineConversion(double factor, double offset)
    {
        if (factor == 0 || !double.IsFinite(factor))
            throw new ArgumentOutOfRangeException(nameof(factor));
        if (!double.IsFinite(offset))
            throw new ArgumentOutOfRangeException(nameof(offset));

        this.factor = factor;
        this.offset = offset;
    }

    public double ToBase(double value) => value * factor + offset;
    public double FromBase(double baseValue) => (baseValue - offset) / factor;
}
