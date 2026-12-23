

using AplicativoDeTarefas.Models;
using AplicativoDeTarefas.Session;
using System.Net;
using System.Net.Http.Json;

namespace AplicativoDeTarefas.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly HttpClient _httpCliente;
        private readonly ISessionService _sessionService;
        public UsuarioService ( HttpClient httpCliente , ISessionService sessionService)
        {
            _httpCliente = httpCliente;
            _sessionService = sessionService;
        }

        public async Task<bool> Login(string email, string senha)
        {
            var emailescapado = Uri.EscapeDataString(email.Trim());
            var senhaEscapado = Uri.EscapeDataString(senha.Trim());
          
                var resposta = await _httpCliente.GetAsync($"Usuario/Login?email={emailescapado}&senha={senhaEscapado}");
            var usuarioResposta = await resposta.Content.ReadFromJsonAsync<UsuarioSessao>();
            if (usuarioResposta != null)
            {
                var usuario = new UsuarioSessao
                {
                    Id = usuarioResposta.Id,
                    Email = usuarioResposta.Email,
                    Nome = usuarioResposta.Nome,
                    Senha = usuarioResposta.Senha
                };
                await _sessionService.SalvarSessaoAsync(usuario);
            }
                return true;
        }
        public async Task CriarUsuario(CriarUsuarioDto usuario)
        {
            var resposta = await _httpCliente.PostAsJsonAsync("Usuario/Criar", usuario);
        }
        public async Task<List<UsuarioModel>> ObterTodosUsuarios()
        {
            var usuarios = await _httpCliente.GetFromJsonAsync<List<UsuarioModel>>("Usuario/BuscarTodos");
            return usuarios;
        }

    }
}
