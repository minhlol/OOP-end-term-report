using System.Globalization;
using GraphLab.Core.Algorithms;
using GraphLab.Core.Error;
using GraphLab.Core.Model;
using GraphLab.Core.Persistence;
using GraphLab.Core.Steps;

// In ra đúng những con số mà báo cáo dùng, để không ai phải chép tay từ giao diện.
// Chạy:  dotnet run --project tools/ReportNumbers -- [thư mục data/graphs]
// Không sửa mã nguồn nào; chỉ đọc dữ liệu mẫu và chạy thuật toán.

var dataDir = args.Length > 0
    ? args[0]
    : Path.Combine(RepositoryRoot(), "data", "graphs");

if (!Directory.Exists(dataDir))
{
    Console.Error.WriteLine($"Không thấy thư mục dữ liệu: {dataDir}");
    Console.Error.WriteLine("Truyền đường dẫn: dotnet run --project tools/ReportNumbers -- <data/graphs>");
    return 1;
}

var culture = CultureInfo.InvariantCulture;
string N(double v) => v.ToString("0.###", culture);

var repository = new CsvGraphRepository();
var widths = new Dictionary<string, int>();

Section("Bộ dữ liệu trong " + ShortPath(dataDir));
foreach (var file in Directory.GetFiles(dataDir, "*.csv").OrderBy(f => f, StringComparer.Ordinal))
{
    try
    {
        var g = repository.Load(file);
        Line(Path.GetFileName(file), $"{g.VertexCount} đỉnh · {g.EdgeCount} cạnh · {(g.IsDirected ? "có hướng" : "vô hướng")}");
    }
    catch (ValidationException ex)
    {
        Line(Path.GetFileName(file), $"tệp lỗi có chủ ý — {ex.Issues.Count} issue, dòng {string.Join(", ", ex.Issues.Select(i => i.Line))}");
    }
}

Section("small-weighted — Dijkstra A → E");
{
    var g = repository.Load(Path.Combine(dataDir, "small-weighted.csv"));
    var run = (ShortestPathRun)new DijkstraAlgorithm()
        .Solve(g, new AlgorithmParameters("A", "E"), new StepRecorder(new VisualizationState()));
    Line("chi phí", N(run.Path.TotalCost));
    Line("đường đi", string.Join(" → ", run.Path.Vertices.Select(v => v.Id)));
    Line("số đỉnh chốt", run.SettledCount.ToString(culture));
    Line("tổng số bước", run.StepCount.ToString(culture));
}

Section("grid-consistent — Dijkstra so với A* + Euclid");
{
    var g = repository.Load(Path.Combine(dataDir, "grid-consistent.csv"));
    foreach (var (from, to) in new[] { ("00", "04"), ("00", "34") })
    {
        var parameters = new AlgorithmParameters(from, to, "euclid");
        var dijkstra = (ShortestPathRun)new DijkstraAlgorithm()
            .Solve(g, parameters, new StepRecorder(new VisualizationState()));
        var astar = (ShortestPathRun)new AStarAlgorithm(new EuclideanHeuristic())
            .Solve(g, parameters, new StepRecorder(new VisualizationState()));

        Console.WriteLine($"  {from} → {to}");
        Line("  Dijkstra", $"chốt {dijkstra.SettledCount}, chi phí {N(dijkstra.Path.TotalCost)}");
        Line("  A* + Euclid", $"chốt {astar.SettledCount}, chi phí {N(astar.Path.TotalCost)}");
        Line("  chênh lệch", $"{dijkstra.SettledCount - astar.SettledCount} đỉnh");
    }
}

Section("flow-directed — Ford–Fulkerson s → t");
{
    var g = repository.Load(Path.Combine(dataDir, "flow-directed.csv"));
    var run = (MaxFlowRun)new FordFulkersonAlgorithm()
        .Solve(g, new AlgorithmParameters("s", "t"), new StepRecorder(new VisualizationState()));
    Line("luồng cực đại", N(run.MaxFlow));
    Line("min-cut", N(run.Cut.Capacity));
    Line("số đường tăng", run.Augmentations.Count.ToString(culture));
    Line("lượng tăng", string.Join(" → ", run.Augmentations.Select(a => N(a.Amount))));
}

Section("malformed.csv — BR8");
{
    try
    {
        repository.Load(Path.Combine(dataDir, "malformed.csv"));
        Line("kết quả", "KHÔNG ném lỗi (sai kỳ vọng!)");
    }
    catch (ValidationException ex)
    {
        Line("số issue", ex.Issues.Count.ToString(culture));
        foreach (var issue in ex.Issues)
        {
            Line($"dòng {issue.Line}", issue.Message);
        }
    }
}

return 0;

void Section(string title) => Console.WriteLine($"\n== {title} ==");

void Line(string label, string value)
{
    Console.WriteLine($"  {label,-22} {value}");
}

static string ShortPath(string p) => p.Replace('\\', '/');

static string RepositoryRoot()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "GraphLab.sln")))
    {
        dir = dir.Parent;
    }

    return dir?.FullName ?? Directory.GetCurrentDirectory();
}
