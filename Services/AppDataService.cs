using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SkillUpPlus2030.Models;

namespace SkillUpPlus2030.Services;

public class AppDataService
{
    private static readonly AppDataService _instance = new();
    public static AppDataService Instance => _instance;

    private readonly string _file = Path.Combine(FileSystem.AppDataDirectory, "skillup_data.json");
    private DataContainer _data = new();
    private bool _loaded;

    private AppDataService() { }

    private class DataContainer
    {
        public List<UserProfile> Users { get; set; } = new();
        public string? CurrentEmail { get; set; }
        public List<CourseProgress> Progress { get; set; } = new();
        public List<AssessmentResult> Assessments { get; set; } = new();
    }

    private async Task LoadAsync()
    {
        if (_loaded) return;
        try
        {
            if (File.Exists(_file))
            {
                var json = await File.ReadAllTextAsync(_file);
                _data = JsonSerializer.Deserialize<DataContainer>(json) ?? new DataContainer();
            }
        }
        catch
        {
            _data = new DataContainer();
        }
        _loaded = true;
    }

    private async Task SaveAsync()
    {
        Directory.CreateDirectory(FileSystem.AppDataDirectory);
        var json = JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_file, json);
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public async Task<bool> RegisterAsync(UserProfile user, string password)
    {
        await LoadAsync();
        if (_data.Users.Any(x => x.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            return false;

        user.PasswordHash = HashPassword(password);
        user.CreatedAt = DateTime.Now;
        _data.Users.Add(user);
        _data.CurrentEmail = user.Email;
        await SaveAsync();
        return true;
    }

    public async Task<bool> LoginAsync(string email, string password)
    {
        await LoadAsync();
        var hash = HashPassword(password);
        var found = _data.Users.FirstOrDefault(x =>
            x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
            x.PasswordHash == hash);

        if (found == null) return false;

        _data.CurrentEmail = found.Email;
        await SaveAsync();
        return true;
    }

    public async Task LogoutAsync()
    {
        await LoadAsync();
        _data.CurrentEmail = null;
        await SaveAsync();
    }

    public async Task<UserProfile?> GetCurrentUserAsync()
    {
        await LoadAsync();
        if (string.IsNullOrWhiteSpace(_data.CurrentEmail)) return null;
        return _data.Users.FirstOrDefault(x =>
            x.Email.Equals(_data.CurrentEmail, StringComparison.OrdinalIgnoreCase));
    }

    public async Task UpdateUserProfileAsync(string name, string interest, string bioGoal)
    {
        await LoadAsync();
        var user = await GetCurrentUserAsync();
        if (user == null) return;

        user.Name = name;
        user.Interest = interest;
        user.BioGoal = bioGoal;
        await SaveAsync();
    }

    public async Task<List<CourseProgress>> GetProgressAsync()
    {
        await LoadAsync();
        if (string.IsNullOrWhiteSpace(_data.CurrentEmail))
            return new List<CourseProgress>();

        return _data.Progress
            .Where(x => x.UserEmail.Equals(_data.CurrentEmail, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<CourseProgress?> GetCourseProgressAsync(int courseId)
    {
        await LoadAsync();
        if (string.IsNullOrWhiteSpace(_data.CurrentEmail)) return null;

        return _data.Progress.FirstOrDefault(x =>
            x.UserEmail.Equals(_data.CurrentEmail, StringComparison.OrdinalIgnoreCase) &&
            x.CourseId == courseId);
    }

    public async Task EnrollAsync(int courseId)
    {
        await LoadAsync();
        if (string.IsNullOrWhiteSpace(_data.CurrentEmail)) return;

        var existing = await GetCourseProgressAsync(courseId);
        if (existing == null)
        {
            _data.Progress.Add(new CourseProgress
            {
                UserEmail = _data.CurrentEmail,
                CourseId = courseId,
                Percent = 0,
                Completed = false,
                StartedAt = DateTime.Now
            });
            await SaveAsync();
        }
    }

    public async Task UpdateProgressAsync(int courseId, int value)
    {
        await LoadAsync();
        if (string.IsNullOrWhiteSpace(_data.CurrentEmail)) return;

        var progress = await GetCourseProgressAsync(courseId);
        if (progress == null)
        {
            progress = new CourseProgress
            {
                UserEmail = _data.CurrentEmail,
                CourseId = courseId,
                StartedAt = DateTime.Now
            };
            _data.Progress.Add(progress);
        }

        progress.Percent = Math.Clamp(value, 0, 100);
        progress.Completed = progress.Percent == 100;
        if (progress.Completed && progress.CompletedAt == null)
            progress.CompletedAt = DateTime.Now;

        await SaveAsync();
    }

    public async Task<AssessmentResult> GetAssessmentAsync()
    {
        await LoadAsync();
        var user = await GetCurrentUserAsync();
        if (user == null) return new AssessmentResult();

        var found = _data.Assessments.FirstOrDefault(x =>
            x.UserEmail.Equals(user.Email, StringComparison.OrdinalIgnoreCase));

        return found ?? new AssessmentResult
        {
            UserEmail = user.Email,
            Interest = user.Interest
        };
    }

    public async Task SaveAssessmentAsync(AssessmentResult result)
    {
        await LoadAsync();
        var user = await GetCurrentUserAsync();
        if (user == null) return;

        result.UserEmail = user.Email;
        result.UpdatedAt = DateTime.Now;

        _data.Assessments.RemoveAll(x =>
            x.UserEmail.Equals(user.Email, StringComparison.OrdinalIgnoreCase));
        _data.Assessments.Add(result);

        user.Interest = result.Interest;
        await SaveAsync();
    }
}
