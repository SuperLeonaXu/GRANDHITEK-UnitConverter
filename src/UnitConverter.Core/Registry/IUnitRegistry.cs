using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Registry;

public interface IUnitRegistry
{
    Unit GetBySymbol(string symbol);
}
