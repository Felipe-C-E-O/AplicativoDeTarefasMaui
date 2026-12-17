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
        await _viewModel.CarregarInformacoesPrincipais();
        await CarregarProgresso();
		
    }

	public async Task CarregarProgresso()
	{
		_progssCts?.Cancel();
		_progssCts = new CancellationTokenSource();
		var token = _progssCts.Token;

		BarraDeProgresso.Progress = 0;
		QtdTarefas.Text = "Carregando ..";

		try
		{
			await BarraDeProgresso.ProgressTo(0.6, 1000, Easing.CubicInOut).WaitAsync(token);
			QtdTarefas.Text = "6/6 Concluidas";
		}catch(OperationCanceledException)
		{

		}
	}

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
		_progssCts?.Cancel();
		_progssCts?.Dispose();
		_progssCts = null;
    }
}