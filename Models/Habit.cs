namespace HabitDashboard.Models;

public class Habit
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "✅";
    public string Color { get; set; } = "#22c55e";
}