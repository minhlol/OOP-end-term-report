using Avalonia;
using Avalonia.Media.Imaging;
using Avalonia.VisualTree;
using GraphLab.App.Controls;
using GraphLab.App.ViewModels;
using GraphLab.Core.Model;
using System;
using System.IO;
using System.Linq;

namespace GraphLab.App;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        if (args.Length >= 2 && args[0] == "--render")
        {
            RenderToPng(args);
            return;
        }

        if (args.Length >= 2 && args[0] == "--render-window")
        {
            RenderWindowToPng(args);
            return;
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    /// <summary>
    /// Vẽ <em>cả cửa sổ chính</em> ra PNG mà không hiện cửa sổ nào — dùng để soát bố cục
    /// giao diện và để chụp lại hình minh hoạ mà không làm phiền người đang dùng máy.
    /// Cú pháp: --render-window &lt;out.png&gt; [rộng] [cao] [số bước] [play] [thuật toán]
    /// </summary>
    private static void RenderWindowToPng(string[] args)
    {
        BuildAvaloniaApp().SetupWithoutStarting();

        var width = args.Length > 2 && int.TryParse(args[2], out var w) ? w : 1100;
        var height = args.Length > 3 && int.TryParse(args[3], out var h) ? h : 680;
        var window = new MainWindow { Width = width, Height = height };

        // Cửa sổ phải được "hiện" thì Fluent mới dựng template cho Menu/Button/ComboBox, nhưng
        // đặt nó ngoài màn hình và tắt trong taskbar để không ai thấy gì.
        window.ShowInTaskbar = false;
        window.WindowStartupLocation = Avalonia.Controls.WindowStartupLocation.Manual;
        window.Position = new PixelPoint(-32000, -32000);
        window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var content = (Avalonia.Controls.Control)window.Content!;
        content.Measure(new Size(width, height));
        content.Arrange(new Rect(0, 0, width, height));

        // Tuỳ chọn: --render-window out.png w h [số bước] [play] [thuật toán] — chạy thuật toán
        // rồi tiến N bước, để chụp cả trạng thái đang có kết quả chứ không chỉ trạng thái vừa
        // mở. Thêm chữ "play" thì bấm thật nút Phát rồi để đồng hồ chạy vài nhịp, để soát cả
        // đường phát lại (thanh tua có chạy theo con trỏ hay không); thêm id thuật toán (ví dụ
        // "astar") để chụp giao diện ứng với lựa chọn đó. Không mở cửa sổ nào.
        if (args.Length > 4 && int.TryParse(args[4], out var steps) && window.DataContext is GraphViewModel viewModel)
        {
            var extra = args.Skip(5).ToArray();
            var algorithmId = extra.FirstOrDefault(a => a != "play");
            if (algorithmId is not null)
            {
                viewModel.SelectedAlgorithmId = algorithmId;
            }

            viewModel.Run();
            for (var i = 0; i < steps; i++)
            {
                viewModel.StepForward();
            }

            if (extra.Contains("play"))
            {
                var play = window.GetVisualDescendants()
                    .OfType<Avalonia.Controls.Button>()
                    .FirstOrDefault(b => (b.Content as string) == "Phát");
                play?.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Avalonia.Controls.Button.ClickEvent));

                for (var i = 0; i < 10; i++)
                {
                    System.Threading.Thread.Sleep(350);
                    Avalonia.Threading.Dispatcher.UIThread.RunJobs();
                }
            }

            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            content.Measure(new Size(width, height));
            content.Arrange(new Rect(0, 0, width, height));
        }

        using (var bitmap = new RenderTargetBitmap(new PixelSize(width, height)))
        {
            bitmap.Render(content);
#pragma warning disable CS0618
            bitmap.Save(args[1]);
#pragma warning restore CS0618
        }

        window.Close();
        Console.WriteLine($"Đã vẽ cửa sổ {width}×{height} -> {args[1]}");
    }

    /// <summary>
    /// Vẽ canvas ra PNG không cần cửa sổ — dùng để sinh hình cho báo cáo một cách tái lập
    /// được (script hoá), thay vì chụp màn hình bằng tay.
    /// Cú pháp: --render &lt;out.png&gt; [graph.csv] [algorithm] [phân_đoạn_0..1] [nguồn] [đích] [hệ_số_phóng] [bố_trí]
    /// </summary>
    private static void RenderToPng(string[] args)
    {
        BuildAvaloniaApp().SetupWithoutStarting();

        const int width = 900;
        const int height = 600;
        var output = args[1];
        var graphFile = args.Length > 2 ? args[2] : "small-weighted.csv";
        var algorithmId = args.Length > 3 ? args[3] : "dijkstra";
        var fraction = args.Length > 4 && double.TryParse(args[4], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var f) ? f : 1.0;

        var graphPath = FindData(graphFile);
        var graph = graphPath is null
            ? DemoGraph()
            : new GraphLab.Core.Persistence.CsvGraphRepository().Load(graphPath);

        var viewModel = new GraphViewModel(graph)
        {
            SelectedAlgorithmId = algorithmId,
        };

        if (args.Length > 5)
        {
            viewModel.SourceId = args[5];
        }

        if (args.Length > 6)
        {
            viewModel.TargetId = args[6];
        }

        if (args.Length > 8)
        {
            viewModel.SelectedLayoutId = args[8];
        }

        viewModel.Run();
        viewModel.Seek((int)Math.Round(viewModel.TotalSteps * Math.Clamp(fraction, 0, 1)));

        var canvas = new GraphCanvas { Width = width, Height = height, ViewModel = viewModel };
        canvas.Measure(new Size(width, height));
        canvas.Arrange(new Rect(0, 0, width, height));

        if (args.Length > 7
            && double.TryParse(args[7], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var zoom)
            && zoom > 0)
        {
            canvas.ZoomAt(new Avalonia.Point(width / 2.0, height / 2.0), zoom);
        }

        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height));
        bitmap.Render(canvas);
#pragma warning disable CS0618
        bitmap.Save(output);
#pragma warning restore CS0618
        Console.WriteLine($"{graph.Name} | {algorithmId} | bước {viewModel.CurrentIndex}/{viewModel.TotalSteps} | {viewModel.StatusText}");
    }

    /// <summary>
    /// Tìm tệp dữ liệu mẫu: đi ngược từ thư mục của tệp chạy lên trên, tìm
    /// <c>data/graphs/&lt;tên&gt;</c>. Dùng chung cho cả <c>--render</c> và cửa sổ chính, nên
    /// chạy từ <c>dist/</c> (dữ liệu nằm ngay cạnh) hay từ <c>bin/Debug/net10.0/</c> khi
    /// <c>dotnet run</c> (dữ liệu ở gốc repo, cách vài cấp) đều tìm thấy — không hard-code
    /// đường dẫn tuyệt đối.
    /// </summary>
    internal static string? FindData(string fileName)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "data", "graphs", fileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        return null;
    }

    private static Graph DemoGraph()
    {
        var graph = new Graph("vi-du", isDirected: false);
        var a = graph.AddVertex("A", "A", 0, 0);
        var b = graph.AddVertex("B", "B", 100, 0);
        graph.AddEdge(new WeightedEdge("A->B", a, b, 4));
        return graph;
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
