using System;
using System.Collections.Generic;
using Comp_Inter_Lab3.Models;

namespace Comp_Inter_Lab3.Logic;

public class PolishTreeBuilder
{
    public ExprNode BuildFromPostfix(string input)
    {
        var tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var stack = new Stack<ExprNode>();

        foreach (var token in tokens)
        {
            if (IsOperator(token))
            {
                if (stack.Count < 2)
                    throw new Exception("Ошибка постфиксной записи.");

                var right = stack.Pop();
                var left = stack.Pop();
                stack.Push(new ExprNode(token, left, right));
            }
            else
            {
                stack.Push(new ExprNode(token));
            }
        }

        if (stack.Count != 1)
            throw new Exception("Некорректная постфиксная запись.");

        return stack.Pop();
    }

    public ExprNode BuildFromPrefix(string input)
    {
        var tokens = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var stack = new Stack<ExprNode>();

        for (int i = tokens.Length - 1; i >= 0; i--)
        {
            string token = tokens[i];

            if (IsOperator(token))
            {
                if (stack.Count < 2)
                    throw new Exception("Ошибка префиксной записи.");

                var left = stack.Pop();
                var right = stack.Pop();
                stack.Push(new ExprNode(token, left, right));
            }
            else
            {
                stack.Push(new ExprNode(token));
            }
        }

        if (stack.Count != 1)
            throw new Exception("Некорректная префиксная запись.");

        return stack.Pop();
    }

    private bool IsOperator(string token)
    {
        return token == "+" || token == "-" || token == "*" || token == "/";
    }
}