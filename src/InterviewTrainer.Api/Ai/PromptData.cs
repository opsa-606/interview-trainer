namespace InterviewTrainer.Api.Ai;

public static class PromptData
{
    public static string Wrap(string tag, string text) =>
        $"<{tag}>\n{text.Replace($"</{tag}>", "")}\n</{tag}>";
}