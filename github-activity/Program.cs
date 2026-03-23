using github_activity.Model;
using System.Net;
using System.Text.Json;

if (args.Length == 0)
{
    Console.WriteLine("Error: No username provided.");
    Console.WriteLine("Usage: github-activity <username>");
    return;
}

if (args.Length > 1)
{
    Console.WriteLine("Error: Invalid number of arguments.");
    Console.WriteLine("Usage: github-activity <username>");
    return;
}

var username = args[0].Trim();

if (string.IsNullOrWhiteSpace(username))
{
    Console.WriteLine("Error: Invalid username.");
    return;
}

var url = $"https://api.github.com/users/{username}/events";

using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("User-Agent", "application/vnd.github+json");

try
{
    var response = await httpClient.GetAsync(url);

    if (response.StatusCode == HttpStatusCode.NotFound)
    {
        Console.WriteLine("Error: GitHub user not found.");
        return;
    }

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"Error: GitHub API returned status code {(int)response.StatusCode}.");
        return;
    }

    var json = await response.Content.ReadAsStringAsync();
    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    var events = JsonSerializer.Deserialize<List<GitHubEvent>>(json, options);

    if (events == null || !events.Any())
    {
        Console.WriteLine("Nenhuma atividade recente encontrada.");
        return;
    }

    var groupedEvents = events
    .Where(e => e.Repo != null)
    .GroupBy(e => new { RepoName = e.Repo.Name, e.Type });

    Console.WriteLine("Output:");

    foreach (var group in groupedEvents)
    {
        var repoName = group.Key.RepoName;
        var type = group.Key.Type;

        string output = type switch
        {
            "PushEvent" => FormatPushEvent(group, repoName),
            "WatchEvent" => $"- Starred {repoName} ({group.Count()}x)",
            "IssuesEvent" => $"- {FormatIssueSummary(group)} in {repoName}",
            "CreateEvent" => $"- Created {GetCreatedRef(group)} in {repoName}",
            _ => $"- {type} in {repoName} ({group.Count()}x)"
        };

        Console.WriteLine(output);
    }

}
catch (Exception ex)
{
    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
}
static string FormatPushEvent(IGrouping<dynamic, GitHubEvent> group, string repoName)
{
    var totalCommits = group.Sum(e =>
    {
        if (e.Payload == null)
            return 0;

        if (e.Payload.Size > 0)
            return e.Payload.Size;

        if (e.Payload.Commits != null && e.Payload.Commits.Count > 0)
            return e.Payload.Commits.Count;

        return 0;
    });

    if (totalCommits > 0)
        return $"- Pushed {totalCommits} commits to {repoName}";

    var pushCount = group.Count();
    return pushCount == 1
        ? $"- Pushed to {repoName}"
        : $"- Pushed to {repoName} ({pushCount} pushes)";
}

static string FormatIssueSummary(IGrouping<dynamic, GitHubEvent> group)
{
    var actions = group
        .Select(e => e.Payload?.Action)
        .Where(a => !string.IsNullOrWhiteSpace(a))
        .Distinct();

    return string.Join("/", actions.Select(a =>
        char.ToUpper(a[0]) + a.Substring(1)));
}

static string GetCreatedRef(IGrouping<dynamic, GitHubEvent> group)
{
    var payload = group.First().Payload;

    if (payload == null || string.IsNullOrWhiteSpace(payload.Ref))
        return "repository";

    return payload.Ref;
}