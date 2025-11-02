using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;

using Microsoft.Extensions.DependencyInjection;
using BankApplication;


namespace BankApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
//var builder = Microsoft.Maui.Hosting.MauiApp.CreateBuilder();

           var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });
            builder.UseMauiApp<App>();

            builder.Services.AddSingleton<IApiService, ApiService>();
            builder.Services.AddSingleton<IDatabaseService>(provider => new DatabaseService("bankapp.db"));

            return builder.Build();
        }
    }
}
