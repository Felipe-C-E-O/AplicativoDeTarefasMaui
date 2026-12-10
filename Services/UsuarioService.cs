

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
            try
            {
                var resposta = await _httpCliente.GetAsync($"Usuario/Login?email={emailescapado}&senha={senhaEscapado}");
                if(resposta != null && resposta.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", $"{ex.Message}", "OK");
                return false;
            }
        }
    }
}
