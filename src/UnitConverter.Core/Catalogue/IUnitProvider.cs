using UnitConverter.Core.Domain;

namespace UnitConverter.Core.Catalogue;

public interface IUnitProvider
{
    IReadOnlyList<Unit> Units { get; }
}
