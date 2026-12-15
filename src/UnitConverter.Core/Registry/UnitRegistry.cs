using UnitConverter.Core.Catalogue;
using UnitConverter.Core.Domain;
using UnitConverter.Core.Errors;

namespace UnitConverter.Core.Registry;

public sealed class UnitRegistry : IUnitRegistry
{
    private readonly Dictionary<string, Unit> units = new(StringComparer.Ordinal);
    private readonly Dictionary<Quantity, IReadOnlyList<Unit>> unitsByQuantity = new();

    public IReadOnlyList<Quantity> Quantities { get; }

    public UnitRegistry(IEnumerable<IUnitProvider> providers)
    {
        foreach (var unit in providers.SelectMany(provider => provider.Units))
        {
            if (!units.TryAdd(unit.Symbol, unit))
                throw new InvalidOperationException($"Unit symbol '{unit.Symbol}' is registered twice.");
        }

        foreach (var group in units.Values.GroupBy(unit => unit.Quantity))
            unitsByQuantity.Add(group.Key, [.. group]);

        Quantities = [.. unitsByQuantity.Keys];
    }

    public IReadOnlyList<Unit> GetUnits(Quantity quantity) => unitsByQuantity[quantity];

    public Unit GetBySymbol(string symbol) =>
        units.TryGetValue(symbol, out var unit) ? unit : throw new UnknownUnitException(symbol);
}
