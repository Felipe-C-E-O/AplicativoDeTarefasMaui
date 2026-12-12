using AplicativoDeTarefas.Models;

namespace AplicativoDeTarefas.Componentes.CardItens;

public partial class TarefaCard : ContentView
{
    public static readonly BindableProperty TituloProperty = BindableProperty.Create(nameof(Titulo), typeof(string), typeof(TarefaCard));
    public string Titulo 
	{
        get => (string)GetValue(TituloProperty);
        set => SetValue(TituloProperty,value);
	}
    public static readonly BindableProperty DescricaoProperty = BindableProperty.Create(nameof(Descricao), typeof(string), typeof(TarefaCard));
    public string Descricao
    {
        get => (string)GetValue(DescricaoProperty);
        set => SetValue(DescricaoProperty, value);
    }
    public static readonly BindableProperty ImagemProperty = BindableProperty.Create(nameof(Imagem), typeof(ImageSource), typeof(TarefaCard));
    public ImageSource Imagem
    {
        get => (ImageSource)GetValue(ImagemProperty);
        set => SetValue(ImagemProperty, value);
    }
    public static readonly BindableProperty StatusProperty = BindableProperty.Create(nameof(Status), typeof(Status), typeof(TarefaCard));
    public Status Status 
    {
        get => (Status)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }
    public static readonly BindableProperty StatusTextProperty = BindableProperty.Create(nameof(StatusText), typeof(string), typeof(TarefaCard));
    public string StatusText
    {
        get => (string)GetValue(StatusTextProperty);
        set => SetValue(StatusTextProperty, value);
    }

    public TarefaCard()
	{
		InitializeComponent();
	}

}