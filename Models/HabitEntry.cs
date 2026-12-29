namespace HabitDashboard.Models;

public class HabitEntry
{
    public Guid HabitId { get; set; }
    public DateOnly Date { get; set; }
    public bool Done { get; set; }
}