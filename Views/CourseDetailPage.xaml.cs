using SkillUpPlus2030.Models;
using SkillUpPlus2030.Services;

namespace SkillUpPlus2030.Views;

public partial class CourseDetailPage : ContentPage
{
    private readonly Course _course;
    private CourseProgress? _progress;

    public CourseDetailPage(Course course)
    {
        InitializeComponent();
        _course = course;

        TitleLabel.Text = course.Title;
        IconLabel.Text = course.Icon;
        MetaLabel.Text = $"{course.Category} • {course.DurationHours} horas • {course.Level}";
        OdsLabel.Text = $"Alinhamento: {course.OdsTag}";
        DescriptionLabel.Text = course.Description;
        Hero.BackgroundColor = Color.FromArgb(course.Accent);

        int index = 1;
        foreach (var lesson in course.LessonItems)
        {
            LessonList.Add(new Label
            {
                Text = $"Módulo {index++}: {lesson}",
                FontSize = 15,
                TextColor = Color.FromArgb("#20243A")
            });
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _progress = await AppDataService.Instance.GetCourseProgressAsync(_course.Id);
        RefreshUI();
    }

    private void RefreshUI()
    {
        int pct = _progress?.Percent ?? 0;
        CourseProgressBar.Progress = pct / 100d;
        ProgressLabel.Text = pct == 100 ? "100% concluído 🎉" : $"{pct}% concluído";

        EnrollButton.Text = _progress == null
            ? "Inscrever-se no curso"
            : _progress.Completed ? "Inscrito • Concluído ✅" : "Inscrito • Em andamento";

        AdvanceButton.IsEnabled = pct < 100;
        CompleteButton.IsEnabled = pct < 100;
    }

    private async void OnEnrollClicked(object sender, EventArgs e)
    {
        await AppDataService.Instance.EnrollAsync(_course.Id);
        _progress = await AppDataService.Instance.GetCourseProgressAsync(_course.Id);
        RefreshUI();
        await DisplayAlert("Inscrição confirmada", $"Você está inscrito em '{_course.Title}'.", "OK");
    }

    private async void OnAdvanceClicked(object sender, EventArgs e)
    {
        await AppDataService.Instance.EnrollAsync(_course.Id);
        int next = Math.Min((_progress?.Percent ?? 0) + 25, 100);
        await AppDataService.Instance.UpdateProgressAsync(_course.Id, next);
        _progress = await AppDataService.Instance.GetCourseProgressAsync(_course.Id);
        RefreshUI();

        if (next == 100)
            await DisplayAlert("Parabéns! 🏆", "Você concluiu 100% deste curso!", "Excelente");
    }

    private async void OnCompleteClicked(object sender, EventArgs e)
    {
        await AppDataService.Instance.EnrollAsync(_course.Id);
        await AppDataService.Instance.UpdateProgressAsync(_course.Id, 100);
        _progress = await AppDataService.Instance.GetCourseProgressAsync(_course.Id);
        RefreshUI();
        await DisplayAlert("Curso concluído! 🎓", "Seu progresso foi registrado na linha do tempo.", "OK");
    }
}
