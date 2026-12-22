using CommunityToolkit.Maui.Views;
using System.Windows.Input;

namespace AplicativoDeTarefas.PopUp;

public partial class UsuariosPopUp : ContentView
{
	public static readonly BindableProperty VisivelProperty = BindableProperty.Create(nameof(Visivel), typeof(bool), typeof(UsuariosPopUp),propertyChanged: VisivelChanged);
    public bool Visivel
	{ 
		get => (bool)GetValue(VisivelProperty);
		set => SetValue(VisivelProperty, value);
	}
    public static readonly BindableProperty FecharPopUpProperty = BindableProperty.Create(nameof(FecharPopUp), typeof(ICommand), typeof(UsuariosPopUp));
    public ICommand FecharPopUp
    {
        get => (ICommand)GetValue(FecharPopUpProperty);
        set => SetValue(FecharPopUpProperty, value);
    }

    public UsuariosPopUp()
	{
		InitializeComponent();
		TranslationY = 600;
		Opacity = 0;
	}

  
	private async Task MostrarAsync()
	{
        await Task.Delay(120);
        await Task.WhenAll(
                this.TranslateToAsync(0, 0, 300, Easing.CubicInOut),
				this.FadeToAsync(1,250,Easing.CubicInOut)
			); 
		
	}

	public async static void VisivelChanged(BindableObject bindable ,object oldValue,object newValue)
	{
		if(bindable is UsuariosPopUp popup)
		{
			if((bool)newValue == true)
			{
                await popup.MostrarAsync();
            }
			
			
		}
	}

    private async void ImageButton_Clicked(object sender, EventArgs e)
    {
		
        await Task.Delay(120);
        await Task.WhenAll(
                this.TranslateToAsync(0, 600, 300, Easing.CubicInOut),
                this.FadeToAsync(0, 250, Easing.CubicInOut)
            );
        Visivel = false;
    }
}