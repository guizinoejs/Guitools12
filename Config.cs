namespace GuiTools;

/// <summary>Application configuration.</summary>
public sealed class Config
{
    public string ProjectBase { get; set; } = Path.Combine(AppContext.BaseDirectory, "src");
    public string JogoAditivoPath { get; set; } = Path.Combine(ProjectBase, Constants.JogoAditivoName);
    public string GitHubRepo { get; set; } = "guizinoejs/Guitools12";

    // Keep credentials out of source control. Configure this environment variable only
    // if a future feature needs authenticated GitHub API access.
    public string? GitHubToken => Environment.GetEnvironmentVariable("GITHUB_TOKEN");
}
