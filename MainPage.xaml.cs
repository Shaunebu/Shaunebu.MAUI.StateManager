using Shaunebu.MAUI.StateManager.Client.ViewModels;

namespace Shaunebu.MAUI.StateManager.Client
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
