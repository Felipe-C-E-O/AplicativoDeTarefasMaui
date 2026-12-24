using AplicativoDeTarefas.Models;
using System.Windows.Input;

namespace AplicativoDeTarefas.PopUp;

public partial class TarefaSelecionadaPopup : ContentView
{
	public static BindableProperty TarefaProperty = BindableProperty.Create(nameof(Tarefa), typeof(TarefaSelecionadaDto), typeof(TarefaSelecionadaPopup),defaultBindingMode:BindingMode.TwoWay);
    public TarefaSelecionadaDto Tarefa
	{
		get => (TarefaSelecionadaDto)GetValue(TarefaProperty);
		set => SetValue(TarefaProperty, value);
	}
    public static BindableProperty VisivelProperty = BindableProperty.Create(nameof(Visivel), typeof(bool), typeof(TarefaSelecionadaPopup),propertyChanged:VisivelChanged ,defaultBindingMode:BindingMode.TwoWay);
    public bool Visivel
    {
        get => (bool)GetValue(VisivelProperty);
        set => SetValue(VisivelProperty, value);
    }
    public static BindableProperty ConcluirCommandProperty = BindableProperty.Create(nameof(ConcluirCommand), typeof(ICommand), typeof(TarefaSelecionadaPopup));
    public ICommand ConcluirCommand
    {
        get => (ICommand)GetValue(ConcluirCommandProperty);
        set => SetValue(ConcluirCommandProperty, value);
    }
    public static BindableProperty CancelarCommandProperty = BindableProperty.Create(nameof(CancelarCommand), typeof(ICommand), typeof(TarefaSelecionadaPopup));
    public ICommand CancelarCommand
    {
        get => (ICommand)GetValue(CancelarCommandProperty);
        set => SetValue(CancelarCommandProperty, value);
    }

    public static async void VisivelChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if(bindable is TarefaSelecionadaPopup popup)
        {
            if((bool)newValue)
            {
                await popup.MostrarPopUpAsync();
            }
        }
    }

    public async Task MostrarPopUpAsync()
    {
        
        await Task.Delay(100);
        this.IsVisible = true;
        await Task.WhenAll
            (
                Fundo.FadeToAsync(1, 250, Easing.CubicInOut),
                CardePrincipal.FadeToAsync(1, 300, Easing.CubicInOut),
                CardePrincipal.ScaleToAsync(1, 300, Easing.CubicInOut)
            );
    }
    public async Task FecharPopUpAsync()
    {
        await Task.WhenAll(
        Fundo.FadeToAsync(0, 200, Easing.CubicInOut),
        CardePrincipal.FadeToAsync(0, 200, Easing.CubicInOut),
        CardePrincipal.ScaleToAsync(0.8, 200, Easing.CubicInOut)
         );
        Visivel = false;
        this.IsVisible = false;
    }
    public TarefaSelecionadaPopup()
	{
		InitializeComponent();
        this.IsVisible = false;
        Fundo.Opacity = 0;
        CardePrincipal.Opacity = 0;
        CardePrincipal.Scale = 0;
	}

    private async void ImageButton_Clicked(object sender, EventArgs e)
    {
        await FecharPopUpAsync();
    }
}