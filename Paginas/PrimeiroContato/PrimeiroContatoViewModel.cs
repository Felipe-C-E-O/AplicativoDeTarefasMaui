using AplicativoDeTarefas.HttpTratamento;
using AplicativoDeTarefas.Models;
using AplicativoDeTarefas.Paginas.Principal;
using AplicativoDeTarefas.Services;
using AplicativoDeTarefas.Session;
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
        #region Propriedade
        [ObservableProperty]
        private string nome;
        [ObservableProperty]
        private string telefone;

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string senha;

        [ObservableProperty]
        private EtapaPrimeiroContato etapaAtual;

        [ObservableProperty]
        private bool _isBuzy;

        [ObservableProperty]
        private string mensagemErro;
        [ObservableProperty]
        private bool mostrarAlertaErro;

        private readonly IUsuarioService _usuarioService;

        private readonly ISessionService _sessionService;
        #endregion

        public PrimeiroContatoViewModel(IUsuarioService usuarioService , ISessionService sessionService)
        {
            _usuarioService = usuarioService;
            _sessionService = sessionService;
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
            LimparCampos();
        }

        [RelayCommand]
        private void EtapaRegistrar()
        {
            EtapaAtual = EtapaPrimeiroContato.Registrar;
            LimparCampos();
        }

        [RelayCommand]
        private async Task Login()
        {
            if (IsBuzy) return;
            IsBuzy = true;
            try
            {
                if (!ValidarCamposDeLogin())
                    throw new Exception("Por favor Digite o Email e a Senha !!");

                if (await _usuarioService.Login(Email, Senha))
                {
                    await Shell.Current.GoToAsync($"//{nameof(PrincipalPage)}");
                }
                   

            }catch(ApiException ex)
            {
               
                    MostrarAlertaErro = true;
                    MensagemErro = $"{ex.Message}";
                
                
            }
            catch(Exception ex)
            {
                //await Shell.Current.DisplayAlertAsync("Erro", $"Servidor Offine \n{ex.Message}", "OK");
                MostrarAlertaErro = true;
                MensagemErro = $"{ex.Message}";
            }
            finally
            {
                IsBuzy = false;
               
            }
            
           
           
        }

        [RelayCommand]
        private async Task CriarUsuario()
        {
            if (IsBuzy) return;
            IsBuzy = true;
            try
            {
                if (!ValidarCamposRegistrar())
                    throw new Exception("Por favor Preencha todos os Campos!!");
                var usuario = new CriarUsuarioDto
                {
                     Nome = Nome,
                     Telefone = Telefone,
                     Email = Email,
                     Senha = Senha
                };
                await _usuarioService.CriarUsuario(usuario);
                EtapaAtual = EtapaPrimeiroContato.Entrar;
            }
            catch (Exception ex)
            {
                MostrarAlertaErro = true;
                MensagemErro = $"{ex.Message}";
            }
            finally
            {
                IsBuzy = false;
                
            }
        }

        private void LimparCampos()
        {
            Email = string.Empty;
            Senha = string.Empty;
            Telefone = string.Empty;
            Nome = string.Empty;

        }

        private bool ValidarCamposDeLogin()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrEmpty(Email))
                return false;
            if (string.IsNullOrWhiteSpace(Senha) || string.IsNullOrEmpty(Email))
                return false;
            return true;
        }

        private bool ValidarCamposRegistrar()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrEmpty(Email))
                return false;
            if (string.IsNullOrWhiteSpace(Senha) || string.IsNullOrEmpty(Email))
                return false;
            if (string.IsNullOrWhiteSpace(Nome) || string.IsNullOrEmpty(Nome))
                return false;
            if (string.IsNullOrWhiteSpace(Senha) || string.IsNullOrEmpty(Senha))
                return false;

            return true;
        }

        //Desenvolver Tela Princiapal
        //Desenvolver verificação de Login para ir Para Tela Principal
        //Desenvolver Algo para mostrar mensagem de usuario ou senha nao existe 

    }
}
