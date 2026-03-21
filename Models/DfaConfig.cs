using System.Collections.Generic;

namespace Comp_Inter_Lab3.Models;

public class DfaConfig
{
    public List<string> States { get; set; } = new();
    public string Alphabet { get; set; } = "";           // например "ab01"
    public string StartState { get; set; } = "q0";
    public List<string> AcceptStates { get; set; } = new();
    public List<TransitionRecord> Transitions { get; set; } = new();
}