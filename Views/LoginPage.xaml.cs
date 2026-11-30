using SkillUpPlus2030.Services;

namespace SkillUpPlus2030.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;
        var email = EmailEntry.Text?.Trim() ?? string.Empty;
        var password = PasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ErrorLabel.Text = "Preencha seu e-mail e sua senha.";
            ErrorLabel.IsVisible = true;
            await DisplayAlert("Campos obrigatórios", "Informe e-mail e senha para entrar.", "OK");
            return;
        }

        if (!email.Contains('@') || !email.Contains('.'))
        {
            ErrorLabel.Text = "Digite um endereço de e-mail válido.";
            ErrorLabel.IsVisible = true;
            return;
        }

        bool success = await AppDataService.Instance.LoginAsync(email, password);
        if (success)
        {
            Application.Current!.MainPage = new AppShell();
        }
        else
        {
            ErrorLabel.Text = "E-mail ou senha incorretos.";
            ErrorLabel.IsVisible = true;
            await DisplayAlert("Login inválido", "Confira os dados informados ou crie uma conta.", "OK");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}
