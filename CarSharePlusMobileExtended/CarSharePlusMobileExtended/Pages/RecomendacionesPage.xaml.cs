using CarSharePlusShared.ViewModels;

namespace CarSharePlusMobileExtended.Pages
{
    public partial class RecomendacionesPage : ContentPage
    {
        // Pasamos el ViewModel por el constructor
        public RecomendacionesPage(RecomendacionesViewModel viewModel)
        {
            InitializeComponent();

            // Asignamos el objeto inyectado
            BindingContext = viewModel;
        }
    }
}