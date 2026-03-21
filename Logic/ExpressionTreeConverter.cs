using Comp_Inter_Lab3.Models;

namespace Comp_Inter_Lab3.Logic;

public class ExpressionTreeConverter
{
    public string ToPrefix(ExprNode? node)
    {
        if (node == null) return "";
        return $"{node.Value} {ToPrefix(node.Left)} {ToPrefix(node.Right)}".Trim();
    }

    public string ToPostfix(ExprNode? node)
    {
        if (node == null) return "";
        return $"{ToPostfix(node.Left)} {ToPostfix(node.Right)} {node.Value}".Trim();
    }

    public string ToTreeString(ExprNode? node, int level = 0)
    {
        if (node == null) return "";

        string indent = new string(' ', level * 4);
        string result = indent + node.Value + "\n";

        if (node.Left != null)
            result += ToTreeString(node.Left, level + 1);

        if (node.Right != null)
            result += ToTreeString(node.Right, level + 1);

        return result;
    }
}