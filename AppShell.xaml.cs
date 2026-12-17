using AplicativoDeTarefas.Paginas.Analise;
using AplicativoDeTarefas.Paginas.Config;
using AplicativoDeTarefas.Paginas.Login;
using AplicativoDeTarefas.Paginas.NovaTarefa;
using AplicativoDeTarefas.Paginas.Principal;
using AplicativoDeTarefas.Paginas.Tarefas;

namespace AplicativoDeTarefas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(PrincipalPage), typeof(PrincipalPage));
            Routing.RegisterRoute(nameof(TarefasPage), typeof(TarefasPage));
            Routing.RegisterRoute(nameof(AnalisePage), typeof(AnalisePage));
            Routing.RegisterRoute(nameof(NovaTarefaPage), typeof(NovaTarefaPage));
        }
    }
}
