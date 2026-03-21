using System.Collections.Generic;
using System.Linq;
using Comp_Inter_Lab3.Models;

namespace Comp_Inter_Lab3.Lexer;

public class DfaMatcher
{
    private readonly HashSet<string> _accept;
    private readonly string _start;
    private readonly Dictionary<(string state, char symbol), string> _delta;
    private readonly HashSet<char> _alphabet;

    public DfaMatcher(DfaConfig cfg)
    {
        _start = cfg.StartState;
        _accept = new HashSet<string>(cfg.AcceptStates);

        _alphabet = new HashSet<char>((cfg.Alphabet ?? "").Distinct());

        _delta = new Dictionary<(string, char), string>();
        foreach (var t in cfg.Transitions)
        {
            if (string.IsNullOrWhiteSpace(t.From) || string.IsNullOrWhiteSpace(t.Symbol) || string.IsNullOrWhiteSpace(t.To))
                continue;

            char sym = t.Symbol.Trim()[0];
            _delta[(t.From.Trim(), sym)] = t.To.Trim();
        }
    }

    /// Возвращает длину самого длинного префикса, который принимает ДКА, начиная с позиции startIndex.
    /// 0 значит "ничего не распознано".
    public int MatchLongest(string text, int startIndex, Func<char, char?> mapCharToSymbol)
    {
        string state = _start;
        int i = startIndex;

        int lastAcceptPos = -1; // индекс последнего принятого символа (позиция i-1)

        while (i < text.Length)
        {
            char c = text[i];

            // Сопоставляем реальный символ -> символ алфавита ДКА (класс)
            char? sym = mapCharToSymbol(c);
            if (sym == null) break;

            if (!_alphabet.Contains(sym.Value)) break;
            if (!_delta.TryGetValue((state, sym.Value), out var next)) break;

            state = next;
            i++;

            if (_accept.Contains(state))
                lastAcceptPos = i; // i уже указывает на "следующую позицию"
        }

        if (lastAcceptPos == -1) return 0;
        return lastAcceptPos - startIndex;
    }
}