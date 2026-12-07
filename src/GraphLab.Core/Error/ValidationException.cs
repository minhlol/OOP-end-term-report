using System;
using System.Collections.Generic;
using System.Linq;
using GraphLab.Core.Model;

namespace GraphLab.Core.Error;

/// <summary>
/// Dữ liệu vi phạm quy tắc nghiệp vụ (BR1–BR4, BR9). Mang theo danh sách
/// <see cref="ValidationIssue"/> để tầng trên hiển thị đủ, kèm số dòng.
/// </summary>
public sealed class ValidationException : GraphLabException
{
    public ValidationException(string message) : this(message, Array.Empty<ValidationIssue>())
    {
    }

    public ValidationException(string message, IEnumerable<ValidationIssue> issues) : base(message)
    {
        Issues = issues.ToArray();
    }

    public IReadOnlyList<ValidationIssue> Issues { get; }
}
