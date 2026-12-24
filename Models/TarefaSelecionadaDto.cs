using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicativoDeTarefas.Models
{
    public partial class TarefaSelecionadaDto : ObservableObject
    {
        [ObservableProperty]
        private int id;
        [ObservableProperty]
        private UsuarioModel criador;
        [ObservableProperty]
        private string titulo;
        [ObservableProperty]
        private Status status;
        [ObservableProperty]
        private string descricao;
        [ObservableProperty]
        private Prioridade prioridade;
        [ObservableProperty]
        private DateTime dataCriacao;
        [ObservableProperty]
        private DateTime dataLimite;
        [ObservableProperty]
        private ICollection<UsuarioModel> usuariosVinculados;
    }
}
