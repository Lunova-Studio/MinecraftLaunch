using MinecraftLaunch.Base.Models.Game;
using MinecraftLaunch.Components.Parser;
using MinecraftLaunch.Extensions;
using System.Diagnostics;

namespace MinecraftLaunch.Launch;

public sealed class MinecraftProcess : IDisposable {
    public Process Process { get; private set; }
    public IEnumerable<string> ArgumentList { get; init; }
    public IReadOnlyList<MinecraftLibrary> Natives { get; private set; }
    public nint MainWindowHandle => Process.MainWindowHandle;

    public event EventHandler Started;
    public event EventHandler<EventArgs> Exited;
    public event EventHandler<LogReceivedEventArgs> OutputLogReceived;

    public MinecraftProcess(LaunchConfig launchConfig, MinecraftEntry minecraft, IEnumerable<string> launchArgs) {
        
        if (launchArgs is null)
            throw new ArgumentNullException(nameof(launchArgs));
        
        var args = launchArgs.ToArray();
        ArgumentList = args;
         
        if (args.Length == 0)
            throw new ArgumentException("Launch arguments must contain at least one argument.", nameof(launchArgs));

        Process = new Process {
            StartInfo = new ProcessStartInfo(launchConfig.JavaPath.JavaPath) {
                WorkingDirectory = minecraft.ToWorkingPath(launchConfig.IsEnableIndependency),
                Arguments = string.Join(' ', args),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            },
            EnableRaisingEvents = true,
        };

        Process.Exited += OnMinecraftProcessExited;
        Process.ErrorDataReceived += OnOutputDataReceived;
        Process.OutputDataReceived += OnOutputDataReceived;
    }

    public void Start() {
        Process.Start();
        Process.BeginOutputReadLine();
        Process.BeginErrorReadLine();
        Started?.Invoke(this, EventArgs.Empty);
    }

    public void Close() {
        Process.Kill();
    }

    public void Dispose() => Process?.Dispose();

    private void OnMinecraftProcessExited(object sender, EventArgs e) {
        Exited?.Invoke(this, new());
    }

    private void OnOutputDataReceived(object sender, DataReceivedEventArgs e) {
        if (!string.IsNullOrEmpty(e.Data)) {
            OutputLogReceived?.Invoke(this, new LogReceivedEventArgs(MinecraftLoggingParser.Parse(e.Data)));
        }
    }
}

public record LogReceivedEventArgs(MinecraftLogEntry Data);