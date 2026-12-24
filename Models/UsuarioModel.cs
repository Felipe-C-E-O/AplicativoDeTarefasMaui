

using CommunityToolkit.Mvvm.ComponentModel;

namespace AplicativoDeTarefas.Models
{
    public partial class UsuarioModel : ObservableObject
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string PrimeiraLetra => Nome.Substring(0, 1);
        [ObservableProperty]
        private bool isSelecionado;
    }
}
