using System;
using System.Collections.ObjectModel;

namespace HabitTracker.Models
{
    public class ChartDay
    {
        public int Day { get; set; }
        public string Emoji { get; set; } = string.Empty; // "✅" or "❌"
    }

    public class ChartRow
    {
        public string HabitTitle { get; set; } = string.Empty;
        public ObservableCollection<ChartDay> Days { get; set; } = new();
    }

    public class ChartHeaderDay
    {
        public DateTime Date { get; set; }
        public int DayNumber => Date.Day;
        public bool HasNote { get; set; }
    }
}
