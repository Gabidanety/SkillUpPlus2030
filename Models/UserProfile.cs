namespace SkillUpPlus2030.Models;

public class UserProfile
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Interest { get; set; } = "Inteligência Artificial";
    public string BioGoal { get; set; } = "Conquistar novas competências digitais para o futuro do trabalho.";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
