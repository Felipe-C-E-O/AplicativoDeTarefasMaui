namespace AplicativoDeTarefas.Paginas.Principal;

public partial class PrincipalPage : ContentPage
{
	private readonly PrincipalPageViewModel _viewModel;
	private CancellationTokenSource? _progssCts;
	public PrincipalPage(PrincipalPageViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
		_viewModel = viewModel;
	}
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
		Active.IsRunning = true;
		await Task.Delay(500);
		await Conteudo.LoadViewAsync();
        await _viewModel.CarregarInformacoesPrincipais();
        await CarregarProgresso();
		Active.IsRunning = false;
		
    }

	public async Task CarregarProgresso()
	{
		
	}

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
		_progssCts?.Cancel();
		_progssCts?.Dispose();
		_progssCts = null;
    }
}