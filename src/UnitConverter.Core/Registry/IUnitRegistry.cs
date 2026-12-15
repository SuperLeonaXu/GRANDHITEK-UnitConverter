using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Registry;

public interface IUnitRegistry
{
    IReadOnlyList<Quantity> Quantities { get; }
    IReadOnlyList<Unit> GetUnits(Quantity quantity);
    Unit GetBySymbol(string symbol);
}
