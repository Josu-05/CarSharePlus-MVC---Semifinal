using CarSharePlusShared.Models;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CarSharePlusShared.Services
{
    public class UsuarioService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public UsuarioService(HttpClient httpClient, string baseUrl)
        {
            _httpClient = httpClient;
            _baseUrl = baseUrl + "/api/usuarios";
        }

        // -------------------------------
        // LOGIN
        // -------------------------------
        public async Task<LoginResponse?> LoginAsync(string correo, string password)
        {
            var response = await _httpClient.PostAsJsonAsync(
                $"{_baseUrl}/login",
                new { Correo = correo, Password = password });

            if (!response.IsSuccessStatusCode) return null;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result == null || string.IsNullOrEmpty(result.Token)) return null;

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", result.Token);

            return result;
        }

        // -------------------------------
        // PERFIL
        // -------------------------------
        public async Task<Usuario?> GetPerfilAsync(string token)
        {
            try
            {
                AddAuthHeader(token);
                return await _httpClient.GetFromJsonAsync<Usuario>($"{_baseUrl}/perfil");
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> ActualizarPerfilAsync(Usuario usuario, string token)
        {
            try
            {
                AddAuthHeader(token);
                var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/perfil", usuario);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // -------------------------------
        // HELPER: Agregar token al header
        // -------------------------------
        private void AddAuthHeader(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }

    // Clase auxiliar para respuesta de login
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }
}
