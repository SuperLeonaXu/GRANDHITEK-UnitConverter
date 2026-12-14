using UnitConverter.Core.Domain;
using UnitConverter.Core.Errors;

namespace UnitConverter.Core.Conversion;

public sealed class UnitConverter : IUnitConverter
{
    public double Convert(double value, Unit from, Unit to)
    {
        if (!double.IsFinite(value))
            throw new ArgumentOutOfRangeException(nameof(value));

        if (from.Quantity != to.Quantity)
            throw new IncompatibleUnitsException(from, to);

        return to.Conversion.FromBase(from.Conversion.ToBase(value));
    }
}
