using AplicativoDeTarefas.Models;
using AplicativoDeTarefas.Services;
using AplicativoDeTarefas.Session;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AplicativoDeTarefas.Paginas.NovaTarefa
{
    public partial class NovaTarefaPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<UsuarioModel> listaDeUsuarios = new();
        #region Propriedades de Controles
        [ObservableProperty]
        private bool mostrarPopUpUsuarios;
        [ObservableProperty]
        private bool prioridadeAlta;
        [ObservableProperty]
        private bool prioridadeMedia;
        [ObservableProperty]
        private bool prioridadeBaixa = true;
        #endregion

        #region Proprieades da Tarefa
        [ObservableProperty]
        private string titulo;
        [ObservableProperty]
        private string descricao;
        [ObservableProperty]
        private Prioridade prioridade = Prioridade.Baixa;
        [ObservableProperty]
        private Status status;
        [ObservableProperty]
        private DateTime dataLimite = DateTime.Now;


        
        [ObservableProperty]
        private ObservableCollection<UsuarioModel> listaDeUsuariosSelecionados = new();
        #endregion

        #region Propriedades de Controle Alerta
        [ObservableProperty]
        private string mensagemErro;
        [ObservableProperty]
        private bool mostrarAlertaErro;
        #endregion
        private readonly IUsuarioService _usuarioService;
        private readonly ISessionService _IsessionService;
        private readonly ITarefaService _tarefaService;

        // Adcionar Lista de Usuarios Selecionados
        // Com opção de Remover usuario selecionado
        public NovaTarefaPageViewModel(IUsuarioService usuarioService , ISessionService sessionService,ITarefaService tarefaService)
        {
            _usuarioService = usuarioService;
            _IsessionService = sessionService;
            _tarefaService = tarefaService;
        }

        public async Task CarregarUsuarios()
        {
            try
            {
                var usuarios = await _usuarioService.ObterTodosUsuarios();
                if (usuarios == null || !usuarios.Any())
                    return;
                var usuarioLogado = usuarios.FirstOrDefault(x => x.Id == _IsessionService.UsuarioAtual.Id);
                if(usuarioLogado != null)
                {
                    usuarios.Remove(usuarioLogado);
                }
                ListaDeUsuarios.Clear();
                foreach(var iten in usuarios)
                {
                    ListaDeUsuarios.Add(iten);
                }
            }catch(Exception ex)
            {
                MensagemErro = $"Erro ao buscar Dados {ex.Message}";
                MostrarAlertaErro = true;
            }
            finally
            {

            }
        }

        [RelayCommand]
        public async Task AdicionarParticipante()
        {
            if(MostrarPopUpUsuarios)
            {
                MostrarPopUpUsuarios = false;
            }
            else
            {
                MostrarPopUpUsuarios = true;
            }
        }
        [RelayCommand]
        public async Task SalvarParticipante(UsuarioModel usuario)
        {
            if (usuario == null)
                return;
            if (string.IsNullOrEmpty(usuario.Nome) || string.IsNullOrEmpty(usuario.Email))
                return;
            usuario.IsSelecionado = true;
            var usuarioJaEstaSelecionado = ListaDeUsuariosSelecionados.FirstOrDefault(x => x.Id == usuario.Id);
            if (usuarioJaEstaSelecionado != null)
                return;
            ListaDeUsuariosSelecionados.Add(usuario);
            MostrarPopUpUsuarios = false;
        }
        [RelayCommand]
        public async Task RemoverParticipante(UsuarioModel usuario)
        {
            try
            {
                usuario.IsSelecionado = false;
                ListaDeUsuariosSelecionados.Remove(usuario);
            }
            catch
            {

            }
            
        }
        [RelayCommand]
        public void DefinirPrioridade(string prioridade)
        {
            ZerarSelecaoDePrioridades();
            switch (prioridade)
            {
                case "Alta":
                    Prioridade = Prioridade.Alta;
                    PrioridadeAlta = true;
                    break;
                case "Media":
                    Prioridade = Prioridade.Media;
                    PrioridadeMedia = true;
                    break;
                case "Baixa":
                    Prioridade = Prioridade.Baixa;
                    PrioridadeBaixa = true;
                    break;
                default:
                    Prioridade = Prioridade.Baixa;
                    PrioridadeBaixa = true;
                    break;

            }
        }
        [RelayCommand]
        public async Task SalvarTarefa()
        {
            var tarefa = new TarefaDto
            {
                Titulo = Titulo,
                Descricao = Descricao,
                Prioridade = Prioridade,
                Status = Status,
                DataLimite = DataLimite,
                CriadorId = _IsessionService.UsuarioAtual.Id,
                UsuariosIds = ListaDeUsuariosSelecionados.Select(usuarioSelecionado => usuarioSelecionado.Id).ToList()
            };
            try
            {
                await _tarefaService.CriarTarefa(tarefa);
                await Shell.Current.GoToAsync("..", new Dictionary<string, object>
                {
                    ["MensagemErro"] = "Tarefa salva com Sucesso!",
                    ["MostrarAlertaErro"] = true
                });

            }
            catch (Exception ex)
            {
                MensagemErro = ex.Message;
                MostrarAlertaErro = true;
            }

            
        }
        private void ZerarSelecaoDePrioridades()
        {
            PrioridadeAlta = false;
            PrioridadeMedia = false;
            PrioridadeBaixa = false;
        }
    }
}
