using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CarSharePlusShared.Services;
using Xunit.Sdk;

namespace CarSharePlusMobileExtended.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly UsuarioService _usuarioService;

        [ObservableProperty] private string correo;
        [ObservableProperty] private string password;
        [ObservableProperty] private string errorMessage;

        public LoginViewModel(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [RelayCommand]
        private async Task IniciarSesion()
        {
            var result = await _usuarioService.LoginAsync(Correo, Password);
            if (result == null)
            {
                ErrorMessage = "Credenciales inválidas ❌";
                return;
            }

            // Guardar token y datos en SecureStorage
            await SecureStorage.SetAsync("auth_token", result.Token);
            await SecureStorage.SetAsync("usuarioId", result.Id.ToString());
            await SecureStorage.SetAsync("usuarioNombre", result.Nombre);
            await SecureStorage.SetAsync("usuarioRol", result.Rol);

            // Navegar al Dashboard
            await Shell.Current.GoToAsync("//DashboardPage");
        }
    }
}
