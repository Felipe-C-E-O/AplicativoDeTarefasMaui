
using Microsoft.Maui.Controls.Handlers.Items;
using Microsoft.Maui.Handlers;

namespace AplicativoDeTarefas.Handlers
{
    public static class EntryHandlerConfiguration
    {
        public static MauiAppBuilder ConfigureEntryHandlers(this MauiAppBuilder builder)
        {
            EntryHandler.Mapper.AppendToMapping(
             "RemoveUnderline",
             (handler, view) =>
             {
#if ANDROID
                 handler.PlatformView.BackgroundTintList =
                     Android.Content.Res.ColorStateList.ValueOf(
                         Android.Graphics.Color.Transparent);
#endif
             });
           
            return builder;
        }
    }
    
}
