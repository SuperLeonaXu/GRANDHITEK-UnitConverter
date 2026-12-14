# Unit Converter

Convert between metres (`m`), centimetres (`cm`), millimetres (`mm`),
inches (`in`) and feet (`ft`) with the .NET 10 SDK.
Use a decimal point for fractional values. Unit symbols are case-sensitive.

From the solution root:

```powershell
dotnet build
dotnet test
dotnet run --project src\UnitConverter.Cli -- 10 m ft
```

Output: `10 m = 32.8084 ft`

For an interactive demo, run `dotnet run --project src\UnitConverter.Cli -- interactive`.
Enter one conversion per line, such as `1 ft m`. `list` shows available units and
`help` shows usage. Both commands also work in one-shot mode. Invalid lines report
an error without ending the session. Type `exit` or `quit`, or send EOF
(Ctrl+Z then Enter on Windows, Ctrl+D on Linux/macOS).
