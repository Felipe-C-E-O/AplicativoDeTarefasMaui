

using AplicativoDeTarefas.Models;
using AplicativoDeTarefas.Paginas.NovaTarefa;
using AplicativoDeTarefas.Paginas.Tarefas;
using AplicativoDeTarefas.Session;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kotlin.Properties;

namespace AplicativoDeTarefas.Paginas.Principal
{
    public partial class PrincipalPageViewModel : ObservableObject
    {
        private readonly ISessionService _sessionService;
        
        private UsuarioSessao usuarioSessao;

        [ObservableProperty]
        private string nomeUsuarioLogado;
        public PrincipalPageViewModel(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        [RelayCommand]
        public async Task GoToListaTarefas()
        {
            await Shell.Current.GoToAsync("//TarefasPage");
        }
        [RelayCommand]
        public async Task GoToNovaTarefa()
        {
            await Shell.Current.GoToAsync(nameof(NovaTarefaPage));
        }
        public async Task CarregarInformacoesPrincipais()
        {
            usuarioSessao = _sessionService.UsuarioAtual;
            NomeUsuarioLogado = usuarioSessao.Nome;
            await Task.CompletedTask;
        }
    }
}
