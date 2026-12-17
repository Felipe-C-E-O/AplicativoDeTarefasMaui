namespace AplicativoDeTarefas.Paginas.NovaTarefa;

public partial class NovaTarefaPage : ContentPage
{
	public NovaTarefaPage()
	{
		InitializeComponent();
	}
    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        Active.IsRunning = true;
        await LazyView.LoadViewAsync();
        Active.IsRunning = false;

    }
}