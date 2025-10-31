using Microsoft.Maui.Controls;
using desafioTelass.Views;

namespace desafioTelass.Views;

public partial class CadastroPage : ContentPage
{
    public CadastroPage()
    {
        InitializeComponent();
    }
    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(NomeEntry.Text) || string.IsNullOrEmpty(EmailEntry.Text) || string.IsNullOrEmpty(SenhaEntry.Text))
        {
            await DisplayAlert("Ops", "Preencha todos os campos.", "OK");
        }
        else
        {
            // Exibe tela de sucesso, passando o nome cadastrado
            await Navigation.PushAsync(new SucessoPage(NomeEntry.Text));
        }
    }
    private async void OnCancelarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}