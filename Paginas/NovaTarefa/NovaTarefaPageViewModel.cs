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
        private string titulo;
        private string descricao;
        private Prioridade prioridade;

        [ObservableProperty]
        private ObservableCollection<UsuarioModel> listaDeUsuarios = new();
        [ObservableProperty]
        private ObservableCollection<UsuarioModel> listaDeUsuariosSelecionados = new();

        private readonly IUsuarioService _usuarioService;
        private readonly ISessionService _IsessionService;

        // Adcionar Lista de Usuarios Selecionados
        // Com opção de Remover usuario selecionado
        public NovaTarefaPageViewModel(IUsuarioService usuarioService , ISessionService sessionService)
        {
            _usuarioService = usuarioService;
            _IsessionService = sessionService;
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
                await Shell.Current.DisplayAlertAsync("Erro","Erro ao buscar dados","OK");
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
                    PrioridadeAlta = true;
                    break;
                case "Media":
                    PrioridadeMedia = true;
                    break;
                case "Baixa":
                    PrioridadeBaixa = true;
                    break;
                default:
                    PrioridadeBaixa = true;
                    break;

            }
        }
        public async Task SalvarTarefa()
        {

        }
        private void ZerarSelecaoDePrioridades()
        {
            PrioridadeAlta = false;
            PrioridadeMedia = false;
            PrioridadeBaixa = false;
        }
    }
}
