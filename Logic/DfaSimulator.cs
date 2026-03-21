using System;
using System.Collections.Generic;
using System.Linq;
using Comp_Inter_Lab3.Models;

namespace Comp_Inter_Lab3.Logic;

public class DfaSimulator
{
    private readonly HashSet<string> _states;
    private readonly HashSet<char> _alphabet;
    private readonly string _start;
    private readonly HashSet<string> _accept;
    private readonly Dictionary<(string state, char symbol), string> _delta;

    public string CurrentState { get; private set; }
    public int Position { get; private set; }
    public string Input { get; private set; } = "";
    public bool IsFinished { get; private set; }
    public bool? IsAccepted { get; private set; } // null=идёт, true/false=финал
    public int Tick { get; private set; }

    public DfaSimulator(DfaConfig cfg)
    {
        _states = new HashSet<string>(cfg.States);
        _alphabet = new HashSet<char>((cfg.Alphabet ?? "").Distinct());
        _start = cfg.StartState;
        _accept = new HashSet<string>(cfg.AcceptStates);

        _delta = new Dictionary<(string, char), string>();
        foreach (var t in cfg.Transitions)
        {
            if (string.IsNullOrWhiteSpace(t.From) || string.IsNullOrWhiteSpace(t.Symbol) || string.IsNullOrWhiteSpace(t.To))
                continue;

            char sym = t.Symbol.Trim()[0];
            _delta[(t.From.Trim(), sym)] = t.To.Trim();
        }

        CurrentState = _start;
    }

    public void Reset(string input)
    {
        Input = input ?? "";
        CurrentState = _start;
        Position = 0;
        Tick = 0;
        IsFinished = false;
        IsAccepted = null;
    }

    public Configuration Step()
    {
        if (IsFinished)
        {
            return new Configuration
            {
                Tick = Tick,
                StateBefore = CurrentState,
                Symbol = "",
                StateAfter = CurrentState,
                Remaining = Remaining(),
                Comment = "Остановка: симуляция завершена"
            };
        }

        var before = CurrentState;

        // конец входа
        if (Position >= Input.Length)
        {
            IsFinished = true;
            bool acc = _accept.Contains(CurrentState);
            IsAccepted = acc;

            return new Configuration
            {
                Tick = Tick,
                StateBefore = before,
                Symbol = "ε",
                StateAfter = CurrentState,
                Remaining = "",
                Comment = acc ? "ACCEPT (конечное состояние)" : "REJECT (не конечное состояние)"
            };
        }

        char c = Input[Position];

        // символ вне алфавита
        if (!_alphabet.Contains(c))
        {
            IsFinished = true;
            IsAccepted = false;

            return new Configuration
            {
                Tick = Tick,
                StateBefore = before,
                Symbol = c.ToString(),
                StateAfter = before,
                Remaining = Remaining(),
                Comment = $"REJECT: символ '{c}' вне алфавита"
            };
        }

        // нет перехода
        if (!_delta.TryGetValue((CurrentState, c), out var next))
        {
            IsFinished = true;
            IsAccepted = false;

            return new Configuration
            {
                Tick = Tick,
                StateBefore = before,
                Symbol = c.ToString(),
                StateAfter = before,
                Remaining = Remaining(),
                Comment = $"REJECT: нет перехода δ({before}, '{c}')"
            };
        }

        // делаем переход
        CurrentState = next;
        Position++;
        Tick++;

        return new Configuration
        {
            Tick = Tick,
            StateBefore = before,
            Symbol = c.ToString(),
            StateAfter = CurrentState,
            Remaining = Remaining(),
            Comment = "OK"
        };
    }

    private string Remaining()
    {
        if (Position >= Input.Length) return "";
        return Input.Substring(Position);
    }
}