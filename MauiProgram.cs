using AplicativoDeTarefas.Handlers;
using AplicativoDeTarefas.Paginas.PrimeiroContato;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Http;
using AplicativoDeTarefas.Services;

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

            // Httpservice
            var apiBaseUrl = new Uri("http://10.208.239.190:5050/");
            builder.Services.AddHttpClient<IUsuarioService, UsuarioService>(client =>
            {
                client.BaseAddress = apiBaseUrl;
                client.Timeout = TimeSpan.FromSeconds(30);
            });
            // ViewModel
            builder.Services.AddTransient<PrimeiroContatoViewModel>();
#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
