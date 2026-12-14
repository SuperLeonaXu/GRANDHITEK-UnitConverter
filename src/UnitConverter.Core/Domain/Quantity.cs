namespace UnitConverter.Core.Domain;

public sealed class Quantity(string name, string symbol, Dimension dimension)
{
    public string Name { get; } = name;
    public string Symbol { get; } = symbol;
    public Dimension Dimension { get; } = dimension;
}
