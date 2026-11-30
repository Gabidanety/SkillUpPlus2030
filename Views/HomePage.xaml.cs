using Microsoft.Maui.Controls.Shapes;
using SkillUpPlus2030.Models;
using SkillUpPlus2030.Services;

namespace SkillUpPlus2030.Views;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var user = await AppDataService.Instance.GetCurrentUserAsync();
        var firstName = user?.Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "Estudante";
        var interest = user?.Interest ?? "Inteligência Artificial";

        WelcomeLabel.Text = $"Olá, {firstName}! 👋";
        InterestTagLabel.Text = $"Área em destaque: {interest}";

        var progressList = await AppDataService.Instance.GetProgressAsync();
        int inProgressCount = progressList.Count(x => !x.Completed);
        int completedCount = progressList.Count(x => x.Completed);
        int avgPercent = progressList.Count == 0 ? 0 : (int)Math.Round(progressList.Average(x => x.Percent));

        GeneralPercentLabel.Text = $"{avgPercent}%";
        GeneralProgressBar.Progress = avgPercent / 100d;
        CoursesCountLabel.Text = $"📚 {inProgressCount} em andamento";
        CompletedCountLabel.Text = $"🏆 {completedCount} concluído(s)";

        // Cursos em andamento
        InProgressStack.Clear();
        var activeProgress = progressList.Where(x => !x.Completed).ToList();
        if (activeProgress.Count == 0)
        {
            InProgressStack.Add(new Border
            {
                BackgroundColor = Colors.White,
                StrokeThickness = 0,
                Padding = 14,
                StrokeShape = new RoundRectangle { CornerRadius = 14 },
                Content = new Label
                {
                    Text = "Nenhum curso em andamento no momento. Escolha uma trilha abaixo!",
                    TextColor = Color.FromArgb("#737891"),
                    FontSize = 13
                }
            });
        }
        else
        {
            foreach (var p in activeProgress)
            {
                var course = CourseCatalog.GetById(p.CourseId);
                if (course != null)
                    InProgressStack.Add(CreateActiveCourseCard(course, p.Percent));
            }
        }

        // Recomendações baseadas no interesse do usuário
        RecommendedStack.Clear();
        var recommended = CourseCatalog.All
            .OrderByDescending(c => c.Category == interest)
            .Take(3)
            .ToList();

        foreach (var course in recommended)
        {
            RecommendedStack.Add(CreateRecommendedCard(course));
        }
    }

    private View CreateActiveCourseCard(Course course, int percent)
    {
        var border = new Border
        {
            BackgroundColor = Colors.White,
            StrokeThickness = 0,
            Padding = 14,
            StrokeShape = new RoundRectangle { CornerRadius = 16 }
        };

        var stack = new VerticalStackLayout { Spacing = 6 };
        stack.Add(new Label
        {
            Text = $"{course.Icon}  {course.Title}",
            FontAttributes = FontAttributes.Bold,
            FontSize = 15
        });
        stack.Add(new ProgressBar
        {
            Progress = percent / 100d,
            ProgressColor = Color.FromArgb(course.Accent)
        });
        stack.Add(new Label
        {
            Text = $"{percent}% concluído • {course.Category}",
            TextColor = Color.FromArgb("#737891"),
            FontSize = 12
        });

        var btn = new Button
        {
            Text = "Continuar curso",
            BackgroundColor = Color.FromArgb(course.Accent),
            FontSize = 13,
            Padding = new Thickness(12, 8)
        };
        btn.Clicked += async (s, e) => await Navigation.PushAsync(new CourseDetailPage(course));
        stack.Add(btn);

        border.Content = stack;
        return border;
    }

    private View CreateRecommendedCard(Course course)
    {
        var border = new Border
        {
            BackgroundColor = Colors.White,
            StrokeThickness = 0,
            Padding = 14,
            StrokeShape = new RoundRectangle { CornerRadius = 16 }
        };

        var stack = new VerticalStackLayout { Spacing = 6 };
        stack.Add(new Label
        {
            Text = $"{course.Icon}  {course.Title}",
            FontAttributes = FontAttributes.Bold,
            FontSize = 16
        });
        stack.Add(new Label
        {
            Text = $"{course.Category} • {course.DurationHours}h • {course.Level}",
            TextColor = Color.FromArgb(course.Accent),
            FontSize = 12,
            FontAttributes = FontAttributes.Bold
        });
        stack.Add(new Label
        {
            Text = course.Description,
            TextColor = Color.FromArgb("#737891"),
            FontSize = 13
        });

        var btn = new Button
        {
            Text = "Ver detalhes",
            BackgroundColor = Color.FromArgb("#EAE8FB"),
            TextColor = Color.FromArgb("#6558D3"),
            FontSize = 13,
            Padding = new Thickness(12, 8)
        };
        btn.Clicked += async (s, e) => await Navigation.PushAsync(new CourseDetailPage(course));
        stack.Add(btn);

        border.Content = stack;
        return border;
    }

    private async void OnExploreClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//courses");
    }
}
