namespace UnitConverter.Core.Domain;

public sealed class Unit(string name, string symbol, Quantity quantity, IUnitConversion conversion)
{
    public string Name { get; } = name;
    public string Symbol { get; } = symbol;
    public Quantity Quantity { get; } = quantity;
    public IUnitConversion Conversion { get; } = conversion;
}
