using System;
using System.Collections.Generic;
using Comp_Inter_Lab3.Models;

namespace Comp_Inter_Lab3.Logic;

public class ArithmeticTokenizer
{
    public List<ArithmeticToken> Tokenize(string input)
    {
        var tokens = new List<ArithmeticToken>();
        int i = 0;

        while (i < input.Length)
        {
            char c = input[i];

            // пропуск пробелов
            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            // число
            if (char.IsDigit(c))
            {
                int start = i;
                while (i < input.Length && char.IsDigit(input[i]))
                    i++;

                tokens.Add(new ArithmeticToken
                {
                    Type = ArithmeticTokenType.Number,
                    Value = input.Substring(start, i - start)
                });

                continue;
            }

            // идентификатор: a, x, var1, abc
            if (char.IsLetter(c))
            {
                int start = i;
                while (i < input.Length && (char.IsLetterOrDigit(input[i]) || input[i] == '_'))
                    i++;

                tokens.Add(new ArithmeticToken
                {
                    Type = ArithmeticTokenType.Identifier,
                    Value = input.Substring(start, i - start)
                });

                continue;
            }

            // операторы
            if (c == '+' || c == '-' || c == '*' || c == '/')
            {
                tokens.Add(new ArithmeticToken
                {
                    Type = ArithmeticTokenType.Operator,
                    Value = c.ToString()
                });

                i++;
                continue;
            }

            // скобки
            if (c == '(')
            {
                tokens.Add(new ArithmeticToken
                {
                    Type = ArithmeticTokenType.LeftParen,
                    Value = "("
                });

                i++;
                continue;
            }

            if (c == ')')
            {
                tokens.Add(new ArithmeticToken
                {
                    Type = ArithmeticTokenType.RightParen,
                    Value = ")"
                });

                i++;
                continue;
            }

            throw new Exception($"Недопустимый символ: '{c}'");
        }

        return tokens;
    }
}



