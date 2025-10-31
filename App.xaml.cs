using Microsoft.Maui.Controls;
using desafioTelass.Views;

namespace desafioTelass
{
    partial class App : Application
    {
        public App() { InitializeComponent(); MainPage = new NavigationPage(new MainPage()); }
    }
}
