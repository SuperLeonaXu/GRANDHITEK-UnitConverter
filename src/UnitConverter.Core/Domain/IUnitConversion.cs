namespace UnitConverter.Core.Domain;

public interface IUnitConversion
{
    double ToBase(double value);
    double FromBase(double baseValue);
}
