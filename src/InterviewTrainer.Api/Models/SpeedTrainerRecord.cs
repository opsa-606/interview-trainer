namespace InterviewTrainer.Api.Models;

public class SpeedTrainerRecord
{
    public int Id { get; set; }
    public string Topic { get; set; } = "";
    public string Text { get; set; } = "";
    public string Language { get; set; } = "";
    public string Answer { get; set; } = "";
}