using Avalonia;
using Avalonia.Media.Imaging;
using GraphLab.App.Controls;
using System;
using System.IO;

namespace GraphLab.App;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        if (args.Length >= 2 && args[0] == "--spike-render")
        {
            RenderSpikeToPng(args[1]);
            return;
        }

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // Spike Ngày 1: vẽ control ra PNG không cần cửa sổ. Xoá sau khi xác nhận.
    private static void RenderSpikeToPng(string path)
    {
        BuildAvaloniaApp().SetupWithoutStarting();

        const int width = 640;
        const int height = 320;
        var canvas = new SpikeCanvas { Width = width, Height = height };
        canvas.Measure(new Size(width, height));
        canvas.Arrange(new Rect(0, 0, width, height));

        using var bitmap = new RenderTargetBitmap(new PixelSize(width, height));
        bitmap.Render(canvas);
        // Avalonia 12.2 đánh dấu Save(string) là obsolete; overload mới cần BitmapEncoderOptions.
#pragma warning disable CS0618
        bitmap.Save(path);
#pragma warning restore CS0618
        Console.WriteLine($"rendered {width}x{height} -> {Path.GetFullPath(path)}");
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
