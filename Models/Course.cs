namespace SkillUpPlus2030.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Level { get; set; } = "Iniciante";
    public int DurationHours { get; set; }
    public string Icon { get; set; } = "📘";
    public string Accent { get; set; } = "#6558D3";
    public string OdsTag { get; set; } = "ODS 4 e 8";
    public string Lessons { get; set; } = string.Empty;

    public List<string> LessonItems =>
        string.IsNullOrWhiteSpace(Lessons)
            ? new List<string>()
            : Lessons.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList();
}
