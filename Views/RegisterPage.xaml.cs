using SkillUpPlus2030.Models;
using SkillUpPlus2030.Services;

namespace SkillUpPlus2030.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
        InterestPicker.SelectedIndex = 0;
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        ValidationLabel.IsVisible = false;

        var name = NameEntry.Text?.Trim() ?? string.Empty;
        var email = EmailEntry.Text?.Trim() ?? string.Empty;
        var pass = PasswordEntry.Text ?? string.Empty;
        var confirm = ConfirmEntry.Text ?? string.Empty;

        if (name.Length < 3)
        {
            ShowError("Informe seu nome completo (mínimo 3 letras).");
            return;
        }

        if (!email.Contains('@') || !email.Contains('.'))
        {
            ShowError("Informe um e-mail válido.");
            return;
        }

        if (pass.Length < 6)
        {
            ShowError("A senha deve ter pelo menos 6 caracteres.");
            return;
        }

        if (pass != confirm)
        {
            ShowError("As senhas não coincidem.");
            return;
        }

        if (InterestPicker.SelectedIndex < 0)
        {
            ShowError("Selecione uma área de interesse.");
            return;
        }

        var user = new UserProfile
        {
            Name = name,
            Email = email,
            Interest = InterestPicker.SelectedItem?.ToString() ?? "Inteligência Artificial"
        };

        bool created = await AppDataService.Instance.RegisterAsync(user, pass);
        if (!created)
        {
            ShowError("Este e-mail já está cadastrado no aplicativo.");
            await DisplayAlert("Cadastro", "Este e-mail já possui conta.", "OK");
            return;
        }

        await DisplayAlert("Bem-vindo(a)!", "Cadastro realizado com sucesso!", "Continuar");
        Application.Current!.MainPage = new AppShell();
    }

    private void ShowError(string message)
    {
        ValidationLabel.Text = message;
        ValidationLabel.IsVisible = true;
    }
}
