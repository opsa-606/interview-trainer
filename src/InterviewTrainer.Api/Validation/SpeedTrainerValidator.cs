using InterviewTrainer.Api.Models;

namespace InterviewTrainer.Api.Validation;

public static class SpeedTrainerValidator
{
    public static (bool IsValid, string Error) Validate(SpeedTrainerRecord record)
    {
        record.Topic = record.Topic?.Trim() ?? "";
        record.Text = record.Text?.Trim() ?? "";
        record.Language = record.Language?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(record.Topic))
            return (false, "Поле 'Тема' не може бути порожнім.");
        if (string.IsNullOrWhiteSpace(record.Text))
            return (false, "Поле 'Текст' не може бути порожнім.");
        if (string.IsNullOrWhiteSpace(record.Language))
            return (false, "Поле 'Мова' не може бути порожнім.");

        var topicWords = record.Topic
            .Split(new[] { ' ', ',', '.', '!', '?', ';', ':', '-', '—', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length >= 3)
            .ToList();

        if (topicWords.Count == 0)
            return (false, "Тема має містити хоча б одне слово (3+ літери).");

        var related = topicWords.Any(word => record.Text.Contains(word, StringComparison.OrdinalIgnoreCase));
        if (!related)
            return (false, "Порушено правило: тема й текст мають бути пов'язані (текст повинен містити хоча б одне слово з теми).");

        return (true, "");
    }
}