using System.Text.Json;
using HabitDashboard.Models;
using Microsoft.JSInterop;

namespace HabitDashboard.Services;

public class HabitStorage
{
    private readonly IJSRuntime _js;
    private const string HabitsKey = "habit_dashboard_habits";
    private const string EntriesKey = "habit_dashboard_entries";
    private const string ShownMilestonesKey = "habit_dashboard_milestones";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public HabitStorage(IJSRuntime js) => _js = js;

    public async Task<List<Habit>> GetHabitsAsync()
    {
        var json = await _js.InvokeAsync<string?>("localStorage.getItem", HabitsKey);
        if (string.IsNullOrWhiteSpace(json)) return new();
        try { return JsonSerializer.Deserialize<List<Habit>>(json, JsonOptions) ?? new(); }
        catch { return new(); }
    }

    public async Task SaveHabitsAsync(List<Habit> habits)
    {
        var json = JsonSerializer.Serialize(habits, JsonOptions);
        await _js.InvokeVoidAsync("localStorage.setItem", HabitsKey, json);
    }

    public async Task<List<HabitEntry>> GetEntriesAsync()
    {
        var json = await _js.InvokeAsync<string?>("localStorage.getItem", EntriesKey);
        if (string.IsNullOrWhiteSpace(json)) return new();
        try { return JsonSerializer.Deserialize<List<HabitEntry>>(json, JsonOptions) ?? new(); }
        catch { return new(); }
    }

    public async Task SaveEntriesAsync(List<HabitEntry> entries)
    {
        var json = JsonSerializer.Serialize(entries, JsonOptions);
        await _js.InvokeVoidAsync("localStorage.setItem", EntriesKey, json);
    }

    public async Task<bool> IsDoneAsync(Guid habitId, DateOnly date)
    {
        var entries = await GetEntriesAsync();
        return entries.Any(e => e.HabitId == habitId && e.Date == date && e.Done);
    }

    public async Task ToggleAsync(Guid habitId, DateOnly date)
    {
        var entries = await GetEntriesAsync();
        var existing = entries.FirstOrDefault(e => e.HabitId == habitId && e.Date == date);
        if (existing is null)
            entries.Add(new HabitEntry { HabitId = habitId, Date = date, Done = true });
        else
            existing.Done = !existing.Done;

        await SaveEntriesAsync(entries);
    }

    public async Task<HashSet<string>> GetShownMilestonesAsync()
    {
        var json = await _js.InvokeAsync<string?>("localStorage.getItem", ShownMilestonesKey);
        if (string.IsNullOrWhiteSpace(json)) return new HashSet<string>();
        try
        {
            var list = JsonSerializer.Deserialize<List<string>>(json, JsonOptions) ?? new();
            return new HashSet<string>(list);
        }
        catch { return new HashSet<string>(); }
    }

    public async Task SaveShownMilestonesAsync(HashSet<string> set)
    {
        var json = JsonSerializer.Serialize(set.ToList(), JsonOptions);
        await _js.InvokeVoidAsync("localStorage.setItem", ShownMilestonesKey, json);
    }
}