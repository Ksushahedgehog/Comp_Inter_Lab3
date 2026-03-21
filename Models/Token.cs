namespace Comp_Inter_Lab3.Models;

public class Token
{
    public TokenKind Kind { get; set; }
    public string Lexeme { get; set; } = "";
    public int StartPos { get; set; }          // позиция в тексте (0-based)
    public int Line { get; set; }              // 1-based
    public int Column { get; set; }            // 1-based

    public override string ToString() => $"{Kind} '{Lexeme}' ({Line}:{Column})";
}