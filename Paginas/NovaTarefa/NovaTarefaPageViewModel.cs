using AplicativoDeTarefas.Models;
using AplicativoDeTarefas.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AplicativoDeTarefas.Paginas.NovaTarefa
{
    public partial class NovaTarefaPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool mostrarPopUpUsuarios;
        [ObservableProperty]
        private bool prioridadeAlta;
        [ObservableProperty]
        private bool prioridadeMedia;
        [ObservableProperty]
        private bool prioridadeBaixa = true;

        [ObservableProperty]
        private ObservableCollection<UsuarioModel> listaDeUsuarios = new();
        [ObservableProperty]
        private ObservableCollection<UsuarioModel> listaDeUsuariosSelecionados = new();

        private readonly IUsuarioService _usuarioService;

        // Adcionar Lista de Usuarios Selecionados
        // Com opção de Remover usuario selecionado
        public NovaTarefaPageViewModel(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public async Task CarregarUsuarios()
        {
            try
            {
                var usuarios = await _usuarioService.ObterTodosUsuarios();
                if (!usuarios.Any())
                    return;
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
            ListaDeUsuariosSelecionados.Add(usuario);
            MostrarPopUpUsuarios = false;
        }
        [RelayCommand]
        public async Task RemoverParticipante(UsuarioModel usuario)
        {
            ListaDeUsuariosSelecionados.Remove(usuario);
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
        private void ZerarSelecaoDePrioridades()
        {
            PrioridadeAlta = false;
            PrioridadeMedia = false;
            PrioridadeBaixa = false;
        }
    }
}
