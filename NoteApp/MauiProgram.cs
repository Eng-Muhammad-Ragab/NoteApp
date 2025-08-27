using Microsoft.Extensions.Logging;
using NoteApp.Data;
using NoteApp.ViewModels;
using NoteApp.Views;

namespace NoteApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            StudentContext studentContext = new StudentContext();
            studentContext.Database.EnsureCreated();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });
            // Singleton
            builder.Services.AddSingleton<StudentView>();
            builder.Services.AddSingleton<StudentViewModel>();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}