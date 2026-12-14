using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Conversion;

public sealed class UnitConverter : IUnitConverter
{
    public double Convert(double value, Unit from, Unit to)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value));

        return to.Conversion.FromBase(from.Conversion.ToBase(value));
    }
}
