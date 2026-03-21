using System;
using System.Collections.Generic;
using Comp_Inter_Lab3.Logic;
using Comp_Inter_Lab3.Models;

namespace Comp_Inter_Lab3.Logic;

public class ExpressionParser
{
    private List<ArithmeticToken> _tokens = new();
    private int _position;

    public ExprNode Parse(string input)
    {
        var tokenizer = new ArithmeticTokenizer();
        _tokens = tokenizer.Tokenize(input);
        _position = 0;

        var root = ParseExpression();

        if (_position < _tokens.Count)
            throw new Exception($"Лишний токен: {_tokens[_position].Value}");

        return root;
    }

    private ExprNode ParseExpression()
    {
        var left = ParseTerm();

        while (MatchOperator("+", "-"))
        {
            string op = Previous().Value;
            var right = ParseTerm();
            left = new ExprNode(op, left, right);
        }

        return left;
    }

    private ExprNode ParseTerm()
    {
        var left = ParseFactor();

        while (MatchOperator("*", "/"))
        {
            string op = Previous().Value;
            var right = ParseFactor();
            left = new ExprNode(op, left, right);
        }

        return left;
    }

    private ExprNode ParseFactor()
    {
        if (Match(ArithmeticTokenType.Number))
            return new ExprNode(Previous().Value);

        if (Match(ArithmeticTokenType.Identifier))
            return new ExprNode(Previous().Value);

        if (Match(ArithmeticTokenType.LeftParen))
        {
            var expr = ParseExpression();

            if (!Match(ArithmeticTokenType.RightParen))
                throw new Exception("Ожидалась закрывающая скобка ')'");

            return expr;
        }

        throw new Exception("Ошибка разбора: ожидалось число, идентификатор или '('");
    }

    private bool Match(ArithmeticTokenType type)
    {
        if (Check(type))
        {
            _position++;
            return true;
        }

        return false;
    }

    private bool MatchOperator(params string[] ops)
    {
        if (_position >= _tokens.Count)
            return false;

        var token = _tokens[_position];
        if (token.Type == ArithmeticTokenType.Operator && Array.Exists(ops, op => op == token.Value))
        {
            _position++;
            return true;
        }

        return false;
    }

    private bool Check(ArithmeticTokenType type)
    {
        if (_position >= _tokens.Count)
            return false;

        return _tokens[_position].Type == type;
    }

    private ArithmeticToken Previous()
    {
        return _tokens[_position - 1];
    }
}