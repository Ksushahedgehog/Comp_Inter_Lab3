namespace Comp_Inter_Lab3.Models;

public class ArithmeticToken
{
    public ArithmeticTokenType Type { get; set; }
    public string Value { get; set; } = "";

    public override string ToString() => $"{Type}: {Value}";
}