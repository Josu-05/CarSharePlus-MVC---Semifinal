namespace CarSharePlusMobileExtended
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnDashboardClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//DashboardPage");
        }

        private async void OnEvaluacionesClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//EvaluacionesPage");
        }

        private async void OnAgregarEvaluacionClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//AgregarEvaluacionPage");
        }

        private async void OnPerfilClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//PerfilPage");
        }

        private async void OnRecomendacionesClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//RecomendacionesPage");
        }
    }
}