using SkillUpPlus2030.Services;

namespace SkillUpPlus2030.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var user = await AppDataService.Instance.GetCurrentUserAsync();
        if (user == null) return;

        NameEntry.Text = user.Name;
        EmailEntry.Text = user.Email;
        InterestPicker.SelectedItem = user.Interest;
        GoalEntry.Text = user.BioGoal;
    }

    private async void OnSaveProfileClicked(object sender, EventArgs e)
    {
        var name = NameEntry.Text?.Trim() ?? string.Empty;
        if (name.Length < 3)
        {
            await DisplayAlert("Atenção", "O nome deve ter pelo menos 3 caracteres.", "OK");
            return;
        }

        var interest = InterestPicker.SelectedItem?.ToString() ?? "Inteligência Artificial";
        var goal = GoalEntry.Text?.Trim() ?? string.Empty;

        await AppDataService.Instance.UpdateUserProfileAsync(name, interest, goal);
        await DisplayAlert("Perfil atualizado", "Seus dados foram salvos localmente.", "OK");
    }
}
