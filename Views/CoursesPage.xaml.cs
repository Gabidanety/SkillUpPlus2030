using Microsoft.Maui.Controls.Shapes;
using SkillUpPlus2030.Models;
using SkillUpPlus2030.Services;

namespace SkillUpPlus2030.Views;

public partial class CoursesPage : ContentPage
{
    public CoursesPage()
    {
        InitializeComponent();
        CategoryPicker.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await BuildListAsync();
    }

    private async void OnFilterChanged(object sender, EventArgs e)
    {
        await BuildListAsync();
    }

    private async Task BuildListAsync()
    {
        CourseList.Clear();

        var query = SearchEntry.Text?.Trim() ?? string.Empty;
        var selectedCat = CategoryPicker.SelectedItem?.ToString() ?? "Todas";
        var userProgress = await AppDataService.Instance.GetProgressAsync();

        var filtered = CourseCatalog.All.Where(c =>
            (selectedCat == "Todas" || c.Category == selectedCat) &&
            (string.IsNullOrEmpty(query) ||
             c.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             c.Description.Contains(query, StringComparison.OrdinalIgnoreCase)));

        foreach (var course in filtered)
        {
            var prog = userProgress.FirstOrDefault(p => p.CourseId == course.Id);
            CourseList.Add(CreateCourseCard(course, prog));
        }
    }

    private View CreateCourseCard(Course c, CourseProgress? progress)
    {
        var card = new Border
        {
            BackgroundColor = Colors.White,
            StrokeThickness = 0,
            Padding = 16,
            StrokeShape = new RoundRectangle { CornerRadius = 18 }
        };

        var layout = new VerticalStackLayout { Spacing = 8 };

        layout.Add(new Label
        {
            Text = $"{c.Icon}  {c.Title}",
            FontSize = 18,
            FontAttributes = FontAttributes.Bold
        });

        layout.Add(new Label
        {
            Text = $"{c.Category} • {c.DurationHours}h • {c.Level} • {c.OdsTag}",
            TextColor = Color.FromArgb(c.Accent),
            FontSize = 12,
            FontAttributes = FontAttributes.Bold
        });

        layout.Add(new Label
        {
            Text = c.Description,
            TextColor = Color.FromArgb("#737891"),
            FontSize = 14
        });

        if (progress != null)
        {
            layout.Add(new ProgressBar
            {
                Progress = progress.Percent / 100d,
                ProgressColor = Color.FromArgb("#13B8A6")
            });
            layout.Add(new Label
            {
                Text = progress.Completed ? "Status: Concluído ✅" : $"Status: Em andamento ({progress.Percent}%)",
                FontSize = 12,
                TextColor = Color.FromArgb("#13B8A6"),
                FontAttributes = FontAttributes.Bold
            });
        }

        var btn = new Button
        {
            Text = progress == null ? "Ver detalhes e inscrever-se" : "Abrir curso",
            BackgroundColor = Color.FromArgb(c.Accent),
            FontSize = 14
        };
        btn.Clicked += async (s, e) => await Navigation.PushAsync(new CourseDetailPage(c));
        layout.Add(btn);

        card.Content = layout;
        return card;
    }
}
