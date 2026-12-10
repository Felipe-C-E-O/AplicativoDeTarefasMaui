

using AplicativoDeTarefas.Models;
using System.Net;
using System.Net.Http.Json;

namespace AplicativoDeTarefas.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly HttpClient _httpCliente;
        public UsuarioService ( HttpClient httpCliente)
        {
            _httpCliente = httpCliente;
        }

        public async Task<bool> Login(string email, string senha)
        {
            var emailescapado = Uri.EscapeDataString(email.Trim());
            var senhaEscapado = Uri.EscapeDataString(senha.Trim());
          
                var resposta = await _httpCliente.GetAsync($"Usuario/Login?email={emailescapado}&senha={senhaEscapado}");
                return true;
        }
        public async Task CriarUsuario(CriarUsuarioDto usuario)
        {
            var resposta = await _httpCliente.PostAsJsonAsync("Usuario/Criar", usuario);
        }
    }
}
