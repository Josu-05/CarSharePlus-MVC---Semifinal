using CarSharePlusShared.ViewModels;

namespace CarSharePlusMobileExtended.Pages
{
    public partial class EvaluacionesPage : ContentPage
    {
        // El contenedor de dependencias inyectará el ViewModel aquí
        public EvaluacionesPage(EvaluacionesViewModel viewModel)
        {
            InitializeComponent();

            // Asignación limpia del contexto de datos
            BindingContext = viewModel;
        }
    }
}