using SkillUpPlus2030.Services;

namespace SkillUpPlus2030;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("coursedetail", typeof(Views.CourseDetailPage));
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Sair", "Deseja encerrar sua sessão?", "Sim", "Cancelar");
        if (!confirm) return;

        await AppDataService.Instance.LogoutAsync();
        Application.Current!.MainPage = new NavigationPage(new Views.LoginPage());
    }
}
