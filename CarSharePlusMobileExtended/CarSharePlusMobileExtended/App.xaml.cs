namespace CarSharePlusMobileExtended
{
    public partial class App : Application
    {
        // Ya no necesitas guardar Services de forma estática (es una mala práctica en MAUI)
        private readonly AppShell _shell;

        // Inyectamos AppShell directamente en el constructor
        public App(AppShell shell)
        {
            InitializeComponent();
            _shell = shell;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Usamos la instancia que MAUI ya creó y resolvió por nosotros
            return new Window(_shell);
        }
    }
}