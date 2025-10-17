using Microsoft.Extensions.Logging;
using Shaunebu.MAUI.StateManager.Client.Services;
using Shaunebu.MAUI.StateManager.Extensions;

namespace Shaunebu.MAUI.StateManager.Client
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddStateManager(options =>
            {
                options.DefaultLoadingMessage = "No data...";
                options.DefaultEmptyMessage = "There's no elements to show";
                options.PrimaryColor = Colors.Purple;
                options.MinimumLoadingTime = TimeSpan.FromSeconds(1);
                options.EnableLogging = true;
            });

            builder.Services.AddSingleton<IUserService, UserService>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<ViewModels.MainViewModel>();


            return builder.Build();
        }
    }
}
