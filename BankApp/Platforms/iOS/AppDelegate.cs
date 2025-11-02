using Foundation;

namespace BankApp
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => ApiService.CreateMauiApp();
    }
}
