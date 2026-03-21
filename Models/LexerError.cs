namespace Comp_Inter_Lab3.Models;

public class LexerError
{
    public string Message { get; set; } = "";
    public int Position { get; set; }      // 0-based
    public int Line { get; set; }          // 1-based
    public int Column { get; set; }        // 1-based

    public override string ToString() => $"{Message} at {Line}:{Column} (pos {Position})";
}