using System.Runtime.CompilerServices;

namespace AplicativoDeTarefas.Paginas.Login.Formularios;

public partial class FormLogin : ContentView
{
	public static readonly BindableProperty ShowProperty = BindableProperty.Create(nameof(Show), typeof(bool), typeof(FormLogin), propertyChanging: ShowChenged);
	public bool Show
	{
		get => (bool)GetValue(ShowProperty);
		set => SetValue(ShowProperty, value);
	}

	public FormLogin()
	{
		InitializeComponent();
		this.Opacity = 0;
		this.TranslationY = 30;
		this.IsVisible = false;
	}
	private static  async void ShowChenged(BindableObject bindable, object oldValue, object newValue)
	{
		if(bindable is FormLogin formLogin)
		{
			if((bool)newValue)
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
            this.FadeToAsync(0, 250, Easing.CubicInOut),
            this.TranslateToAsync(0, 30, 250, Easing.CubicInOut)
            );
        this.IsVisible = false;
    }



}