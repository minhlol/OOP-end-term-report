using System;
using System.IO;

namespace GraphLab.Tests.TestSupport;

/// <summary>Tìm tệp dữ liệu mẫu bằng cách đi ngược lên từ thư mục build tới gốc repo.</summary>
internal static class TestData
{
    public static string Path(string fileName)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = System.IO.Path.Combine(dir.FullName, "data", "graphs", fileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        throw new FileNotFoundException($"Không tìm thấy data/graphs/{fileName} từ {AppContext.BaseDirectory}");
    }

    public static string TempFile(string extension = ".csv") =>
        System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"graphlab-{Guid.NewGuid():N}{extension}");
}
