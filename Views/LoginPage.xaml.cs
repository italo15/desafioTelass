using Microsoft.Maui.Controls;
using desafioTelass.Views;

namespace desafioTelass.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnEntrarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(EmailEntry.Text) || string.IsNullOrEmpty(SenhaEntry.Text))
        {
            await DisplayAlert("Ops", "Preencha todos os campos.", "OK");
        }
        else
        {
            await DisplayAlert("Sucesso", "Login realizado!", "OK");
            await Navigation.PopToRootAsync(); // Retorna ao início
        }
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}