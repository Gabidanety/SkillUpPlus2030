namespace SkillUpPlus2030.Models;

public class CourseProgress
{
    public string UserEmail { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public int Percent { get; set; }
    public bool Completed { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }
}
