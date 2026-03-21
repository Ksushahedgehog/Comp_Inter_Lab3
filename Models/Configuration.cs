namespace Comp_Inter_Lab3.Models;

public class Configuration
{
    public int Tick { get; set; }
    public string StateBefore { get; set; } = "";
    public string Symbol { get; set; } = "";   // "" если конец
    public string StateAfter { get; set; } = "";
    public string Remaining { get; set; } = "";
    public string Comment { get; set; } = "";
}