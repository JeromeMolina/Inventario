using MauiAppCITILSqlite001.Persistencia;
using Microsoft.Extensions.Logging;

namespace MauiAppCITILSqlite001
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
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Inyección de dependencias: una sola conexión a la BD para toda la app
            builder.Services.AddSingleton<BaseDatos>();
            builder.Services.AddSingleton<Categorias>();
            builder.Services.AddSingleton<Productos>();
            builder.Services.AddTransient<CategoriasPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
