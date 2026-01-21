using CarSharePlusShared.Models;
using CarSharePlusShared.Services; // Necesario para UsuarioService
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System.Threading.Tasks;

namespace CarSharePlusShared.ViewModels
{
    public partial class PerfilViewModel : ObservableObject
    {
        private readonly UsuarioService _usuarioService;

        [ObservableProperty]
        private Usuario? usuario;

        public PerfilViewModel(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;

            // Cargar perfil real al iniciar
            Task.Run(CargarPerfil);
        }

        [RelayCommand]
        public async Task CargarPerfil()
        {
            var token = await SecureStorage.GetAsync("auth_token");
            if (string.IsNullOrEmpty(token)) return;

            var perfil = await _usuarioService.GetPerfilAsync(token);
            if (perfil != null)
            {
                Usuario = perfil;
            }
        }

        [RelayCommand]
        public async Task GuardarCambios()
        {
            if (Usuario != null)
            {
                var token = await SecureStorage.GetAsync("auth_token");
                if (string.IsNullOrEmpty(token)) return;

                bool exito = await _usuarioService.ActualizarPerfilAsync(Usuario, token);
                if (exito)
                {
                    await CargarPerfil(); // Recargar para confirmar cambios
                }
            }
        }

        [RelayCommand]
        public async Task CerrarSesion()
        {
            // Limpiar datos locales en MAUI
            SecureStorage.Remove("auth_token");
            SecureStorage.Remove("usuarioId");
            SecureStorage.Remove("usuarioNombre");
            SecureStorage.Remove("usuarioRol");

            // Navegar al Login
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
