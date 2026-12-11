using Microsoft.Extensions.Logging;

namespace DulcePimentonApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("PlayfairDisplay-Regular.ttf", "Playfair");
                    fonts.AddFont("PlayfairDisplay-Bold.ttf", "PlayfairBold");

                    fonts.AddFont("Nunito-Regular.ttf", "Nunito");
                    fonts.AddFont("Nunito-Bold.ttf", "NunitoBold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
