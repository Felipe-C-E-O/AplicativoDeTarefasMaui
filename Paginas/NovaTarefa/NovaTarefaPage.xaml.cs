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
    protected async override void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(250);
        Active.IsRunning = true;
        await Task.Delay(500);
        await PopUpUusario.LoadViewAsync();
        await Task.Delay(1000);
        await LazyView.LoadViewAsync();
        _= _viewModel.CarregarUsuarios();
        Active.IsRunning = false;
    }
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        

    }

}