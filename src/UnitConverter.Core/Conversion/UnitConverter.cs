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

        double baseValue = from.Conversion.ToBase(value);
        if (!double.IsFinite(baseValue))
            throw new OverflowException($"Cannot convert {from.Symbol} to {to.Symbol}: base value out of range.");

        double result = to.Conversion.FromBase(baseValue);
        if (!double.IsFinite(result))
            throw new OverflowException($"Cannot convert {from.Symbol} to {to.Symbol}: result out of range.");

        return result;
    }
}
