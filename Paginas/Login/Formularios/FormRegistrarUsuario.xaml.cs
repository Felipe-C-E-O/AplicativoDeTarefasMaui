using System.Windows.Input;

namespace AplicativoDeTarefas.Paginas.Login.Formularios;

public partial class FormRegistrarUsuario : ContentView
{
    public static readonly BindableProperty TelefoneProperty = BindableProperty.Create(nameof(Telefone), typeof(string), typeof(FormLogin));
    public string Telefone
    {
        get => (string)GetValue(TelefoneProperty);
        set => SetValue(TelefoneProperty, value);
    }
    public static readonly BindableProperty NomeProperty = BindableProperty.Create(nameof(Nome), typeof(string), typeof(FormLogin));
    public string Nome
    {
        get => (string)GetValue(NomeProperty);
        set => SetValue(NomeProperty, value);
    }
    public static readonly BindableProperty SenhaProperty = BindableProperty.Create(nameof(Senha), typeof(string), typeof(FormLogin));
    public string Senha
    {
        get => (string)GetValue(SenhaProperty);
        set => SetValue(SenhaProperty, value);
    }
    public static readonly BindableProperty EmailProperty = BindableProperty.Create(nameof(Email), typeof(string), typeof(FormLogin));
    public string Email
    {
        get => (string)GetValue(EmailProperty);
        set => SetValue(EmailProperty, value);
    }
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(FormLogin));
    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }
    public static readonly BindableProperty ShowProperty = BindableProperty.Create(nameof(Show), typeof(bool), typeof(FormRegistrarUsuario), propertyChanging: ShowChenged);
    public bool Show
    {
        get => (bool)GetValue(ShowProperty);
        set => SetValue(ShowProperty, value);
    }
    public FormRegistrarUsuario()
	{
		InitializeComponent();
        this.Opacity = 0;
        this.TranslationY = 30;
        this.IsVisible = false;
    }

    private static async void ShowChenged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is FormRegistrarUsuario formLogin)
        {
            if ((bool)newValue)
            {
                await formLogin.ShowAsync();
            }
            else
            {
                await formLogin.CloseAsync();
            }

        }
    }
    private async Task ShowAsync()
    {
        this.IsVisible = true;
        await Task.Delay(500);
        await Task.WhenAll(
           
            this.FadeToAsync(1, 250, Easing.CubicInOut),
            this.TranslateToAsync(0, 0, 250, Easing.CubicInOut)
            );
    }
    private async Task CloseAsync()
    {
        await Task.WhenAll(
            this.FadeToAsync(0, 150, Easing.CubicInOut),
            this.TranslateToAsync(0, 30, 150, Easing.CubicInOut)
            );
        this.IsVisible = false;
    }
}