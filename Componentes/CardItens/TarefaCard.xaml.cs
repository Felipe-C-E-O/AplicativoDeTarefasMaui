using AplicativoDeTarefas.Models;
using System.Windows.Input;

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
   
    public static readonly BindableProperty StatusProperty = BindableProperty.Create(nameof(Status), typeof(Status), typeof(TarefaCard));
    public Status Status 
    {
        get => (Status)GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    public static readonly BindableProperty PrimeiraLetraProperty = BindableProperty.Create(nameof(PrimeiraLetra), typeof(string), typeof(TarefaCard));
    public string PrimeiraLetra
    {
        get => (string)GetValue(PrimeiraLetraProperty);
        set => SetValue(PrimeiraLetraProperty, value);
    }
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(TarefaCard));
    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(TarefaCard));
    public object? CommandParameter
    {
        get => (object?)GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public TarefaCard()
	{
		InitializeComponent();
	}

}