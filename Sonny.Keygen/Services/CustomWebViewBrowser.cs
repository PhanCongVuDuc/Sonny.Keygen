using System.IO ;
using System.Windows ;
using Duende.IdentityModel.OidcClient.Browser ;
using Microsoft.Web.WebView2.Core ;
using Microsoft.Web.WebView2.Wpf ;

namespace Sonny.Keygen.Services ;

/// <summary>
/// Custom WebView2 browser implementation with configured UserDataFolder
/// </summary>
public class CustomWebViewBrowser : IBrowser
{
    private readonly string _userDataFolder ;

    private static string WebView2UserDataFolder {
        get
        {
            // Use WebView2 user data folder in AppData\Roaming\Sonny\WebView2
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) ;
            var webView2Folder = Path.Combine(appDataPath,
                "Sonny",
                "WebView2") ;

            // Create folder if it doesn't exist
            if (! Directory.Exists(webView2Folder)) {
                Directory.CreateDirectory(webView2Folder) ;
            }

            return webView2Folder ;
        }
    }

    public CustomWebViewBrowser()
    {
        _userDataFolder = WebView2UserDataFolder ;

        // Ensure directory exists
        if (! Directory.Exists(_userDataFolder)) {
            Directory.CreateDirectory(_userDataFolder) ;
        }
    }

    public async Task<BrowserResult> InvokeAsync(BrowserOptions options,
        CancellationToken cancellationToken = default)
    {
        // Ensure we're on UI thread
        if (Application.Current?.Dispatcher.CheckAccess() == false) {
            var dispatcherTask = Application.Current.Dispatcher.InvokeAsync(async () => await InvokeAsyncInternal(
                options,
                cancellationToken)) ;
            return await dispatcherTask.Task.Unwrap() ;
        }

        return await InvokeAsyncInternal(options,
            cancellationToken) ;
    }

    private async Task<BrowserResult> InvokeAsyncInternal(BrowserOptions options,
        CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<BrowserResult>() ;
        Window? window = null ;

        try {
            // Create window on UI thread
            window = new Window
            {
                Width = 1024,
                Height = 768,
                Title = "Authenticating...",
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            } ;

            var webView = new WebView2() ;
            window.Content = webView ;

            // Handle window closing
            window.Closing += (sender,
                e) =>
            {
                if (! tcs.Task.IsCompleted) {
                    tcs.TrySetResult(new BrowserResult { ResultType = BrowserResultType.UserCancel }) ;
                }
            } ;

            // Show window immediately so user sees it
            window.Show() ;
            window.Activate() ;

            // Set owner after showing if main window exists and is visible
            if (Application.Current?.MainWindow != null
                && Application.Current.MainWindow.IsVisible) {
                window.Owner = Application.Current.MainWindow ;
            }

            // Create CoreWebView2Environment with custom UserDataFolder
            var environment = await CoreWebView2Environment.CreateAsync(null,
                _userDataFolder) ;
            await webView.EnsureCoreWebView2Async(environment) ;

            // Ensure CoreWebView2 is ready
            if (webView.CoreWebView2 == null) {
                tcs.TrySetResult(new BrowserResult
                {
                    ResultType = BrowserResultType.UnknownError, Error = "CoreWebView2 is not initialized"
                }) ;
                window?.Close() ;
                return await tcs.Task ;
            }

            // Handle new window requests (prevent popups)
            webView.CoreWebView2.NewWindowRequested += (sender,
                e) =>
            {
                e.Handled = true ;
                webView.CoreWebView2.Navigate(e.Uri) ;
            } ;

            // Handle navigation starting - check redirect URL early
            webView.CoreWebView2.NavigationStarting += (sender,
                e) =>
            {
                if (e.Uri.StartsWith(options.EndUrl,
                        StringComparison.OrdinalIgnoreCase)) {
                    tcs.TrySetResult(new BrowserResult { ResultType = BrowserResultType.Success, Response = e.Uri }) ;
                    window?.Close() ;
                }
            } ;

            // Handle navigation completed - register BEFORE navigate
            webView.CoreWebView2.NavigationCompleted += (sender,
                e) =>
            {
                if (e.IsSuccess) {
                    var currentUrl = webView.CoreWebView2.Source ;
                    if (currentUrl.StartsWith(options.EndUrl,
                            StringComparison.OrdinalIgnoreCase)) {
                        if (! tcs.Task.IsCompleted) {
                            tcs.TrySetResult(new BrowserResult
                            {
                                ResultType = BrowserResultType.Success, Response = currentUrl
                            }) ;
                            window?.Close() ;
                        }
                    }
                }
                else {
                    // Only set error if task is not completed and it's not a user cancel
                    if (! tcs.Task.IsCompleted
                        && e.WebErrorStatus != CoreWebView2WebErrorStatus.OperationCanceled) {
                        tcs.TrySetResult(new BrowserResult
                        {
                            ResultType = BrowserResultType.UnknownError,
                            Error = $"Navigation failed: {e.WebErrorStatus}"
                        }) ;
                        window?.Close() ;
                    }
                }
            } ;

            // Handle cancellation token
            cancellationToken.Register(() =>
            {
                if (! tcs.Task.IsCompleted
                    && window != null) {
                    tcs.TrySetResult(new BrowserResult { ResultType = BrowserResultType.UserCancel }) ;
                    window.Dispatcher.Invoke(() => window.Close()) ;
                }
            }) ;

            // Navigate to start URL after all handlers are registered
            webView.CoreWebView2.Navigate(options.StartUrl) ;
        }
        catch (Exception ex) {
            tcs.TrySetResult(new BrowserResult { ResultType = BrowserResultType.UnknownError, Error = ex.Message }) ;
            window?.Close() ;
        }

        return await tcs.Task ;
    }
}
