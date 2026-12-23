using AplicativoDeTarefas.Session;

namespace AplicativoDeTarefas.Paginas.Loading;

public partial class LoadingPage : ContentPage
{
    private readonly ISessionService _sessionService;
    private readonly LoadingPageViewModel _viewMode;
	public LoadingPage(ISessionService sessionService , LoadingPageViewModel viewModel)
	{
		InitializeComponent();
        _sessionService = sessionService;
        _viewMode = viewModel;
        BindingContext = viewModel;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(1000);

       
        bool logado = await _sessionService.RestaurarSessaoAsync();
        var usuarioValido = false;
        try
        {
            if (!_sessionService.EstaAutenticado)
                throw new Exception(" Efetue o Login");
             usuarioValido = await _viewMode.UsuarioValido(_sessionService.UsuarioAtual.Email, _sessionService.UsuarioAtual.Senha);
        }
        catch
        {
            _sessionService.EncerrarSessao();
            await Shell.Current.GoToAsync("///Login");
        }
        
        await Task.Delay(1000);
        carregando.IsAnimationPlaying = false;

        if (logado)
        {
            if(usuarioValido)
            {
                await Shell.Current.GoToAsync("///PrincipalPage");
            }
            else
            {
                _sessionService.EncerrarSessao();
                await Shell.Current.GoToAsync("///Login");
            }

            
        }
        else
        {
            await Shell.Current.GoToAsync("///Login");
        }
        
        
          
        
    }
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        carregando.IsAnimationPlaying = false;
    }
}