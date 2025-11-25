using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Handlers;

#if WINDOWS
using Microsoft.UI.Windowing;
using Microsoft.Maui.Platform;
#endif

namespace StudentParliamentJSON;

public partial class App : Application
{
    private readonly Page _rootPage;

    public App()
    {
        InitializeComponent();

        _rootPage = new AppShell();

#if WINDOWS
        WindowHandler.Mapper.AppendToMapping(
            nameof(IWindow),
            (handler, view) =>
            {
                var nativeWindow = handler.PlatformView;

                var appWindow = nativeWindow.GetAppWindow();
                if (appWindow is null)
                    return;

                appWindow.Closing += async (sender, args) =>
                {
                    args.Cancel = true;

                    if (view is Window mauiWindow && mauiWindow.Page is Page page)
                    {
                        bool exit = await page.DisplayAlert(
                            "Вихід",
                            "Закрити програму?",
                            "Так",
                            "Ні");

                        if (exit)
                        {
                            Current?.Quit();
                        }
                    }
                };
            });
#endif
    }

    protected override Window CreateWindow(IActivationState? activationState)
        => new(_rootPage);
}
