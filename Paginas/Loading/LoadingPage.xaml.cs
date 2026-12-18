using AplicativoDeTarefas.Session;

namespace AplicativoDeTarefas.Paginas.Loading;

public partial class LoadingPage : ContentPage
{
    private ISessionService _sessionService;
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

        if(logado)
        {
            await Shell.Current.GoToAsync("///PrincipalPage");
        }
        else
        {
            await Shell.Current.GoToAsync("///Login");
        }
    }
}