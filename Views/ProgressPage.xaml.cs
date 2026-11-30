using Microsoft.Maui.Controls.Shapes;
using SkillUpPlus2030.Services;

namespace SkillUpPlus2030.Views;

public partial class ProgressPage : ContentPage
{
    public ProgressPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var assessment = await AppDataService.Instance.GetAssessmentAsync();
        AssessmentSummaryLabel.Text =
            $"Interesse: {assessment.Interest} | Objetivo: {assessment.Goal} | Confiança: {assessment.Confidence}/5";

        var items = await AppDataService.Instance.GetProgressAsync();
        int avg = items.Count == 0 ? 0 : (int)Math.Round(items.Average(x => x.Percent));

        OverallBar.Progress = avg / 100d;
        OverallLabel.Text = $"{avg}%";
        StartedLabel.Text = $"{items.Count} curso(s) no histórico";
        DoneLabel.Text = $"{items.Count(x => x.Completed)} concluído(s)";

        Timeline.Clear();
        EmptyLabel.IsVisible = items.Count == 0;

        var ordered = items.OrderByDescending(x => x.StartedAt).ToList();
        for (int i = 0; i < ordered.Count; i++)
        {
            var p = ordered[i];
            var course = CourseCatalog.GetById(p.CourseId);
            if (course == null) continue;

            bool isLast = i == ordered.Count - 1;
            Timeline.Add(CreateTimelineStep(course, p, isLast));
        }
    }

    private View CreateTimelineStep(Models.Course course, Models.CourseProgress p, bool isLast)
    {
        var row = new Grid
        {
            ColumnDefinitions = new ColumnDefinitionCollection
            {
                new ColumnDefinition { Width = new GridLength(32) },
                new ColumnDefinition { Width = GridLength.Star }
            },
            Margin = new Thickness(0, 0, 0, 12)
        };

        // Coluna esquerda: marcador + linha vertical da timeline
        var markerStack = new VerticalStackLayout
        {
            HorizontalOptions = LayoutOptions.Center,
            Spacing = 0
        };

        var dot = new Border
        {
            WidthRequest = 18,
            HeightRequest = 18,
            BackgroundColor = p.Completed ? Color.FromArgb("#13B8A6") : Color.FromArgb("#6558D3"),
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 9 }
        };
        markerStack.Add(dot);

        if (!isLast)
        {
            markerStack.Add(new BoxView
            {
                WidthRequest = 3,
                HeightRequest = 115,
                Color = Color.FromArgb("#D0D4E8"),
                HorizontalOptions = LayoutOptions.Center
            });
        }

        row.Add(markerStack, 0, 0);

        // Coluna direita: card do histórico
        var card = new Border
        {
            BackgroundColor = Colors.White,
            StrokeThickness = 0,
            Padding = 14,
            StrokeShape = new RoundRectangle { CornerRadius = 16 }
        };

        var content = new VerticalStackLayout { Spacing = 6 };
        content.Add(new Label
        {
            Text = $"{course.Icon}  {course.Title}",
            FontAttributes = FontAttributes.Bold,
            FontSize = 15
        });

        content.Add(new Label
        {
            Text = p.Completed
                ? $"Concluído em {p.CompletedAt:dd/MM/yyyy} • 100%"
                : $"Iniciado em {p.StartedAt:dd/MM/yyyy} • {p.Percent}% concluído",
            TextColor = Color.FromArgb("#737891"),
            FontSize = 12
        });

        content.Add(new ProgressBar
        {
            Progress = p.Percent / 100d,
            ProgressColor = p.Completed ? Color.FromArgb("#13B8A6") : Color.FromArgb("#6558D3")
        });

        var button = new Button
        {
            Text = p.Completed ? "Revisar curso" : "Continuar estudo",
            BackgroundColor = p.Completed ? Color.FromArgb("#EAE8FB") : Color.FromArgb("#6558D3"),
            TextColor = p.Completed ? Color.FromArgb("#6558D3") : Colors.White,
            FontSize = 13,
            Padding = new Thickness(12, 8)
        };
        button.Clicked += async (s, e) => await Navigation.PushAsync(new CourseDetailPage(course));
        content.Add(button);

        card.Content = content;
        row.Add(card, 1, 0);

        return row;
    }

    private async void OnOpenAssessmentClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//assessment");
    }
}
