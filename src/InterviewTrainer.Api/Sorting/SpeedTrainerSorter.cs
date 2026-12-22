using System.Globalization;
using InterviewTrainer.Api.Models;

namespace InterviewTrainer.Api.Sorting;

public static class SpeedTrainerSorter
{
    public static List<SpeedTrainerRecord> SortByTopic(IEnumerable<SpeedTrainerRecord> records)
    {
        var list = records.ToList();
        try
        {
            var uk = CultureInfo.GetCultureInfo("uk-UA");
            return list.OrderBy(x => x.Topic, StringComparer.Create(uk, ignoreCase: true)).ToList();
        }
        catch
        {
            return list.OrderBy(x => x.Topic, StringComparer.InvariantCultureIgnoreCase).ToList();
        }
    }
}