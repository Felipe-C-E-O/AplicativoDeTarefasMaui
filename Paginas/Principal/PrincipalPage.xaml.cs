namespace AplicativoDeTarefas.Paginas.Principal;

public partial class PrincipalPage : ContentPage
{
	private readonly PrincipalPageViewModel _viewModel;
	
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
		await Task.Delay(500);
		await PopUpTarefaSelecionda.LoadViewAsync();
        await _viewModel.CarregarInformacoesPrincipais();
		Active.IsRunning = false;
		
    }

	

}