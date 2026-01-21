using CarSharePlusShared.ViewModels;

namespace CarSharePlusMobileExtended.Pages
{
    public partial class PerfilPage : ContentPage
    {
        // Inyectamos el PerfilViewModel directamente
        public PerfilPage(PerfilViewModel viewModel)
        {
            InitializeComponent();

            // Asignamos el ViewModel recibido al contexto de enlace
            BindingContext = viewModel;
        }
    }
}