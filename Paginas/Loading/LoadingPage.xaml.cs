using AplicativoDeTarefas.Session;

namespace AplicativoDeTarefas.Paginas.Loading;

public partial class LoadingPage : ContentPage
{
    private readonly ISessionService _sessionService;
	public LoadingPage(ISessionService sessionService)
	{
		InitializeComponent();
        _sessionService = sessionService;
	}
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(1000);

       
        bool logado = await _sessionService.RestaurarSessaoAsync();

        carregando.IsAnimationPlaying = false;

        if (logado)
        {
            
            await Shell.Current.GoToAsync("///PrincipalPage");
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