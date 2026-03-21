namespace Comp_Inter_Lab3.Models;

public class TransitionRow
{
    public string State { get; set; } = "";
    public string Symbol { get; set; } = "";   // например "a"
    public string Next { get; set; } = "";     // например "q1"
}