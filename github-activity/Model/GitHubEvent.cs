namespace github_activity.Model
{
    public class GitHubEvent
    {
        public string Type { get; set; }
        public Repo Repo { get; set; }
        public Payload Payload { get; set; }
    }

    public class Repo
    {
        public string Name { get; set; }
    }

    public class Payload
    {
        public string Action { get; set; }
        public string Ref { get; set; }
        public int Size { get; set; }
        public List<CommitDetails> Commits { get; set; }
    }

    public class CommitDetails
    {
        public string Message { get; set; }
    }
}
