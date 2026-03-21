namespace Comp_Inter_Lab3.Models;

public enum TokenKind
{
    // служебное
    Unknown,
    EOF,

    // основные
    Identifier,
    Integer,
    Keyword,

    // операторы/разделители
    Operator,
    Delimiter,

    // пропускаемое
    Whitespace,
    Comment
}