# Unit Converter

A .NET 10 library and console app for converting length, mass, temperature and
pressure. Core and the CLI use only the .NET standard library. Tests use xUnit.

## Build and run

Install the **.NET 10 SDK** and run these commands from the solution root in
PowerShell. The first build restores the test dependencies.

```powershell
dotnet build
dotnet test
dotnet run --project src\UnitConverter.Cli -- 10 m ft
dotnet run --project src\UnitConverter.Cli -- list
dotnet run --project src\UnitConverter.Cli -- help
dotnet run --project src\UnitConverter.Cli -- interactive
```

Use `<value> <from> <to>` after `--` or enter one command per line in
interactive mode. Use a decimal point and case-sensitive symbols, including
the degree sign in `°C` and `°F`. `list` groups units by quantity; `help`
shows usage. Type `exit` or `quit` on its own, or send EOF (Ctrl+Z then
Enter on Windows, Ctrl+D on Linux/macOS) to end a session.

| Quantity | Supported symbols | Example output |
| --- | --- | --- |
| Length | `m`, `cm`, `mm`, `in`, `ft` | `10 m = 32.8084 ft`, `10 m = 393.701 in` |
| Mass | `kg`, `g`, `lb` | `1 lb = 0.453592 kg` |
| Temperature | `K`, `°C`, `°F` | `0 °C = 32 °F` |
| Pressure | `Pa`, `bar`, `mbar`, `atm`, `Torr`, `psi` | `760 Torr = 1 atm` |

One-shot commands write results to stdout and return **0**. Failures write only
to stderr: **1** for bad syntax or an invalid or non-finite number, **2** for an
unknown symbol, incompatible quantities or numerical overflow. For example,
`10 m kg` reports `Cannot convert metre (m, Length) to kilogram (kg, Mass).`
Overflow messages distinguish the SI base value from the final result.
Interactive mode uses the same command handler, continues after errors and
returns 0 on normal exit.

## Use the library

Reference `src\UnitConverter.Core\UnitConverter.Core.csproj` from a .NET 10
project. Build the registry once and reuse the service:

```csharp
using UnitConverter.Core.Catalogue;
using UnitConverter.Core.Conversion;
using UnitConverter.Core.Registry;

var registry = new UnitRegistry(DefaultCatalogue.Providers);
var service = new ConversionService(registry, new UnitConverter.Core.Conversion.UnitConverter());
ConversionResult result = service.Convert(10, "m", "ft");
double feet = result.ConvertedValue;
```

`UnknownUnitException` and `IncompatibleUnitsException` derive from
`UnitConversionException`. The converter rejects non-finite inputs with
`ArgumentOutOfRangeException` and non-finite intermediate or final values
with `OverflowException`.

## Design and precision

- Each immutable `Unit` has a name, symbol, canonical `Quantity` and conversion
  strategy. The registry rejects duplicate symbols at construction. The CLI
  uses the same registry for lookup and listing; Core has no console dependency.
- Each unit converts to and from its quantity's SI unit (`m`, `kg`, `K` or `Pa`).
  This needs one definition per unit instead of one per pair. The trade-off is
  that the intermediate value can overflow even if the final value would fit.
- `Dimension` stores seven SI exponents. Pressure is mass divided by length
  and time squared. Compatibility requires the **same quantity instance**:
  energy and torque, for example, share a dimension but have different meanings.
  A second dimension check would be redundant. Custom providers must reuse
  the canonical quantity to interoperate.
- `LinearConversion` multiplies by a factor. `AffineConversion` also adds an
  offset. The inverse subtracts the offset before dividing. I kept these
  separate to distinguish shared-zero scales from shifted scales without
  adding temperature branches to the converter.

### Definitions

| Quantity | Conversion to SI |
| --- | --- |
| Length | 1 cm = 0.01 m; 1 mm = 0.001 m; 1 in = 0.0254 m; 1 ft = 12 in |
| Mass | 1 g = 0.001 kg; 1 lb = 0.45359237 kg |
| Temperature | Celsius: `K = °C + 273.15`; Fahrenheit: `K = °F × (5/9) + (273.15 − 32 × (5/9))` |
| Pressure | 1 bar = 100000 Pa; 1 mbar = 1/1000 bar; 1 atm = 101325 Pa; 1 Torr = 1/760 atm; 1 psi = `(9.80665 × 0.45359237) / 0.0254²` Pa |

