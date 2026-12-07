using System.Text.Json;
using Artokai.AOC.CliTool.Utils;

namespace Artokai.AOC.CliTool.Handlers;

public class SetupHandler
{
    public async Task InvokeAsync()
    {
        var packageDirectory = Path.Combine("..", "LocalNugetPackages");

        try
        {
            // Read packages that we need to download
            var manifestPath = Path.Combine(packageDirectory, "packages.json");
            if (!File.Exists(manifestPath))
            {
                throw new CliToolException("Package manifest not found!");
            }
            await using var manifestStream = File.OpenRead(manifestPath);

            var packages = await JsonSerializer.DeserializeAsync<LocalNugetPackage?[]>(manifestStream);
            if (packages == null || packages.Any(p => p == null || !p.IsValid()))
            {
                throw new CliToolException("Invalid package manifest!");
            }
        
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("advent-of-code-cli");
            foreach (var package in packages)
            {
                await EnsurePackageAsync(httpClient, packageDirectory, package!);
            }
        }
        catch (Exception ex)
        {
            throw new CliToolException("Failed to prepare local NuGet packages", ex.Message);
        }
    }

    private static async Task EnsurePackageAsync(
        HttpClient httpClient,
        string packageDirectory,
        LocalNugetPackage package)
    {
        var targetPath = Path.Combine(packageDirectory, package.FileName);
        if (File.Exists(targetPath) && new FileInfo(targetPath).Length > 0)
        {
            Console.WriteLine($"Already present: {package.FileName}");
            return;
        }

        using var response = await httpClient.GetAsync(package.Url, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();

        try
        {
            await using (var responseStream = await response.Content.ReadAsStreamAsync())
            await using (var packageStream = new FileStream(
                targetPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 81920,
                useAsync: true))
            {
                await responseStream.CopyToAsync(packageStream);
            }

            if (new FileInfo(targetPath).Length == 0)
            {
                throw new CliToolException($"Download was empty for {package.FileName}");
            }

        }
        catch
        {
            if (File.Exists(targetPath))
            {
                File.Delete(targetPath);
            }
            throw;
        }

        Console.WriteLine($"Downloaded: {package.FileName}");
    }
}

public sealed record LocalNugetPackage(string FileName, string Url)
{
    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(FileName)
            && !FileName.Contains('/')
            && !FileName.Contains('\\')
            && FileName.EndsWith(".nupkg", StringComparison.OrdinalIgnoreCase)
            && Uri.TryCreate(Url, UriKind.Absolute, out _);
    }
}
