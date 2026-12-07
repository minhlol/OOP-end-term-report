using System;

namespace GraphLab.Core.Error;

/// <summary>Tệp đồ thị sai cú pháp hoặc không đọc được (BR8).</summary>
public sealed class GraphFormatException : GraphLabException
{
    public GraphFormatException(string message) : base(message)
    {
    }

    public GraphFormatException(string message, Exception inner) : base(message, inner)
    {
    }
}