The definitions are exact, but `double` arithmetic is approximate. Core does
not deliberately round. The CLI parses and formats with invariant culture.
`G6` displays up to six significant digits, preserving small values that a
fixed number of decimal places could hide.

Tests check finite results against independent known values and round-trip
every compatible ordered pair at 0 and 10. The allowed absolute error is
`max(1e-12, abs(expected) * 1e-12)` in the target unit. The absolute term
handles values near zero; the relative term scales with larger values.

## Extending the catalogue

These are **examples only**, not registered units. Paths below are relative
to `src\UnitConverter.Core\Catalogue`. Neither example requires changing the
converter, registry or CLI.

### Add a unit: yard

1. In `ExactConstants.cs`, add `public const double MetresPerYard = 3 * MetresPerFoot;`.
2. In `LengthUnits.cs`, add the field below and append `Yard` to `Units`.
   The provider is already registered.

   ```csharp
   public static readonly Unit Yard = new("yard", "yd", Quantities.Length,
       new LinearConversion(ExactConstants.MetresPerYard));
   ```

3. In `ConversionTests.cs`, add `yd` to the independent length expectations
   and check that 1 yd converts to 3 ft. Update the Length group in `CliAppTests.cs`.
   After the change, `dotnet run --project src\UnitConverter.Cli -- 1 yd ft`
   should print `1 yd = 3 ft`.

### Add a quantity: force

1. In `Quantities.cs`, add the following field:

   ```csharp
   public static readonly Quantity Force = new("Force", "F",
       Dimension.Mass.Multiply(Dimension.Length).Divide(Dimension.Time.Pow(2)));
   ```

2. Copy the structure of `MassUnits.cs` into `ForceUnits.cs`. Define
   `ForceUnits : IUnitProvider` with newton (`N`, `new LinearConversion(1)`)
   and pound-force (`lbf`, `new LinearConversion(ExactConstants.NewtonsPerPoundForce)`).
   Use `Quantities.Force` for both and include both in `Units`.
3. Append `new ForceUnits()` to `DefaultCatalogue.Providers` in `DefaultCatalogue.cs`.
4. In `ConversionTests.cs`, independently resolve both symbols, check
   `1 lbf` against `4.4482216152605 N` within tolerance and verify that
   `lbf` to `kg` throws `IncompatibleUnitsException`. Check the Force group
   in `CliAppTests.cs`. Run `dotnet test`, then
   `dotnet run --project src\UnitConverter.Cli -- 1 lbf N` for `1 lbf = 4.44822 N`.

## Submission notes

**Scope and next steps.** The brief's suggested-units table was blank, so I
selected 17 units across the four required quantities. Temperatures are
absolute readings, not differences; the library does not enforce absolute
zero. The catalogue is defined in code, with no persistence, localisation
or free-text parsing such as `10 ft 2 in`. Next I would confirm which units
users need most and whether they need temperature differences or physical
range validation.

**Time and approach.** I spent about 2.5 hours on requirements analysis,
architecture decisions and two review passes on the design, then about
1.5 hours on incremental implementation and review. I kept the SI-based
conversion model but changed the delivery order: the first of six implementation
commits was a working metre-to-foot conversion through Core, CLI and tests.
This walking skeleton let me check the design end to end before expanding it.

**AI assistance.** GitHub Copilot was my main AI tool. Claude Fable 5.2
drafted the initial detailed design. ChatGPT 6.3 Astra assisted with design
review, implementation, code review and this README. I reviewed and verified
all AI-generated output locally.

Representative prompt excerpts:

- “I want you to follow the requirements more closely rather than blindly pursuing a beautiful, perfect architectural design.”
- “Work incrementally, one commit-sized step at a time, in the order specified by the document's suggested commit sequence.”
- “Reuse the existing `Run(string[] args)` for every line.”
