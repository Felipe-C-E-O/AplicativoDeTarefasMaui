using AplicativoDeTarefas.Models;
using AplicativoDeTarefas.Paginas.NovaTarefa;
using AplicativoDeTarefas.Services;
using AplicativoDeTarefas.Session;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;


namespace AplicativoDeTarefas.Paginas.Principal
{
    [QueryProperty(nameof(MensagemErro),"MensagemErro")]
    [QueryProperty(nameof(MostrarAlertaErro),"MostrarAlertaErro")]
    public partial class PrincipalPageViewModel : ObservableObject
    {
        // Task : Desenvolver a chamada api para buscar as 5 atividades recentes para colocar nos recentes

        // propriedades de controle de Alerta
        [ObservableProperty]
        private string mensagemErro;
        [ObservableProperty]
        private bool mostrarAlertaErro;

        [ObservableProperty]
        private ObservableCollection<TarefaDto> listaDeTarefas = new();

        private readonly ISessionService _sessionService;
        private UsuarioSessao usuarioSessao;
        private ITarefaService _tarefaService;

        [ObservableProperty]
        private string nomeUsuarioLogado;
        public PrincipalPageViewModel(ISessionService sessionService,ITarefaService tarefaService)
        {
            _sessionService = sessionService;
            _tarefaService = tarefaService;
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
            await CarregarTarefasRecentes();
            await Task.CompletedTask;
        }
        private async Task CarregarTarefasRecentes()
        {
            try
            {
                var tarefas = await _tarefaService.BuscarTarefasUsuarioLogado(usuarioSessao.Id);
                ListaDeTarefas.Clear();
                foreach (var tarefa in tarefas)
                {
                    ListaDeTarefas.Add(tarefa);
                }
            }catch(Exception ex)
            {
                MensagemErro = ex.Message;
                MostrarAlertaErro = true;
            }
           
        }
    }
}
