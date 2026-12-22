

using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicativoDeTarefas.Models
{
    public partial class CriarTarefaDto : ObservableObject
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public Status Status { get; set; } = Status.Pendente;
        public Prioridade Prioridade { get; set; } = Prioridade.Baixa;
        public DateTime DataLimite { get; set; }
        public int CriadorId { get; set; }
        public List<int> UsuariosIds { get; set; } = new();
    }
}
