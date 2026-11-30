using SkillUpPlus2030.Models;
using SkillUpPlus2030.Services;

namespace SkillUpPlus2030.Views;

public partial class AssessmentPage : ContentPage
{
    public AssessmentPage()
    {
        InitializeComponent();
        InterestPicker.SelectedIndex = 0;
        GoalPicker.SelectedIndex = 0;
        ConfidencePicker.SelectedIndex = 2;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var result = await AppDataService.Instance.GetAssessmentAsync();

        if (!string.IsNullOrWhiteSpace(result.Interest))
            InterestPicker.SelectedItem = result.Interest;

        if (!string.IsNullOrWhiteSpace(result.Goal))
            GoalPicker.SelectedItem = result.Goal;

        ConfidencePicker.SelectedIndex = Math.Clamp(result.Confidence - 1, 0, 4);
        AvailabilityEntry.Text = result.StudyAvailability;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        if (InterestPicker.SelectedIndex < 0 ||
            GoalPicker.SelectedIndex < 0 ||
            ConfidencePicker.SelectedIndex < 0 ||
            string.IsNullOrWhiteSpace(AvailabilityEntry.Text))
        {
            ErrorLabel.Text = "Preencha todos os campos da autoavaliação antes de salvar.";
            ErrorLabel.IsVisible = true;
            await DisplayAlert("Formulário incompleto", "Selecione todas as opções e informe sua disponibilidade.", "OK");
            return;
        }

        var result = new AssessmentResult
        {
            Interest = InterestPicker.SelectedItem.ToString()!,
            Goal = GoalPicker.SelectedItem.ToString()!,
            Confidence = ConfidencePicker.SelectedIndex + 1,
            StudyAvailability = AvailabilityEntry.Text.Trim(),
            UpdatedAt = DateTime.Now
        };

        await AppDataService.Instance.SaveAssessmentAsync(result);

        SavedLabel.Text = $"Salvo em {result.UpdatedAt:dd/MM/yyyy HH:mm}. Recomendações atualizadas para {result.Interest}.";
        await DisplayAlert("Autoavaliação salva!", "Suas recomendações foram atualizadas com sucesso.", "OK");
    }
}
