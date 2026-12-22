using System.ComponentModel;
using System.Text.Json.Serialization;

namespace InterviewTrainer.Api.Ai;

public class Ai1Result
{
    [Description("Score from 1 to 5")]
    [JsonPropertyName("score")]
    public int Score { get; set; }

    [Description("What was done well")]
    [JsonPropertyName("strengths")]
    public string Strengths { get; set; } = "";

    [Description("What should be improved")]
    [JsonPropertyName("improve")]
    public string Improve { get; set; } = "";
}