using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Conversion;

public interface IUnitConverter
{
    double Convert(double value, Unit from, Unit to);
}
