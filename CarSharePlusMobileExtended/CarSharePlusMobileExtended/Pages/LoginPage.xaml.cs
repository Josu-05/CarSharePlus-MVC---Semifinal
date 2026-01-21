using CarSharePlusShared.ViewModels;
using CarSharePlusMobileExtended.ViewModels;

namespace CarSharePlusMobileExtended.Pages
{
    public partial class LoginPage : ContentPage
    {
        // Pasamos el LoginViewModel por el constructor
        public LoginPage(LoginViewModel viewModel)
        {
            InitializeComponent();

            // Asignamos el ViewModel recibido directamente
            BindingContext = viewModel;
        }
    }
}