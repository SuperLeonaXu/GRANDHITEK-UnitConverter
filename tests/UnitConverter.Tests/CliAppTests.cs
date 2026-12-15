using System.Globalization;
using UnitConverter.Cli;

namespace UnitConverter.Tests;

public class CliAppTests
{
    private static readonly string Welcome =
        "Welcome to Unit Converter! Enter <value> <from> <to>, list, or help." + Environment.NewLine +
        "To finish, type exit or quit, or send EOF." + Environment.NewLine;

    [Theory]
    [InlineData("10 m ft", "10 m = 32.8084 ft")]
    [InlineData("10 m in", "10 m = 393.701 in")]
    [InlineData("1 lb kg", "1 lb = 0.453592 kg")]
    [InlineData("0 °C °F", "0 °C = 32 °F")]
    [InlineData("-40 °F °C", "-40 °F = -40 °C")]
    [InlineData("0 K °C", "0 K = -273.15 °C")]
    [InlineData("760 Torr atm", "760 Torr = 1 atm")]
    [InlineData("1 psi Pa", "1 psi = 6894.76 Pa")]
    [InlineData("1 mbar Pa", "1 mbar = 100 Pa")]
    [InlineData("1 ft m", "1 ft = 0.3048 m")]
    [InlineData("1 m m", "1 m = 1 m")]
    [InlineData("1.5 ft m", "1.5 ft = 0.4572 m")]
    public void ConvertsUsingInvariantFormatting(string command, string expected)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            var (code, output, error) = Run(command);
            Assert.Equal(0, code);
            Assert.Equal(expected + Environment.NewLine, output);
            Assert.Empty(error);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData("10 m unknown", 2, "unknown")]
    [InlineData("10 m kg", 2, "Cannot convert metre (m, Length) to kilogram (kg, Mass).")]
    [InlineData("1.7976931348623157E+308 bar Pa", 2, "Cannot convert bar to Pa: base value out of range.")]
    [InlineData("1.7976931348623157E+308 m mm", 2, "Cannot convert m to mm: result out of range.")]
    [InlineData("abc m ft", 1, "number")]
    [InlineData("NaN m ft", 1, "finite")]
    [InlineData("Infinity m ft", 1, "finite")]
    [InlineData("1,5 m ft", 1, "number")]
    [InlineData("1 m", 1, "Usage")]
    public void WritesFailuresOnlyToError(string command, int expectedCode, string message)
    {
        var (code, output, error) = Run(command);
        Assert.Equal(expectedCode, code);
        Assert.Empty(output);
        Assert.Contains(message, error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ListGroupsUnitNamesAndSymbolsByQuantity()
    {
        var (code, output, error) = Run("list");
        Assert.Equal(0, code);
        Assert.Empty(error);

        var groups = output.Split(Environment.NewLine + Environment.NewLine)
            .ToDictionary(group => group.Split(':')[0], group => group.Split(Environment.NewLine));
        AssertGroup("Length", "metre (m)", "centimetre (cm)", "millimetre (mm)", "inch (in)", "foot (ft)");
        AssertGroup("Mass", "kilogram (kg)", "gram (g)", "pound (lb)");
        AssertGroup("Temperature", "kelvin (K)", "degree Celsius (°C)", "degree Fahrenheit (°F)");
        AssertGroup("Pressure", "pascal (Pa)", "bar (bar)", "millibar (mbar)", "standard atmosphere (atm)",
            "torr (Torr)", "pound-force per square inch (psi)");

        void AssertGroup(string quantity, params string[] units)
        {
            Assert.True(groups.TryGetValue(quantity, out var lines), $"Missing group: {quantity}");
            foreach (var unit in units)
                Assert.Contains($"  {unit}", lines);
        }
    }

    [Fact]
    public void InteractiveSessionWelcomesBeforeReadingInput()
    {
        var (code, output, error) = RunInteractive("");
        Assert.Equal(0, code);
        Assert.Equal(Welcome, output);
        Assert.Empty(error);
    }

    [Fact]
    public void InteractiveCommandsMatchOneShotOutputAndRecoverUntilEof()
    {
        string[] commands = ["help", "list", "", "abc m ft", "10 m unknown", "interactive",
            "exit now", "quit later", "10 m kg", "1 lb kg", "1.7976931348623157E+308 bar Pa",
            "1.7976931348623157E+308 m mm", "10 m ft"];
        var expected = commands.Select(Run).ToArray();
        Assert.Contains("<value>", expected[0].Output);
        Assert.Contains("metre (m)", expected[1].Output);
        Assert.Contains("foot (ft)", expected[1].Output);

        var (code, output, error) = RunInteractive(string.Join('\n', commands));

        Assert.Equal(0, code);
        Assert.Equal(Welcome + string.Concat(expected.Select(result => result.Output)), output);
        Assert.Equal(string.Concat(expected.Select(result => result.Error)), error);
    }

    [Theory]
    [InlineData("exit")]
    [InlineData("quit")]
    public void OnlyStandaloneStopCommandsEndTheSession(string stop)
    {
        var (code, output, error) = RunInteractive($"  1\tft  m \n {stop} \n10 m ft\n");
        Assert.Equal(0, code);
        Assert.Equal(Welcome + "1 ft = 0.3048 m" + Environment.NewLine, output);
        Assert.Empty(error);
    }

    private static (int Code, string Output, string Error) RunInteractive(string lines)
    {
        using var input = new StringReader(lines);
        using var output = new StringWriter();
        using var error = new StringWriter();
        int code = Program.CreateApp(output, error).RunInteractive(input);
        return (code, output.ToString(), error.ToString());
    }

    private static (int Code, string Output, string Error) Run(string command)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        int code = Program.CreateApp(output, error).Run(command.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        return (code, output.ToString(), error.ToString());
    }
}
