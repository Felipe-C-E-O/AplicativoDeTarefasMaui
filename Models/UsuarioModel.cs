

using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicativoDeTarefas.Models
{
    public partial class UsuarioModel : ObservableObject
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        [ObservableProperty]
        private bool isSelecionado;
    }
}
