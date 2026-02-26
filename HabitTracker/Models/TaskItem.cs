using System;
using System.ComponentModel.DataAnnotations;

namespace HabitTracker.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime DueDate { get; set; } = DateTime.Now;

    // --- AÞAÐIDAKÝ ÝKÝ SATIRI KESÝN EKLE ---
    public bool IsHabit { get; set; } = false; // Alýþkanlýk mý Görev mi ayrýmý için
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
}

// Enum'ý da buraya (sýnýfýn dýþýna ama ayný dosyanýn içine) ekleyebilirsin:
public enum TaskPriority
{
    Low,
    Medium,
    High
}
