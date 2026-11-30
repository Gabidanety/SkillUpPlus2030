namespace SkillUpPlus2030.Models;

public class AssessmentResult
{
    public string UserEmail { get; set; } = string.Empty;
    public string Interest { get; set; } = "Inteligência Artificial";
    public string Goal { get; set; } = "Conseguir uma nova oportunidade";
    public int Confidence { get; set; } = 3;
    public string StudyAvailability { get; set; } = "30 minutos por dia";
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
