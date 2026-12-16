using System;
using System.ComponentModel.DataAnnotations;

namespace HabitTracker.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime DueDate { get; set; } = DateTime.Now;

    // Görevler ve alışkanlıklar aynı tabloda duruyor; ayrı tablo açmak yerine bu bayrakla ayırıyorum
    public bool IsHabit { get; set; } = false;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
}

// Sıralama bu değerlere göre yapılıyor (High en üstte), o yüzden sırası önemli
public enum TaskPriority
{
    Low,
    Medium,
    High
}
