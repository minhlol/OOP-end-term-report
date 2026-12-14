namespace GraphLab.Core.Rendering;

/// <summary>Hình dạng của một cạnh sau khi dựng hình học.</summary>
public enum CurveKind
{
    /// <summary>Cạnh thường, chỉ một cạnh giữa hai đỉnh: đoạn thẳng.</summary>
    Line,

    /// <summary>Cạnh song song: một nhánh của chùm cung uốn về hai phía.</summary>
    Curved,

    /// <summary>Cạnh tự nối một đỉnh với chính nó: vòng khép kín trên đỉnh.</summary>
    SelfLoop,
}
