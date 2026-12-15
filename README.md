# Unit Converter

Convert units of the same quantity with the .NET 10 SDK:

- **Length:** metres (`m`), centimetres (`cm`), millimetres (`mm`), inches (`in`) and feet (`ft`).
- **Mass:** kilograms (`kg`), grams (`g`) and pounds (`lb`).
- **Temperature:** kelvins (`K`), degrees Celsius (`°C`) and degrees Fahrenheit (`°F`).
- **Pressure:** pascals (`Pa`), bars (`bar`), millibars (`mbar`), standard atmospheres (`atm`),
  torr (`Torr`) and pounds-force per square inch (`psi`).

Use a decimal point for fractional values. Unit symbols are case-sensitive.
For example, `1 lb kg` prints `1 lb = 0.453592 kg`. Mixing length and mass
(`10 m kg`) writes an error to stderr and returns exit code 2 in one-shot mode.

Include the degree symbol for Celsius and Fahrenheit: `0 °C °F` prints `0 °C = 32 °F`.
The converter does not reject temperatures below absolute zero.

For pressure, `760 Torr atm` prints `760 Torr = 1 atm`. The symbol `Torr` starts with a capital `T`.

From the solution root:

```powershell
dotnet build
dotnet test
dotnet run --project src\UnitConverter.Cli -- 10 m ft
```

Output: `10 m = 32.8084 ft`

For an interactive demo, run `dotnet run --project src\UnitConverter.Cli -- interactive`.
Enter one conversion per line, such as `1 ft m`. `list` groups unit names and symbols by quantity, and
`help` shows usage. Both commands also work in one-shot mode. Invalid lines report
an error without ending the session. Type `exit` or `quit`, or send EOF
(Ctrl+Z then Enter on Windows, Ctrl+D on Linux/macOS).

If a finite input overflows during conversion, the error identifies both units
and whether the base value or final result was out of range. One-shot mode
writes the error to stderr and exits with code 2. Interactive mode reports the
same error and accepts the next command.
