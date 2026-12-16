using HabitTracker.Data;
using HabitTracker.Models;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Threading;

namespace HabitTracker.ViewModels;

public enum PomodoroPhaseState
{
    Work,
    ShortBreak,
    LongBreak
}

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly HabitTrackerDbContext _context;

    // --- TEMEL LİSTELER ---
    [ObservableProperty]
    private ObservableCollection<TaskItem> _tasks = new();

    [ObservableProperty]
    private ObservableCollection<TaskItem> _habits = new();

    // --- YENİ VERİ GİRİŞ ALANLARI ---
    [ObservableProperty]
    private string _newTaskTitle = string.Empty;

    [ObservableProperty]
    private string _newHabitTitle = string.Empty;

    [ObservableProperty]
    private TaskPriority _newTaskPriority = TaskPriority.Medium;

    // --- KULLANICI İSTATİSTİKLERİ ---
    [ObservableProperty]
    private UserStats _userStats;

    [ObservableProperty]
    private int _currentStreak;

    // Başlıktaki "bekleyen görev" sayısı; liste biten görevleri de gösterdiği için ayrı tutuyorum
    [ObservableProperty]
    private int _pendingTaskCount;

    // --- POMODORO ---
    private DispatcherTimer _timer;
    private TimeSpan _timeLeft;
    private PomodoroPhaseState _currentPhaseState;
    private int _currentRound;

    [ObservableProperty]
    private string _pomodoroTime = "25:00";

    [ObservableProperty]
    private string _pomodoroPhase = "Focus Time";

    [ObservableProperty]
    private string _pomodoroRound = "Round 1/4";

    [ObservableProperty]
    private bool _isTimerRunning = false;

    // --- CHART DATA ---
    [ObservableProperty]
    private ObservableCollection<ChartRow> _monthlyChartData = new();

    [ObservableProperty]
    private string _currentMonthName = DateTime.Now.ToString("MMMM yyyy");

    [ObservableProperty]
    private bool _isMonthlyChartVisible = false;

    [ObservableProperty]
    private ObservableCollection<ChartHeaderDay> _monthDays = new();

    // --- CALENDAR JOURNALING ---
    [ObservableProperty]
    private DateTime? _selectedCalendarDate;

    [ObservableProperty]
    private string _selectedDateNote = string.Empty;

    [ObservableProperty]
    private bool _isNotePanelVisible = false;

    public string FormattedSelectedDate => SelectedCalendarDate?.ToString("dd/MM/yyyy") ?? "";

    // Removed partial void OnSelectedCalendarDateChanged as it will be handled by SelectDateCommand
    
    // Helper for ComboBox binding (Priority Listesi)
    public TaskPriority[] Priorities { get; } = (TaskPriority[])Enum.GetValues(typeof(TaskPriority));

    public MainWindowViewModel()
    {
        _context = new HabitTrackerDbContext();
        LoadData();

        // Initialize Pomodoro Timer
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTimerTick;
        ResetPomodoro(); // Initialize state to default
    }

    private void LoadData()
    {
        UserStats = _context.UserStats.FirstOrDefault() ?? new UserStats();

        // Load Tasks (Sadece görevler, alışkanlıklar değil)
        var tasksList = _context.Tasks
             .Where(t => !t.IsHabit)
             .OrderBy(t => t.IsCompleted) // Önce tik atılmamış (aktif) olanlar
             .ThenByDescending(t => t.Priority) // 2 (High) olanlar en üste çıkar!
             .ThenBy(t => t.DueDate) // En son teslim tarihi yaklaşanlar
             .ToList();
        Tasks = new ObservableCollection<TaskItem>(tasksList);
        UpdatePendingTaskCount();

        // Load Habits (Sadece alışkanlıklar)
        var habitsList = _context.Tasks.Where(t => t.IsHabit).OrderBy(t => t.IsCompleted).ThenBy(t => t.DueDate).ToList();
        // Check for Daily Reset on Habits
        bool changesMade = false;
        var today = DateTime.Today;
        
        foreach (var habit in habitsList)
        {
            // Determine if habit was completed *today* using the HabitLogs
            var isCompletedToday = _context.HabitLogs.Any(log => log.TaskItemId == habit.Id && log.Date.Date == today);
            
            if (habit.IsCompleted != isCompletedToday)
            {
                habit.IsCompleted = isCompletedToday;
                habit.DueDate = DateTime.Now; // Update last touched timestamp
                changesMade = true;
            }
        }

        if (changesMade)
        {
            _context.SaveChanges();
        }

        Habits = new ObservableCollection<TaskItem>(habitsList);
        UpdateStreak();

        // Eğer hiç alışkanlık yoksa veritabanına örnek veri ekle
        if (!habitsList.Any() && !_context.Tasks.Any(t => t.IsHabit))
        {
            var initialHabits = new[]
            {
                new TaskItem { Title = "Drink Water 💧", Priority = TaskPriority.High, IsHabit = true },
                new TaskItem { Title = "Read Book 📖", Priority = TaskPriority.Medium, IsHabit = true },
                new TaskItem { Title = "Code 1 Hour 💻", Priority = TaskPriority.High, IsHabit = true },
                new TaskItem { Title = "Meditate 🧘", Priority = TaskPriority.Low, IsHabit = true }
             };

            _context.Tasks.AddRange(initialHabits);
            _context.SaveChanges();

            foreach (var h in initialHabits) Habits.Add(h);
        }
    }

    [RelayCommand]
    public void CloseApp()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }

    [RelayCommand]
    public void AddTask()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle)) return;

        var newTask = new TaskItem
        {
            Title = NewTaskTitle,
            DueDate = DateTime.Now,
            IsCompleted = false,
            Priority = NewTaskPriority,
            IsHabit = false
        };

        _context.Tasks.Add(newTask);
        _context.SaveChanges();
        LoadData(); // Reload to apply hierarchical sorting immediately

        NewTaskTitle = string.Empty;
        NewTaskPriority = TaskPriority.Medium; // Reset
    }
    [RelayCommand]
    public void SetHighPriority(TaskItem task) { ChangeTaskPriority(task, TaskPriority.High); }

    [RelayCommand]
    public void SetMediumPriority(TaskItem task) { ChangeTaskPriority(task, TaskPriority.Medium); }

    [RelayCommand]
    public void SetLowPriority(TaskItem task) { ChangeTaskPriority(task, TaskPriority.Low); }

    private void ChangeTaskPriority(TaskItem task, TaskPriority priority)
    {
        if (task == null) return;

        // Önce yerel nesneyi güncelle
        task.Priority = priority;

        // Entity Framework'e bu nesnenin değiştiğini zorla bildir
        _context.Entry(task).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

        // Kaydet ve arayüzü tazelemek için LoadData çağır
        _context.SaveChanges();
        LoadData();
    }
    [RelayCommand]
    public void AddHabit()
    {
        if (string.IsNullOrWhiteSpace(NewHabitTitle)) return;

        var newHabit = new TaskItem
        {
            Title = NewHabitTitle,
            DueDate = DateTime.Now,
            IsCompleted = false,
            Priority = TaskPriority.Medium,
            IsHabit = true
        };

        _context.Tasks.Add(newHabit);
        _context.SaveChanges();
        Habits.Add(newHabit);

        NewHabitTitle = string.Empty;
    }

    [RelayCommand]
    public void DeleteHabit(TaskItem habit)
    {
        if (habit == null) return;
        _context.Tasks.Remove(habit);
        _context.SaveChanges();
        Habits.Remove(habit);
        UpdateStreak();
    }

    [RelayCommand]
    public void AppendEmoji(string emoji)
    {
        NewHabitTitle += emoji;
    }

    [RelayCommand]
    public void ToggleTask(TaskItem task)
    {
        if (task == null) return;

        if (task.IsHabit)
        {
            var today = DateTime.Today;
            if (task.IsCompleted)
            {
                // Toggle ON: Add a log for today if it doesn't exist
                var existingLog = _context.HabitLogs.FirstOrDefault(log => log.TaskItemId == task.Id && log.Date.Date == today);
                if (existingLog == null)
                {
                    _context.HabitLogs.Add(new HabitLog { TaskItemId = task.Id, Date = today });
                    AddXp(10);
                }
            }
            else
            {
                // Toggle OFF: Remove today's log if it exists
                var existingLog = _context.HabitLogs.FirstOrDefault(log => log.TaskItemId == task.Id && log.Date.Date == today);
                if (existingLog != null)
                {
                    _context.HabitLogs.Remove(existingLog);
                    RemoveXp(10);
                }
            }
        }
        else
        {
            // Regular tasks XP handling
            if (task.IsCompleted)
            {
                AddXp(10);
            }
            else
            {
                RemoveXp(10);
            }
        }
        _context.SaveChanges();
        if (task.IsHabit) UpdateStreak();
        else UpdatePendingTaskCount();
    }

    private void UpdatePendingTaskCount()
    {
        PendingTaskCount = Tasks.Count(t => !t.IsCompleted);
    }

    // Seri: bugünden geriye, en az bir alışkanlığın tamamlandığı kesintisiz gün sayısı.
    // Bugün henüz bir şey işaretlenmediyse seriyi bozmuyorum, dünden saymaya başlıyorum;
    // yoksa gün içinde uygulamayı her açışta seri sıfır görünürdü.
    // Silinen alışkanlığın kayıtları tabloda kalıyor; aylık tabloyla tutarlı olsun diye onları saymıyorum.
    private void UpdateStreak()
    {
        var habitIds = _context.Tasks.Where(t => t.IsHabit).Select(t => t.Id);
        var days = _context.HabitLogs
            .Where(l => habitIds.Contains(l.TaskItemId))
            .Select(l => l.Date.Date)
            .Distinct()
            .ToHashSet();

        var day = days.Contains(DateTime.Today) ? DateTime.Today : DateTime.Today.AddDays(-1);
        int streak = 0;
        while (days.Contains(day))
        {
            streak++;
            day = day.AddDays(-1);
        }
        CurrentStreak = streak;
    }

    [RelayCommand]
    public void DeleteTask(TaskItem task)
    {
        if (task == null) return;
        _context.Tasks.Remove(task);
        _context.SaveChanges();
        Tasks.Remove(task);
        UpdatePendingTaskCount();
    }


    private void AddXp(int amount)
    {
        UserStats.CurrentXP += amount;
        while (UserStats.CurrentXP >= 100)
        {
            UserStats.CurrentXP -= 100;
            UserStats.Level++;
            UserStats.Health = 100;
        }
        _context.SaveChanges();
        OnPropertyChanged(nameof(UserStats));
    }

    private void RemoveXp(int amount)
    {
        UserStats.CurrentXP -= amount;
        if (UserStats.CurrentXP < 0)
        {
            if (UserStats.Level > 1)
            {
                UserStats.Level--;
                UserStats.CurrentXP += 100;
            }
            else
            {
                UserStats.CurrentXP = 0;
            }
        }
        _context.SaveChanges();
        OnPropertyChanged(nameof(UserStats));
    }

    // --- POMODORO METHODS ---

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _timeLeft = _timeLeft.Subtract(TimeSpan.FromSeconds(1));
        UpdateTimerDisplay();

        if (_timeLeft.TotalSeconds <= 0)
        {
            _timer.Stop();
            IsTimerRunning = false;
            // Timer finished. User must manually trigger next phase.
        }
    }

    private void UpdateTimerDisplay()
    {
        PomodoroTime = $"{_timeLeft.Minutes:D2}:{_timeLeft.Seconds:D2}";
    }

    private void UpdatePhaseDisplay()
    {
        switch (_currentPhaseState)
        {
            case PomodoroPhaseState.Work: PomodoroPhase = "Focus Time"; break;
            case PomodoroPhaseState.ShortBreak: PomodoroPhase = "Short Break"; break;
            case PomodoroPhaseState.LongBreak: PomodoroPhase = "Long Break"; break;
        }
        PomodoroRound = $"Round {_currentRound}/4";
    }

    [RelayCommand]
    public void TogglePomodoro()
    {
        if (_timer.IsEnabled)
        {
            _timer.Stop();
            IsTimerRunning = false;
        }
        else
        {
            if (_timeLeft.TotalSeconds > 0)
            {
                _timer.Start();
                IsTimerRunning = true;
            }
        }
    }

    [RelayCommand]
    public void NextPomodoroPhase()
    {
        _timer.Stop();
        IsTimerRunning = false;

        if (_currentPhaseState == PomodoroPhaseState.Work)
        {
            if (_currentRound < 4)
            {
                _currentPhaseState = PomodoroPhaseState.ShortBreak;
                _timeLeft = TimeSpan.FromMinutes(5);
            }
            else
            {
                _currentPhaseState = PomodoroPhaseState.LongBreak;
                _timeLeft = TimeSpan.FromMinutes(20);
            }
        }
        else // Break (Short or Long) -> Work
        {
            if (_currentPhaseState == PomodoroPhaseState.LongBreak)
            {
                _currentRound = 1; // Reset rounds after long break
            }
            else
            {
                _currentRound++; // Increment round after short break
            }

            _currentPhaseState = PomodoroPhaseState.Work;
            _timeLeft = TimeSpan.FromMinutes(25);
        }

        UpdateTimerDisplay();
        UpdatePhaseDisplay();
    }

    [RelayCommand]
    public void ResetPomodoro()
    {
        _timer.Stop();
        IsTimerRunning = false;
        _currentRound = 1;
        _currentPhaseState = PomodoroPhaseState.Work;
        _timeLeft = TimeSpan.FromMinutes(25);
        UpdateTimerDisplay();
        UpdatePhaseDisplay();
    }

    // --- MONTHLY CHART METHODS ---
    [RelayCommand]
    public void OpenMonthlyChart()
    {
        GenerateMonthlyChart();
        IsMonthlyChartVisible = true;
    }

    [RelayCommand]
    public void CloseMonthlyChart()
    {
        IsMonthlyChartVisible = false;
    }

    private void GenerateMonthlyChart()
    {
        MonthlyChartData.Clear();
        MonthDays.Clear();
        CurrentMonthName = DateTime.Now.ToString("MMMM yyyy");

        int year = DateTime.Now.Year;
        int month = DateTime.Now.Month;
        int daysInMonth = DateTime.DaysInMonth(year, month);
        var currentMonthNotes = _context.DailyNotes
            .Where(n => n.Date.Year == year && n.Date.Month == month)
            .ToList();

        for (int i = 1; i <= daysInMonth; i++)
        {
            var date = new DateTime(year, month, i);
            bool hasNote = currentMonthNotes.Any(n => n.Date.Date == date.Date);
            MonthDays.Add(new ChartHeaderDay { Date = date, HasNote = hasNote });
        }

        var currentMonthLogs = _context.HabitLogs
            .Where(l => l.Date.Year == year && l.Date.Month == month)
            .ToList();

        var habitsList = _context.Tasks.Where(t => t.IsHabit).ToList();

        foreach (var habit in habitsList)
        {
            var row = new ChartRow { HabitTitle = habit.Title };

            for (int day = 1; day <= daysInMonth; day++)
            {
                var targetDate = new DateTime(year, month, day);
                var chartDay = new ChartDay { Day = day };

                bool exists = currentMonthLogs.Any(l => l.TaskItemId == habit.Id && l.Date.Date == targetDate.Date);
                
                if (exists)
                {
                    chartDay.Emoji = "✅";
                }
                else
                {
                    if (targetDate.Date < DateTime.Today)
                    {
                        chartDay.Emoji = "❌";
                    }
                    else
                    {
                        chartDay.Emoji = " "; // Blank for today/future uncompleted
                    }
                }

                row.Days.Add(chartDay);
            }

            MonthlyChartData.Add(row);
        }
    }

    // --- CALENDAR JOURNALING METHODS ---
    [RelayCommand]
    public void SaveNote()
    {
        if (!SelectedCalendarDate.HasValue) return;

        var targetDate = SelectedCalendarDate.Value.Date;
        var existingNote = _context.DailyNotes.FirstOrDefault(n => n.Date.Date == targetDate);

        if (existingNote != null)
        {
            existingNote.Content = SelectedDateNote;
        }
        else
        {
            _context.DailyNotes.Add(new DailyNote
            {
                Date = targetDate,
                Content = SelectedDateNote
            });
        }

        _context.SaveChanges();
        IsNotePanelVisible = false;
        
        // Refresh the chart to update the HasNote indicators
        GenerateMonthlyChart();
    }

    [RelayCommand]
    public void SelectDate(DateTime date)
    {
        SelectedCalendarDate = date;
        OnPropertyChanged(nameof(FormattedSelectedDate)); // Manually trigger formated date string update
        var note = _context.DailyNotes.FirstOrDefault(n => n.Date.Date == date.Date);
        SelectedDateNote = note?.Content ?? string.Empty;
        IsNotePanelVisible = true;
    }

    [RelayCommand]
    public void CloseNotePanel()
    {
        IsNotePanelVisible = false;
        SelectedCalendarDate = null;
    }
}