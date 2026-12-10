using AplicativoDeTarefas.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AplicativoDeTarefas.Paginas.PrimeiroContato
{
    public enum EtapaPrimeiroContato
    {
        BoasVindas,
        Entrar,
        Registrar
    }
    public partial class PrimeiroContatoViewModel : ObservableObject
    {
        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string senha;

        [ObservableProperty]
        private EtapaPrimeiroContato etapaAtual;

        private readonly IUsuarioService _usuarioService;
        public PrimeiroContatoViewModel(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public bool IsBoasVindas => EtapaAtual == EtapaPrimeiroContato.BoasVindas;
        public bool IsEntrar => EtapaAtual == EtapaPrimeiroContato.Entrar;
        public bool IsRegistrar => EtapaAtual == EtapaPrimeiroContato.Registrar;

        partial void OnEtapaAtualChanged(EtapaPrimeiroContato value)
        {
            OnPropertyChanged(nameof(IsBoasVindas));
            OnPropertyChanged(nameof(IsEntrar));
            OnPropertyChanged(nameof(IsRegistrar));
        }

        [RelayCommand]
        private void AvancarParaEntrar()
        {
            EtapaAtual = EtapaPrimeiroContato.Entrar;
        }

        [RelayCommand]
        private void EtapaRegistrar()
        {
            EtapaAtual = EtapaPrimeiroContato.Registrar;
        }

        [RelayCommand]
        private async Task Login()
        {
            if(await _usuarioService.Login(Email,Senha))
            {
                await Shell.Current.DisplayAlertAsync("Deu certo", "Login Feito", "OK");
            }
        }
    }
}
