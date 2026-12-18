namespace AplicativoDeTarefas.Paginas.NovaTarefa;

public partial class NovaTarefaPage : ContentPage
{
    private readonly NovaTarefaPageViewModel _viewModel;
	public NovaTarefaPage(NovaTarefaPageViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
	}
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        Active.IsRunning = true;
        await LazyView.LoadViewAsync();
        Active.IsRunning = false;

    }

}