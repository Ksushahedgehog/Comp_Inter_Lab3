namespace Comp_Inter_Lab3.Models;

public class ExprNode
{
    public string Value { get; set; } = "";
    public ExprNode? Left { get; set; }
    public ExprNode? Right { get; set; }

    public bool IsLeaf => Left == null && Right == null;

    public ExprNode() { }

    public ExprNode(string value, ExprNode? left = null, ExprNode? right = null)
    {
        Value = value;
        Left = left;
        Right = right;
    }
}