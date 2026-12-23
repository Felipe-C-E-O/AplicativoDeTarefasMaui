

using AplicativoDeTarefas.Services;

namespace AplicativoDeTarefas.Paginas.Loading
{
    public class LoadingPageViewModel
    {
        private readonly IUsuarioService _usuarioService;
        public LoadingPageViewModel(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }
        public async Task<bool> UsuarioValido(string email ,string senha)
        {
            return await _usuarioService.Login(email,senha);
        }
    }
}
