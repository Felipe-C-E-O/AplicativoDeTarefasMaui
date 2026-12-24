using AplicativoDeTarefas.Handlers;
using AplicativoDeTarefas.Paginas.PrimeiroContato;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Http;
using AplicativoDeTarefas.Services;
using AplicativoDeTarefas.HttpTratamento;
using AplicativoDeTarefas.Paginas.Principal;
using AplicativoDeTarefas.Session;
using AplicativoDeTarefas.Paginas.Loading;
using AplicativoDeTarefas.Paginas.Tarefas;
using AplicativoDeTarefas.Paginas.Analise;
using AplicativoDeTarefas.Paginas.Config;
using AplicativoDeTarefas.Paginas.NovaTarefa;

namespace AplicativoDeTarefas
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureEntryHandlers()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                    fonts.AddFont("Poppins-ExtraBold.ttf", "PoppinsExtraBold");
                });
            // Api Endereço
            var apiBaseUrl = new Uri("http://10.208.239.190:5050/");
            // SessionService
            builder.Services.AddSingleton<ISessionService, SessionService>();
            builder.Services.AddHttpClient<ITarefaService, TarefaService>(client =>
            {
                client.BaseAddress = apiBaseUrl;
                client.Timeout = TimeSpan.FromSeconds(10);
            })
                .AddHttpMessageHandler<TratamentoErroHttpHandler>();
            // Httpservice
            
            builder.Services.AddTransient<TratamentoErroHttpHandler>();
            builder.Services.AddHttpClient<IUsuarioService, UsuarioService>(client =>
            {
                client.BaseAddress = apiBaseUrl;
                client.Timeout = TimeSpan.FromSeconds(10);
            })
                .AddHttpMessageHandler<TratamentoErroHttpHandler>();

            // ViewModel e Pages
            builder.Services.AddTransient<PrimeiroContatoViewModel>();

            builder.Services.AddTransient<PrincipalPage>();
            builder.Services.AddTransient<PrincipalPageViewModel>();

            builder.Services.AddTransient<LoadingPage>();
            builder.Services.AddTransient<LoadingPageViewModel>();

            builder.Services.AddTransient<TarefasPage>();

            builder.Services.AddTransient<AnalisePage>();

            builder.Services.AddTransient<ConfigPage>();

            builder.Services.AddTransient<NovaTarefaPage>();
            builder.Services.AddTransient<NovaTarefaPageViewModel>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
