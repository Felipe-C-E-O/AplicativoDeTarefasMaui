
using AplicativoDeTarefas.Paginas.NovaTarefa;


namespace AplicativoDeTarefas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute(nameof(NovaTarefaPage), typeof(NovaTarefaPage));
        }
    }
}
