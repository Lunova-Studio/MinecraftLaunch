using MinecraftLaunch.Base.Models.Game;
using MinecraftLaunch.Components.Parser;
using MinecraftLaunch.Extensions;
using System.Threading;

namespace MinecraftLaunch.Launch;

public sealed class MinecraftRunner {
    private readonly MinecraftParser _minecraftParser;

    public LaunchConfig LaunchConfig { get; set; }

    public MinecraftRunner(LaunchConfig launchConfig, MinecraftParser parser) {
        _minecraftParser = parser;
        LaunchConfig = launchConfig;
    }

    public MinecraftProcess CreateProcess(string id) {
        MinecraftEntry minecraft = _minecraftParser.GetMinecraft(id);
        ArgumentsParser parser = new(minecraft, LaunchConfig);
        IEnumerable<string> arguments = parser.Parse();

        if (string.IsNullOrEmpty(LaunchConfig.NativesFolder))
            minecraft.ExtractNatives(parser.GetNatives());

        return new MinecraftProcess(LaunchConfig, minecraft, arguments);
    }

    public MinecraftProcess CreateProcess(MinecraftEntry minecraft) => CreateProcess(minecraft.Id);

    public async Task<MinecraftProcess> CreateProcessAsync(string id, CancellationToken cancellationToken = default) {
        MinecraftEntry minecraft = _minecraftParser.GetMinecraft(id);
        ArgumentsParser parser = new(minecraft, LaunchConfig);
        IEnumerable<string> arguments = parser.Parse();

        if (string.IsNullOrEmpty(LaunchConfig.NativesFolder))
            await minecraft.ExtractNativesAsync(parser.GetNatives(), cancellationToken);

        return new MinecraftProcess(LaunchConfig, minecraft, arguments);
    }

    public Task<MinecraftProcess> CreateProcessAsync(MinecraftEntry minecraft, CancellationToken cancellationToken = default) => CreateProcessAsync(minecraft.Id, cancellationToken);
}
