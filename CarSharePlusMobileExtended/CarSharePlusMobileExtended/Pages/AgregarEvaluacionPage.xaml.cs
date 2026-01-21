using CarSharePlusShared.ViewModels;
namespace CarSharePlusMobileExtended.Pages
{
    public partial class AgregarEvaluacionPage : ContentPage
    {
        // Inyectamos el ViewModel para que las etiquetas {Binding} funcionen
        public AgregarEvaluacionPage(EvaluacionesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}