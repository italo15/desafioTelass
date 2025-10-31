using Microsoft.Maui.Controls;
using desafioTelass.Views;

namespace desafioTelass
{
    public partial class MainPage : ContentPage

    {

        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnEntrarClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new LoginPage());
        }
        private async void OnCadastrarClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CadastroPage());
        }
    }
}


