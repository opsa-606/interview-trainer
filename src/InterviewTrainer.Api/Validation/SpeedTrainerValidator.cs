using InterviewTrainer.Api.Models;

namespace InterviewTrainer.Api.Validation;

public static class SpeedTrainerValidator
{
    public const int MaxTopicLength = 200;
    public const int MaxTextLength = 5000;
    public const int MaxLanguageLength = 10;

    public static (bool IsValid, string Error) Validate(SpeedTrainerRecord record)
    {
        Normalize(record);

        if (!ValidateRequiredFields(record, out var requiredError))
            return (false, requiredError);

        if (!AreTopicAndTextRelated(record))
            return (false, "Порушено правило: тема й текст мають бути пов'язані (текст повинен містити хоча б одне слово з теми).");

        return (true, "");
    }

    private static void Normalize(SpeedTrainerRecord record)
    {
        record.Topic = record.Topic?.Trim() ?? "";
        record.Text = record.Text?.Trim() ?? "";
        record.Language = record.Language?.Trim() ?? "";
    }

    private static bool ValidateRequiredFields(SpeedTrainerRecord record, out string error)
    {
        error = "";

        if (string.IsNullOrWhiteSpace(record.Topic))
        {
            error = "Поле 'Тема' не може бути порожнім.";
            return false;
        }
        if (record.Topic.Length > MaxTopicLength)
        {
            error = $"Поле 'Тема' не може перевищувати {MaxTopicLength} символів.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(record.Text))
        {
            error = "Поле 'Текст' не може бути порожнім.";
            return false;
        }
        if (record.Text.Length > MaxTextLength)
        {
            error = $"Поле 'Текст' не може перевищувати {MaxTextLength} символів.";
            return false;
        }
        if (string.IsNullOrWhiteSpace(record.Language))
        {
            error = "Поле 'Мова' не може бути порожнім.";
            return false;
        }
        if (record.Language.Length > MaxLanguageLength)
        {
            error = $"Поле 'Мова' не може перевищувати {MaxLanguageLength} символів.";
            return false;
        }

        return true;
    }

    private static bool AreTopicAndTextRelated(SpeedTrainerRecord record)
    {
        var topicWords = record.Topic
            .Split(new[] { ' ', ',', '.', '!', '?', ';', ':', '-', '—', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length >= 3)
            .ToList();

        if (topicWords.Count == 0)
            return false;

        return topicWords.Any(word => record.Text.Contains(word, StringComparison.OrdinalIgnoreCase));
    }
}