using System.ComponentModel.DataAnnotations;

namespace HabitTracker.Models;

public class UserStats
{
    [Key]
    public int Id { get; set; }

    public int CurrentXP { get; set; }

    public int Level { get; set; } = 1;

    public int Health { get; set; } = 100;
}
