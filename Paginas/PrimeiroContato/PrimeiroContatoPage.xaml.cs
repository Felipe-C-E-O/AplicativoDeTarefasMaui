using AplicativoDeTarefas.Paginas.Login;
using System.ComponentModel;

namespace AplicativoDeTarefas.Paginas.PrimeiroContato;

public partial class PrimeiroContatoPage : ContentPage
{
    private bool _animando;
    private readonly PrimeiroContatoViewModel _viewModel;
	public PrimeiroContatoPage(PrimeiroContatoViewModel viewModel)
	{
		InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
        _viewModel.PropertyChanged += OnEtapaAtualChanged;
        ResertaEstadoVisual();

    }

    private async void OnEtapaAtualChanged(object? sender , PropertyChangedEventArgs e)
    {
        if(e.PropertyName == nameof(PrimeiroContatoViewModel.EtapaAtual))
        {
            _ = AtualizarAnimacaoEtapaAsync(_viewModel.EtapaAtual);
        }
    }

    private async Task AtualizarAnimacaoEtapaAsync(EtapaPrimeiroContato etapa)
    {
        if (_animando) return;

        _animando = true;

        try
        {
            if(etapa == EtapaPrimeiroContato.BoasVindas)
            {
                await Task.Delay(250);
                // Animando o Titulo
                await Task.WhenAll
                    (
                        Titulo.FadeToAsync(1, 250, Easing.CubicInOut),
                        Titulo.TranslateToAsync(0, 0, 250, Easing.CubicInOut)
                    );

                // Pequena pausa
                await Task.Delay(850);

                // Animando a mensagem
                await Task.WhenAll
                    (
                        Mensagem.FadeToAsync(1, 250, Easing.CubicInOut),
                        Mensagem.TranslateToAsync(0, 0, 250, Easing.CubicInOut)
                    );

                // pequena pausa
                await Task.Delay(850);

                // animando o botão
                await Task.WhenAll
                   (
                       btnProximo.FadeToAsync(1, 250, Easing.CubicInOut),
                       btnProximo.TranslateToAsync(0, 0, 250, Easing.CubicInOut)
                   );
            }

            if(etapa == EtapaPrimeiroContato.Entrar)
            {
                Formulario.IsVisible = true;
                await Formulario.TranslateToAsync(0, 0, 350, Easing.CubicInOut);
            }

            if(etapa == EtapaPrimeiroContato.Registrar)
            {

            }
        }
        finally
        {
            _animando = false;
        }
    }

    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        if(_viewModel.EtapaAtual == EtapaPrimeiroContato.BoasVindas)
        {
            _= AtualizarAnimacaoEtapaAsync(EtapaPrimeiroContato.BoasVindas);
        }
       
    }
    

    // Encerrando animações se tiver alguma Ativa
    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        this.AbortAnimation("FadeTo");
        this.AbortAnimation("TranslateTo");
        _viewModel.PropertyChanged -= OnEtapaAtualChanged;
    }


    private void ResertaEstadoVisual()
    {
        Titulo.Opacity = 0;
        Titulo.TranslationY = 20;
        Mensagem.Opacity = 0;
        Mensagem.TranslationY = 20;
        btnProximo.Opacity = 0;
        btnProximo.TranslationX = 30;
    }

}