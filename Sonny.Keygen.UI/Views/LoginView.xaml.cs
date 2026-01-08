using System.Windows ;
using Sonny.Keygen.UI.ViewModels ;

namespace Sonny.Keygen.UI.Views ;

public partial class LoginView : Window
{
    private readonly LoginViewModel _viewModel ;

    /// <summary>
    ///     Default constructor - creates ViewModel and calls InitializeAsync on Loaded
    ///     Used when running as standalone app
    /// </summary>
    public LoginView()
    {
        InitializeComponent() ;
        _viewModel = new LoginViewModel() ;
        DataContext = _viewModel ;

        // Initialize ViewModel on startup (auto-login)
        Loaded += MainWindow_Loaded ;
    }

    /// <summary>
    ///     Constructor with ViewModel - used when called from external app
    ///     Does NOT call InitializeAsync (caller should have already done auto-login)
    /// </summary>
    /// <param name="viewModel">Pre-configured ViewModel with user info</param>
    public LoginView(LoginViewModel viewModel)
    {
        InitializeComponent() ;
        _viewModel = viewModel ;
        DataContext = _viewModel ;
        // Do NOT attach Loaded event - ViewModel already has data
    }

    private async void MainWindow_Loaded(object sender,
        RoutedEventArgs e) =>
        await _viewModel.InitializeAsync() ;
}
