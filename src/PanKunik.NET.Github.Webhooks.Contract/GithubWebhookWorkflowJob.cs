namespace PanKunik.NET.Github.Webhooks.Contract;

public class GithubWebhookWorkflowJob
{
    public required string Action { get; init; }
}