using AplicativoDeTarefas.Paginas.Login;
using AplicativoDeTarefas.Paginas.Principal;

namespace AplicativoDeTarefas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(PrincipalPage), typeof(PrincipalPage));
        }
    }
}
