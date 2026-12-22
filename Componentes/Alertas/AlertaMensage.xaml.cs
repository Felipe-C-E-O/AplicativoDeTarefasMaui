using AplicativoDeTarefas.Paginas.Login.Formularios;

namespace AplicativoDeTarefas.Componentes.Alertas;

public partial class AlertaMensage : ContentView
{
    public enum TipoAlerta
    {
        Erro,
        Sucesso
    }
    public static readonly BindableProperty TipoDeAlertaProperty = BindableProperty.Create(nameof(TipoDeAlerta), typeof(TipoAlerta), typeof(AlertaMensage));
    public TipoAlerta TipoDeAlerta
    {
        get => (TipoAlerta)GetValue(TipoDeAlertaProperty);
        set => SetValue(TipoDeAlertaProperty, value);
    }

    public static readonly BindableProperty MensagemProperty = BindableProperty.Create(nameof(Mensagem), typeof(string), typeof(AlertaMensage));
    public string Mensagem
    {
        get => (string)GetValue(MensagemProperty);
        set => SetValue(MensagemProperty, value);
    }
    public static readonly BindableProperty ShowProperty = BindableProperty.Create(nameof(Show), typeof(bool), typeof(AlertaMensage),defaultValue : false, propertyChanged: ShowChenged ,defaultBindingMode : BindingMode.TwoWay);
    public bool Show
    {
        get => (bool)GetValue(ShowProperty);
        set => SetValue(ShowProperty, value);
    }
    public AlertaMensage()
	{
		InitializeComponent();
        this.Opacity = 0;
        this.TranslationY = 30;
        this.IsVisible = false;
    }

    private static async void ShowChenged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is AlertaMensage formLogin)
        {
            if ((bool)newValue)
            {
                await formLogin.ShowAsync();
            }
            

        }
    }
    private async Task ShowAsync()
    {
        this.IsVisible = true;
        
        await Task.Delay(120);
        await Task.WhenAll(

            this.FadeToAsync(1, 250, Easing.CubicInOut),
            this.TranslateToAsync(0, 0, 250, Easing.CubicInOut)
            );
        await Task.Delay(4000);
        await CloseAsync();
    }
    private async Task CloseAsync()
    {
        await Task.WhenAll(
            this.FadeToAsync(0, 250, Easing.CubicInOut),
            this.TranslateToAsync(0, 30, 250, Easing.CubicInOut)
            );
        this.IsVisible = false;
        Mensagem = "";
        Show = false;
    }
}