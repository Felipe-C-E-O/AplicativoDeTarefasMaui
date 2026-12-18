using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AplicativoDeTarefas.Paginas.NovaTarefa
{
    public partial class NovaTarefaPageViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool mostrarPopUpUsuarios;
        public NovaTarefaPageViewModel()
        {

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

    }
}
