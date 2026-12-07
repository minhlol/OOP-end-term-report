using System;

namespace GraphLab.Core.Error;

/// <summary>Gốc của mọi ngoại lệ do nghiệp vụ GraphLab ném ra.</summary>
public class GraphLabException : Exception
{
    public GraphLabException(string message) : base(message)
    {
    }

    public GraphLabException(string message, Exception inner) : base(message, inner)
    {
    }
}
