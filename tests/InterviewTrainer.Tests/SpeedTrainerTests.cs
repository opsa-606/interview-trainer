using InterviewTrainer.Api.Models;
using InterviewTrainer.Api.Sorting;
using InterviewTrainer.Api.Validation;
using Xunit;

namespace InterviewTrainer.Tests;

public class SpeedTrainerTests
{
    [Fact]
    public void Validate_RelatedTopicAndText_ReturnsTrue()
    {
        var record = new SpeedTrainerRecord
        {
            Topic = "Швидкий набір",
            Text = "Швидкий набір тексту тренує пальці",
            Language = "uk"
        };

        var (isValid, _) = SpeedTrainerValidator.Validate(record);

        Assert.True(isValid);
    }

    [Fact]
    public void Validate_TextWithExtraWhitespace_TrimsAndReturnsTrue()
    {
        var record = new SpeedTrainerRecord
        {
            Topic = "  Абетка  ",
            Text = "   Абетка допомагає вивчати літери   ",
            Language = " uk "
        };

        var (isValid, _) = SpeedTrainerValidator.Validate(record);

        Assert.True(isValid);
        Assert.Equal("Абетка", record.Topic);
        Assert.Equal("Абетка допомагає вивчати літери", record.Text);
    }

    [Fact]
    public void Validate_EmptyTopic_ReturnsFalse()
    {
        var record = new SpeedTrainerRecord
        {
            Topic = "   ",
            Text = "Абетка допомагає вивчати літери",
            Language = "uk"
        };

        var (isValid, error) = SpeedTrainerValidator.Validate(record);

        Assert.False(isValid);
        Assert.Contains("Тема", error);
    }

    [Fact]
    public void Validate_WhitespaceOnlyText_ReturnsFalse()
    {
        var record = new SpeedTrainerRecord
        {
            Topic = "Абетка",
            Text = "    ",
            Language = "uk"
        };

        var (isValid, error) = SpeedTrainerValidator.Validate(record);

        Assert.False(isValid);
        Assert.Contains("Текст", error);
    }

    [Fact]
    public void Validate_UnrelatedTopicAndText_ReturnsFalse()
    {
        var record = new SpeedTrainerRecord
        {
            Topic = "Космос",
            Text = "Яблуко лежить на столі",
            Language = "uk"
        };

        var (isValid, _) = SpeedTrainerValidator.Validate(record);

        Assert.False(isValid);
    }

    [Fact]
    public void SortByTopic_SortsAlphabetically()
    {
        var records = new List<SpeedTrainerRecord>
        {
            new() { Id = 2, Topic = "Швидкий набір", Text = "Швидкий набір", Language = "uk" },
            new() { Id = 1, Topic = "Абетка", Text = "Абетка", Language = "uk" }
        };

        var sorted = SpeedTrainerSorter.SortByTopic(records);

        Assert.Equal("Абетка", sorted[0].Topic);
        Assert.Equal("Швидкий набір", sorted[1].Topic);
    }
}