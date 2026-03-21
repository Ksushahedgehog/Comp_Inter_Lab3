using System;
using System.Collections.Generic;
using System.Linq;
using Comp_Inter_Lab3.Models;

namespace Comp_Inter_Lab3.Lexer;

public class LexerEngine
{
    // ключевые слова 
    private readonly HashSet<string> _keywords = new(StringComparer.OrdinalIgnoreCase)
    {
        "if", "else", "while", "for", "return", "int", "string", "var"
    };

    // ДКА для пробельных
    private readonly DfaMatcher _wsMatcher;

    // ДКА для целых чисел
    private readonly DfaMatcher _intMatcher;

    // ДКА для идентификаторов
    private readonly DfaMatcher _idMatcher;

    public LexerEngine()
    {
        _wsMatcher = new DfaMatcher(BuildWhitespaceDfa());
        _intMatcher = new DfaMatcher(BuildIntegerDfa());
        _idMatcher = new DfaMatcher(BuildIdentifierDfa());
    }

    public (List<Token> tokens, List<LexerError> errors) Analyze(string text)
    {
        var tokens = new List<Token>();
        var errors = new List<LexerError>();

        int pos = 0;
        int line = 1;
        int col = 1;

        while (pos < text.Length)
        {
            // 1) Пробелы/переводы строк (пропускаем)
            int wsLen = _wsMatcher.MatchLongest(text, pos, MapCharForWhitespace);
            if (wsLen > 0)
            {
                AdvancePosition(text, pos, wsLen, ref line, ref col);
                pos += wsLen;
                continue;
            }

            // 2) Комментарий //... до конца строки (пропускаем)
            if (StartsWith(text, pos, "//"))
            {
                int startPos = pos;
                int startLine = line;
                int startCol = col;

                pos += 2;
                col += 2;

                while (pos < text.Length && text[pos] != '\n')
                {
                    pos++;
                    col++;
                }

                // Можно сохранить как токен Comment, но чаще пропускают
                // tokens.Add(new Token { Kind = TokenKind.Comment, Lexeme = text.Substring(startPos, pos - startPos), StartPos = startPos, Line = startLine, Column = startCol });

                continue;
            }

            // 3) Операторы (двухсимвольные сначала)
            var op = MatchOperator(text, pos);
            if (op != null)
            {
                tokens.Add(new Token
                {
                    Kind = TokenKind.Operator,
                    Lexeme = op,
                    StartPos = pos,
                    Line = line,
                    Column = col
                });

                pos += op.Length;
                col += op.Length;
                continue;
            }

            // 4) Разделители
            char ch = text[pos];
            if (IsDelimiter(ch))
            {
                tokens.Add(new Token
                {
                    Kind = TokenKind.Delimiter,
                    Lexeme = ch.ToString(),
                    StartPos = pos,
                    Line = line,
                    Column = col
                });

                pos++;
                col++;
                continue;
            }

            // 5) Число
            int intLen = _intMatcher.MatchLongest(text, pos, MapCharForInteger);
            // 6) Идентификатор/ключевое
            int idLen = _idMatcher.MatchLongest(text, pos, MapCharForIdentifier);

            // правило “максимальной длины”
            int bestLen = Math.Max(intLen, idLen);

            if (bestLen > 0)
            {
                string lex = text.Substring(pos, bestLen);

                TokenKind kind;
                if (bestLen == idLen)
                {
                    kind = _keywords.Contains(lex) ? TokenKind.Keyword : TokenKind.Identifier;
                }
                else
                {
                    kind = TokenKind.Integer;
                }

                tokens.Add(new Token
                {
                    Kind = kind,
                    Lexeme = lex,
                    StartPos = pos,
                    Line = line,
                    Column = col
                });

                AdvancePosition(text, pos, bestLen, ref line, ref col);
                pos += bestLen;
                continue;
            }

            // 7) Ошибка: неизвестный символ
            errors.Add(new LexerError
            {
                Message = $"Неизвестный символ '{text[pos]}'",
                Position = pos,
                Line = line,
                Column = col
            });

            // Чтобы не зациклиться — съедаем 1 символ
            pos++;
            col++;
        }

        tokens.Add(new Token { Kind = TokenKind.EOF, Lexeme = "EOF", StartPos = pos, Line = line, Column = col });
        return (tokens, errors);
    }

    // ----------------- DFA configs -----------------

    // Алфавит: W (whitespace)
    private static DfaConfig BuildWhitespaceDfa()
    {
        // W+
        return new DfaConfig
        {
            States = new List<string> { "q0", "q1" },
            Alphabet = "W",
            StartState = "q0",
            AcceptStates = new List<string> { "q1" },
            Transitions = new List<TransitionRecord>
            {
                new() { From="q0", Symbol="W", To="q1" },
                new() { From="q1", Symbol="W", To="q1" },
            }
        };
    }

    // Алфавит: D (digit)
    private static DfaConfig BuildIntegerDfa()
    {
        // D+
        return new DfaConfig
        {
            States = new List<string> { "q0", "q1" },
            Alphabet = "D",
            StartState = "q0",
            AcceptStates = new List<string> { "q1" },
            Transitions = new List<TransitionRecord>
            {
                new() { From="q0", Symbol="D", To="q1" },
                new() { From="q1", Symbol="D", To="q1" },
            }
        };
    }

    // Алфавит: L (letter), D (digit), _ (underscore)
    private static DfaConfig BuildIdentifierDfa()
    {
        // (L|_) (L|D|_)*
        return new DfaConfig
        {
            States = new List<string> { "q0", "q1" },
            Alphabet = "LD_",
            StartState = "q0",
            AcceptStates = new List<string> { "q1" },
            Transitions = new List<TransitionRecord>
            {
                new() { From="q0", Symbol="L", To="q1" },
                new() { From="q0", Symbol="_", To="q1" },

                new() { From="q1", Symbol="L", To="q1" },
                new() { From="q1", Symbol="D", To="q1" },
                new() { From="q1", Symbol="_", To="q1" },
            }
        };
    }

    // ----------------- mapping functions -----------------

    private static char? MapCharForWhitespace(char c)
        => char.IsWhiteSpace(c) ? 'W' : null;

    private static char? MapCharForInteger(char c)
        => char.IsDigit(c) ? 'D' : null;

    private static char? MapCharForIdentifier(char c)
    {
        if (char.IsLetter(c)) return 'L';
        if (char.IsDigit(c)) return 'D';
        if (c == '_') return '_';
        return null;
    }

    // ----------------- helpers -----------------

    private static void AdvancePosition(string text, int startPos, int len, ref int line, ref int col)
    {
        for (int i = 0; i < len; i++)
        {
            char c = text[startPos + i];
            if (c == '\n')
            {
                line++;
                col = 1;
            }
            else
            {
                col++;
            }
        }
    }

    private static bool StartsWith(string text, int pos, string s)
    {
        if (pos + s.Length > text.Length) return false;
        return string.Compare(text, pos, s, 0, s.Length, StringComparison.Ordinal) == 0;
    }

    private static string? MatchOperator(string text, int pos)
    {
        // сначала длинные
        string[] ops = { "==", "!=", "<=", ">=", "&&", "||" };
        foreach (var op in ops)
            if (StartsWith(text, pos, op))
                return op;

        // потом одиночные
        char c = text[pos];
        if ("=+-*/<>!%".Contains(c))
            return c.ToString();

        return null;
    }

    private static bool IsDelimiter(char c)
        => "();,{}[]".Contains(c);
}