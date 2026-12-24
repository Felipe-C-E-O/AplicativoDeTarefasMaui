using AplicativoDeTarefas.Models;
using AplicativoDeTarefas.Paginas.NovaTarefa;
using AplicativoDeTarefas.Services;
using AplicativoDeTarefas.Session;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;



namespace AplicativoDeTarefas.Paginas.Principal
{
   
    public partial class PrincipalPageViewModel : ObservableObject ,IRecipient<DtoMessage>
    {

        #region propriedades de controle de Alerta
        [ObservableProperty]
        private string mensagemErro;
        [ObservableProperty]
        private bool mostrarAlertaErro;
        #endregion

        #region Propriedades de Controle PopUpTarefaSelecionada
        [ObservableProperty]
        private bool popUpTarefaIsVisible;
        #endregion

        #region Propriedades para Resumo de Tarefas
        public string TarefasPraHoje
        {
            get => $"{TarefasPraHojeConcludas}/{TotalDeTarefasPraHoje} Tarefas"; 
        }
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TarefasPraHoje))]
        private int totalDeTarefasPraHoje;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TarefasPraHoje))]
        private int tarefasPraHojeConcludas;

        [ObservableProperty]
        private double progressAtual;
        #endregion

        [ObservableProperty]
        private ObservableCollection<TarefaDto> listaDeTarefas = new();
        #region Serviços
        private readonly ISessionService _sessionService;
        private UsuarioSessao usuarioSessao;
        private ITarefaService _tarefaService;

        [ObservableProperty]
        private string nomeUsuarioLogado;
        #endregion
        public string PrimeiraLetraUsuarioLogado
        {
            get => _sessionService.UsuarioAtual.Nome.Substring(0, 1);
        }

        #region Propriedades Para TarefaSelecionada
        [ObservableProperty]
        private TarefaSelecionadaDto tarefaSelecionada;
        #endregion

        public PrincipalPageViewModel(ISessionService sessionService,ITarefaService tarefaService)
        {
            _sessionService = sessionService;
            _tarefaService = tarefaService;
            WeakReferenceMessenger.Default.RegisterAll(this);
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
        [RelayCommand]
        public async void Logof()
        {
           var resposta =  await Shell.Current.DisplayAlertAsync("Confirmação","Deseja Efetuar Logof","Sim","Não");
            if(resposta)
            {
                _sessionService.EncerrarSessao();
                await Shell.Current.GoToAsync("///Login");
            }
            return;
            
        }
        [RelayCommand]
        public void MostrarPopUpTarefaSelecionada()
        {
            PopUpTarefaIsVisible = true;
        }
        [RelayCommand]
        public async Task BuscarTarefaPorId(TarefaDto tarefaSelecionada)
        {
            
            try
            {
                MostrarPopUpTarefaSelecionada();
                TarefaSelecionada = null;
                var tarefa = await _tarefaService.BuscarPorId(tarefaSelecionada.Id);
                TarefaSelecionada = tarefa;
            }
            catch (Exception ex)
            {
                MensagemErro = ex.Message;
                MostrarAlertaErro = true;
            }
        }
        public async Task CarregarInformacoesPrincipais()
        {
            usuarioSessao = _sessionService.UsuarioAtual;
            NomeUsuarioLogado = usuarioSessao.Nome;
            await CarregarTarefasRecentes();
            await BuscarResumoDeTarefas();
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
        private async Task BuscarResumoDeTarefas()
        {
            var tarefasTotal = await _tarefaService.BuscarResumoTarefa(_sessionService.UsuarioAtual.Id);
            TotalDeTarefasPraHoje = tarefasTotal.TotalTarefaHoje;
            TarefasPraHojeConcludas = tarefasTotal.TotalTarefasConcluidas;
            double progresso = ((double)tarefasTotal.TotalTarefasConcluidas / tarefasTotal.TotalTarefaHoje);
            ProgressAtual = progresso;
        }
        public void Receive(DtoMessage mensagem)
        {
            if (string.IsNullOrWhiteSpace(mensagem.Mensagem))
                return;
            MensagemErro = mensagem.Mensagem;
            MostrarAlertaErro = true;
        }

    }
}
